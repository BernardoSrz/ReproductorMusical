using System;
using ReproductorMusical.Audio;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// Espectro de frecuencias: 32 barras (una por banda, graves a la izquierda) dibujadas como
    /// bloques tipo ecualizador, con marcador de pico que cae y reflejo. Dueno: Bernardo.
    /// </summary>
    public sealed class EfectoBarrasEspectro : IEfecto
    {
        private readonly float[] bars = new float[AudioFrame.CantidadBandas];
        private readonly float[] peaks = new float[AudioFrame.CantidadBandas];
        private readonly float[] peakSpeed = new float[AudioFrame.CantidadBandas];

        public string Nombre { get { return "Barras de espectro"; } }

        public void Actualizar(AudioFrame frame, double deltaSegundos)
        {
            float dt = (float)deltaSegundos;
            for (int i = 0; i < bars.Length; i++)
            {
                float target = frame.Bandas[i];
                float rate = target > bars[i] ? 35f : 9f;
                bars[i] += (target - bars[i]) * (1f - (float)Math.Exp(-rate * dt));

                if (bars[i] >= peaks[i])
                {
                    peaks[i] = bars[i];
                    peakSpeed[i] = 0f;
                }
                else
                {
                    peakSpeed[i] += dt * 1.8f;                 // el pico cae acelerando (gravedad)
                    peaks[i] = Math.Max(bars[i], peaks[i] - peakSpeed[i] * dt);
                }
            }
        }

        public void Dibujar(Lienzo lienzo, Paleta paleta)
        {
            const int margin = 36;
            const int segHeight = 9;
            const int segGap = 3;

            int n = bars.Length;
            int baseline = (int)(lienzo.Alto * 0.70f);
            int maxHeight = baseline - margin;
            float slot = (lienzo.Ancho - 2 * margin) / (float)n;
            int barWidth = Math.Max(2, (int)(slot * 0.72f));
            int maxSegments = maxHeight / (segHeight + segGap);

            DibujanteLineas.Bresenham(lienzo, margin - 8, baseline + 2, lienzo.Ancho - margin + 8, baseline + 2, UtilColor.Escalar(paleta.Secundario, 0.5f));

            for (int i = 0; i < n; i++)
            {
                int x = margin + (int)(i * slot);
                int segments = (int)(bars[i] * maxSegments);

                for (int s = 0; s < segments; s++)
                {
                    int y = baseline - (s + 1) * (segHeight + segGap) + segGap;
                    int color = paleta.Degradado(s / (float)maxSegments);
                    lienzo.RellenarRectangulo(x, y, barWidth, segHeight, color);

                    // Reflejo bajo la linea base, cada vez mas tenue.
                    if (s < 9)
                    {
                        int ry = baseline + 6 + s * (segHeight + segGap) / 2;
                        lienzo.RellenarRectangulo(x, ry, barWidth, segHeight / 2, UtilColor.Escalar(color, 0.30f - s * 0.025f));
                    }
                }

                int peakY = baseline - (int)(peaks[i] * maxSegments) * (segHeight + segGap) - 4;
                if (peaks[i] > 0.02f)
                    lienzo.RellenarRectangulo(x, peakY, barWidth, 3, paleta.Acento);
            }
        }
    }
}
