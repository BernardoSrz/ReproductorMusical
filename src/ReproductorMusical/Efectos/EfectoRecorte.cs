using System;
using System.Collections.Generic;
using System.Drawing;
using ReproductorMusical.Audio;
using ReproductorMusical.Recorte;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// Demostracion del recorte: una ventana rectangular que "respira" con los graves.
    ///   - 24 rectas largas que giran: se recortan con Cohen-Sutherland (parte visible brillante,
    ///     parte exterior tenue, para que se note donde corta).
    ///   - Una estrella y un hexagono que giran: se recortan con Sutherland-Hodgman.
    /// Dueno: Tammy.
    /// </summary>
    public sealed class EfectoRecorte : IEfecto
    {
        private const int CantidadRectas = 24;

        private readonly float[] bands = new float[AudioFrame.CantidadBandas];
        private float bass, mid, treble;
        private float rotation;

        public string Nombre { get { return "Recorte (Cohen-Sutherland y Sutherland-Hodgman)"; } }

        public void Actualizar(AudioFrame frame, double deltaSegundos)
        {
            float dt = (float)deltaSegundos;
            for (int i = 0; i < bands.Length; i++)
                bands[i] += (frame.Bandas[i] - bands[i]) * (1f - (float)Math.Exp((frame.Bandas[i] > bands[i] ? 28f : 8f) * -dt));

            bass = Seguir(bass, frame.Graves, dt);
            mid = Seguir(mid, frame.Medios, dt);
            treble = Seguir(treble, frame.Agudos, dt);
            rotation += dt * (0.2f + mid * 1.8f);
        }

        public void Dibujar(Lienzo lienzo, Paleta paleta)
        {
            float cx = lienzo.Ancho / 2f;
            float cy = lienzo.Alto / 2f;
            var screen = new RectangleF(0, 0, lienzo.Ancho - 1, lienzo.Alto - 1);

            float winW = 360f + 320f * bass;
            float winH = 190f + 170f * bass;
            var window = new RectangleF(cx - winW / 2f, cy - winH / 2f, winW, winH);

            DibujarRectas(lienzo, paleta, screen, window, cx, cy);
            DibujarPoligonos(lienzo, paleta, screen, window, cx, cy);
            DibujarMarcoVentana(lienzo, paleta, window);
        }

        private void DibujarRectas(Lienzo lienzo, Paleta paleta, RectangleF screen, RectangleF window, float cx, float cy)
        {
            const float half = 1500f;
            for (int j = 0; j < CantidadRectas; j++)
            {
                double a = rotation + j * Math.PI / CantidadRectas;
                float dx = (float)Math.Cos(a);
                float dy = (float)Math.Sin(a);
                // Cada recta pasa lejos del centro segun el indice: se forma un haz que se abre con los agudos.
                float offset = (j - (CantidadRectas - 1) / 2f) * (6f + treble * 10f);
                float px = cx - dy * offset;
                float py = cy + dx * offset;

                float level = Math.Min(1f, bands[j] * 1.3f);
                int bright = paleta.Degradado(j / (float)(CantidadRectas - 1));
                bright = UtilColor.Escalar(bright, 0.45f + 0.55f * level);

                // Parte exterior (tenue): se recorta solo contra la pantalla.
                CohenSutherland.DibujarRecortada(lienzo, screen, px - dx * half, py - dy * half, px + dx * half, py + dy * half,
                                            UtilColor.Escalar(bright, 0.22f));
                // Parte visible dentro de la ventana de recorte.
                CohenSutherland.DibujarRecortada(lienzo, window, px - dx * half, py - dy * half, px + dx * half, py + dy * half, bright);
            }
        }

        private void DibujarPoligonos(Lienzo lienzo, Paleta paleta, RectangleF screen, RectangleF window, float cx, float cy)
        {
            PointF[] star = Estrella(cx, cy, 300f, 120f, 5, -rotation * 1.3f);
            PointF[] hexagon = Regular(cx, cy, 250f + 40f * treble, 6, rotation * 0.8f);

            DibujarPoligono(lienzo, star, screen, UtilColor.Escalar(paleta.Acento, 0.2f));
            DibujarPoligono(lienzo, hexagon, screen, UtilColor.Escalar(paleta.Primario, 0.2f));

            DibujarPoligono(lienzo, SutherlandHodgman.Recortar(star, window), null, paleta.Acento);
            DibujarPoligono(lienzo, SutherlandHodgman.Recortar(hexagon, window), null, paleta.Primario);
        }

        private static void DibujarMarcoVentana(Lienzo lienzo, Paleta paleta, RectangleF w)
        {
            int l = (int)w.Left, t = (int)w.Top, r = (int)w.Right, b = (int)w.Bottom;
            int color = paleta.Secundario;
            DibujanteLineas.Bresenham(lienzo, l, t, r, t, color);
            DibujanteLineas.Bresenham(lienzo, r, t, r, b, color);
            DibujanteLineas.Bresenham(lienzo, r, b, l, b, color);
            DibujanteLineas.Bresenham(lienzo, l, b, l, t, color);

            // Marcas en las esquinas.
            int[] xs = { l, r };
            int[] ys = { t, b };
            foreach (int x in xs)
                foreach (int y in ys)
                    lienzo.RellenarRectangulo(x - 3, y - 3, 7, 7, paleta.Acento);
        }

        /// <summary>Dibuja el contorno cerrado; si screen != null cada arista se recorta contra la pantalla.</summary>
        private static void DibujarPoligono(Lienzo lienzo, IList<PointF> pts, RectangleF? screen, int argb)
        {
            if (pts.Count < 2) return;
            for (int i = 0; i < pts.Count; i++)
            {
                PointF a = pts[i];
                PointF b = pts[(i + 1) % pts.Count];
                if (screen.HasValue)
                    CohenSutherland.DibujarRecortada(lienzo, screen.Value, a.X, a.Y, b.X, b.Y, argb);
                else
                    DibujanteLineas.Bresenham(lienzo, (int)Math.Floor(a.X + 0.5f), (int)Math.Floor(a.Y + 0.5f),
                                                 (int)Math.Floor(b.X + 0.5f), (int)Math.Floor(b.Y + 0.5f), argb);
            }
        }

        private static PointF[] Regular(float cx, float cy, float radius, int sides, float rotation)
        {
            var pts = new PointF[sides];
            for (int i = 0; i < sides; i++)
            {
                double a = rotation + i * 2.0 * Math.PI / sides;
                pts[i] = new PointF(cx + radius * (float)Math.Cos(a), cy + radius * (float)Math.Sin(a));
            }
            return pts;
        }

        private static PointF[] Estrella(float cx, float cy, float outer, float inner, int tips, float rotation)
        {
            var pts = new PointF[tips * 2];
            for (int i = 0; i < pts.Length; i++)
            {
                double a = rotation + i * Math.PI / tips;
                float r = i % 2 == 0 ? outer : inner;
                pts[i] = new PointF(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }
            return pts;
        }

        private static float Seguir(float current, float target, float dt)
        {
            float rate = target > current ? 25f : 7f;
            return current + (target - current) * (1f - (float)Math.Exp(-rate * dt));
        }
    }
}
