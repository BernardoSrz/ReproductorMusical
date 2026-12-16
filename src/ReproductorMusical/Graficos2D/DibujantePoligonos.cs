using System;
using System.Collections.Generic;
using System.Drawing;

namespace ReproductorMusical.Graficos2D
{
    /// <summary>
    /// Poligonos: contorno con Bresenham, relleno por lineas de barrido (regla par-impar) y
    /// generadores de poligonos regulares y estrellas. Dueno: Bernardo.
    /// </summary>
    public static class DibujantePoligonos
    {
        public static void DibujarPoligono(Lienzo lienzo, PointF[] points, int argb)
        {
            if (points == null || points.Length == 0) return;
            for (int i = 0; i < points.Length; i++)
            {
                PointF a = points[i];
                PointF b = points[(i + 1) % points.Length];
                DibujanteLineas.Bresenham(lienzo, Round(a.X), Round(a.Y), Round(b.X), Round(b.Y), argb);
            }
        }

        /// <summary>Relleno por lineas de barrido: en cada fila se buscan los cruces con las aristas y se llenan los tramos.</summary>
        public static void RellenarPoligono(Lienzo lienzo, PointF[] points, int argb)
        {
            if (points == null || points.Length < 3) return;

            float minY = float.MaxValue, maxY = float.MinValue;
            foreach (PointF p in points)
            {
                if (p.Y < minY) minY = p.Y;
                if (p.Y > maxY) maxY = p.Y;
            }

            int yStart = Math.Max(0, (int)Math.Ceiling(minY));
            int yEnd = Math.Min(lienzo.Alto - 1, (int)Math.Floor(maxY));
            var crossings = new List<float>();

            for (int y = yStart; y <= yEnd; y++)
            {
                crossings.Clear();
                float scan = y + 0.5f;
                for (int i = 0; i < points.Length; i++)
                {
                    PointF a = points[i];
                    PointF b = points[(i + 1) % points.Length];
                    if ((a.Y <= scan && b.Y > scan) || (b.Y <= scan && a.Y > scan))
                        crossings.Add(a.X + (scan - a.Y) * (b.X - a.X) / (b.Y - a.Y));
                }

                crossings.Sort();
                for (int k = 0; k + 1 < crossings.Count; k += 2)
                    lienzo.LineaHorizontal((int)Math.Ceiling(crossings[k] - 0.5f), (int)Math.Floor(crossings[k + 1] - 0.5f), y, argb);
            }
        }

        public static PointF[] PoligonoRegular(float cx, float cy, float radius, int sides, float rotationRadians)
        {
            var pts = new PointF[sides];
            for (int i = 0; i < sides; i++)
            {
                double a = rotationRadians + i * 2.0 * Math.PI / sides;
                pts[i] = new PointF(cx + radius * (float)Math.Cos(a), cy + radius * (float)Math.Sin(a));
            }
            return pts;
        }

        public static PointF[] Estrella(float cx, float cy, float outerRadius, float innerRadius, int tips, float rotationRadians)
        {
            var pts = new PointF[tips * 2];
            for (int i = 0; i < pts.Length; i++)
            {
                double a = rotationRadians + i * Math.PI / tips;
                float r = (i % 2 == 0) ? outerRadius : innerRadius;
                pts[i] = new PointF(cx + r * (float)Math.Cos(a), cy + r * (float)Math.Sin(a));
            }
            return pts;
        }

        private static int Round(float v)
        {
            return (int)Math.Floor(v + 0.5f);
        }
    }
}
