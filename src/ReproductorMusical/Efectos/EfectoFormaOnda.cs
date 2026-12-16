using System;
using ReproductorMusical.Audio;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// Forma de onda: amplitud de la senal en funcion del tiempo. Une las muestras con lineas
    /// Bresenham; el color depende de la amplitud (paleta). La escala se adapta al pico reciente
    /// para que se vea bien con canciones suaves o fuertes. Dueno: Bernardo.
    /// </summary>
    public sealed class EfectoFormaOnda : IEfecto
    {
        private readonly float[] wave = new float[AudioFrame.TamanoFormaOnda];
        private float peak = 0.25f;
        private float intensity;

        public string Nombre { get { return "Forma de onda"; } }

        public void Actualizar(AudioFrame frame, double deltaSegundos)
        {
            Array.Copy(frame.FormaOnda, wave, wave.Length);

            float current = 0f;
            for (int i = 0; i < wave.Length; i++) current = Math.Max(current, Math.Abs(wave[i]));
            peak = Math.Max(Math.Max(current, 0.2f), peak - (float)deltaSegundos * 1.2f);   // cae lento
            intensity = frame.Rms;
        }

        public void Dibujar(Lienzo lienzo, Paleta paleta)
        {
            const int margin = 24;
            int mid = lienzo.Alto / 2;
            float scale = lienzo.Alto * 0.40f / peak;
            int width = lienzo.Ancho - 2 * margin;

            // Eje central.
            DibujanteLineas.Dda(lienzo, margin, mid, lienzo.Ancho - margin, mid, UtilColor.Escalar(paleta.Secundario, 0.35f));

            // Eco (mas tenue y mas pequeno) detras de la onda principal.
            DibujarOnda(lienzo, paleta, margin, width, mid, scale * 0.5f, 0.35f, 0);
            // Onda principal con grosor 2.
            DibujarOnda(lienzo, paleta, margin, width, mid, scale, 1f, 1);
            DibujarOnda(lienzo, paleta, margin, width, mid, scale, 1f, 0);

            // Indicador de intensidad global (barra inferior).
            int barWidth = (int)(width * Math.Min(1f, intensity));
            lienzo.RellenarRectangulo(margin, lienzo.Alto - margin, barWidth, 4, paleta.Acento);
        }

        private void DibujarOnda(Lienzo lienzo, Paleta paleta, int margin, int width, int mid, float scale, float brightness, int yOffset)
        {
            int prevX = margin;
            int prevY = mid - (int)(wave[0] * scale) + yOffset;
            for (int px = 1; px <= width; px++)
            {
                int index = (int)(px * (wave.Length - 1f) / width);
                float v = wave[index];
                int x = margin + px;
                int y = mid - (int)(v * scale) + yOffset;
                int color = UtilColor.Escalar(paleta.Degradado(Math.Min(1f, Math.Abs(v) / peak)), brightness);
                DibujanteLineas.Bresenham(lienzo, prevX, prevY, x, y, color);
                prevX = x;
                prevY = y;
            }
        }
    }
}
