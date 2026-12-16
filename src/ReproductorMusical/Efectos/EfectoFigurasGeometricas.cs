using System;
using System.Drawing;
using ReproductorMusical.Audio;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// Figuras geometricas sincronizadas con el audio. Usa TODOS los algoritmos del nucleo 2D:
    ///   - 32 rayos (DDA) cuya longitud sigue las bandas del espectro
    ///   - anillos concentricos (circulo por punto medio) que laten con los graves
    ///   - poligono regular que gira (transformaciones 2D) y se rellena con Flood Fill
    ///   - satelites (circulos y elipses por punto medio, rellenos) que orbitan y cambian de tamano
    ///   - el color cambia con los agudos
    /// Tamano, posicion, orientacion y color dependen de Rms, Graves, Medios y Agudos. Dueno: Bernardo.
    /// </summary>
    public sealed class EfectoFigurasGeometricas : IEfecto
    {
        private readonly float[] bands = new float[AudioFrame.CantidadBandas];
        private float bass, mid, treble, rms;
        private float rotation;        // giro del poligono y los rayos
        private float orbit;           // giro de los satelites
        private float colorShift;

        public string Nombre { get { return "Figuras geometricas"; } }

        public void Actualizar(AudioFrame frame, double deltaSegundos)
        {
            float dt = (float)deltaSegundos;
            for (int i = 0; i < bands.Length; i++)
                bands[i] += (frame.Bandas[i] - bands[i]) * (1f - (float)Math.Exp((frame.Bandas[i] > bands[i] ? 30f : 8f) * -dt));

            bass = Seguir(bass, frame.Graves, dt);
            mid = Seguir(mid, frame.Medios, dt);
            treble = Seguir(treble, frame.Agudos, dt);
            rms = Seguir(rms, frame.Rms, dt);

            rotation += dt * (0.25f + mid * 3.0f);
            orbit -= dt * (0.4f + treble * 2.5f);
            colorShift += dt * (0.05f + treble * 0.6f);
        }

        public void Dibujar(Lienzo lienzo, Paleta paleta)
        {
            int cx = lienzo.Ancho / 2;
            int cy = lienzo.Alto / 2;
            float hueT = (float)(0.5 + 0.5 * Math.Sin(colorShift));

            // 1) Rayos (DDA): longitud segun la banda, color segun la intensidad.
            int rayStart = 150;
            for (int i = 0; i < bands.Length; i++)
            {
                double a = rotation * 0.5 + i * 2.0 * Math.PI / bands.Length;
                int len = 8 + (int)(bands[i] * 100f);
                int x0 = cx + (int)(Math.Cos(a) * rayStart);
                int y0 = cy + (int)(Math.Sin(a) * rayStart);
                int x1 = cx + (int)(Math.Cos(a) * (rayStart + len));
                int y1 = cy + (int)(Math.Sin(a) * (rayStart + len));
                DibujanteLineas.Dda(lienzo, x0, y0, x1, y1, paleta.Degradado(Math.Min(1f, bands[i] * 1.2f)));
            }

            // 2) Anillos concentricos (punto medio) que laten con los graves.
            DibujanteCirculos.CirculoPuntoMedio(lienzo, cx, cy, 128 + (int)(bass * 14f), paleta.Degradado(0.15f + hueT * 0.2f));
            DibujanteCirculos.CirculoPuntoMedio(lienzo, cx, cy, 112 + (int)(mid * 8f), UtilColor.Escalar(paleta.Secundario, 0.8f));

            // 3) Poligono que gira (transformaciones 2D) y se rellena con Flood Fill.
            float radius = 55f + bass * 45f;
            int sides = 6;
            PointF[] baseShape = DibujantePoligonos.PoligonoRegular(0f, 0f, radius, sides, 0f);
            Transformacion2D transform = Transformacion2D.Traslacion(cx, cy) * Transformacion2D.Rotacion(rotation);
            PointF[] shape = transform.Aplicar(baseShape);
            int fillColor = UtilColor.Escalar(paleta.Degradado(0.35f + hueT * 0.4f), 0.45f + rms * 0.8f);
            DibujantePoligonos.DibujarPoligono(lienzo, shape, paleta.Acento);
            RellenoInundacion.RellenarPorBarrido(lienzo, cx, cy, fillColor);

            // Segundo poligono mas pequeno que gira al reves (contorno).
            PointF[] inner = (Transformacion2D.Traslacion(cx, cy) * Transformacion2D.Rotacion(-rotation * 1.7f)).Aplicar(
                DibujantePoligonos.PoligonoRegular(0f, 0f, radius * 0.45f, 3, 0f));
            DibujantePoligonos.DibujarPoligono(lienzo, inner, paleta.Primario);

            // 4) Satelites: circulos y elipses que orbitan; tamano segun Medios/Agudos.
            const int orbitRadius = 205;
            for (int i = 0; i < 4; i++)
            {
                double a = orbit + i * Math.PI / 2.0;
                int sx = cx + (int)(Math.Cos(a) * orbitRadius * 1.25);
                int sy = cy + (int)(Math.Sin(a) * orbitRadius * 0.85);
                int color = paleta.Degradado((i / 3f + hueT) % 1f);
                if (i % 2 == 0)
                {
                    int r = 9 + (int)(mid * 16f);
                    DibujanteCirculos.CirculoRelleno(lienzo, sx, sy, r, UtilColor.Escalar(color, 0.55f));
                    DibujanteCirculos.CirculoPuntoMedio(lienzo, sx, sy, r + 3, color);
                }
                else
                {
                    int rx = 14 + (int)(treble * 26f);
                    int ry = 7 + (int)(bass * 12f);
                    DibujanteCirculos.ElipseRelleno(lienzo, sx, sy, rx, ry, UtilColor.Escalar(color, 0.55f));
                    DibujanteCirculos.ElipsePuntoMedio(lienzo, sx, sy, rx + 3, ry + 3, color);
                }
            }
        }

        private static float Seguir(float current, float target, float dt)
        {
            float rate = target > current ? 25f : 7f;
            return current + (target - current) * (1f - (float)Math.Exp(-rate * dt));
        }
    }
}
