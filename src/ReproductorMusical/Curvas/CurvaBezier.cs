using System;
using System.Drawing;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Curvas
{
    /// <summary>
    /// Curva de Bezier de grado arbitrario (el efecto usa curvas cubicas: 4 puntos de control).
    /// Dos formas equivalentes de evaluarla:
    ///   - Polinomios de Bernstein:  B(t) = sum_i C(n,i) (1-t)^(n-i) t^i P_i
    ///   - Algoritmo de De Casteljau: interpolaciones lineales sucesivas entre los puntos de control
    /// La curva se dibuja uniendo muestras consecutivas con lineas Bresenham.
    /// Dueno: Tammy.
    /// </summary>
    public sealed class CurvaBezier
    {
        public PointF[] PuntosControl { get; private set; }

        public CurvaBezier(params PointF[] controlPoints)
        {
            if (controlPoints == null || controlPoints.Length < 2)
                throw new ArgumentException("Se necesitan al menos 2 puntos de control.");
            PuntosControl = controlPoints;
        }

        public int Grado { get { return PuntosControl.Length - 1; } }

        /// <summary>Evaluacion con polinomios de Bernstein, t en [0,1].</summary>
        public PointF Evaluar(float t)
        {
            int n = Grado;
            double x = 0, y = 0;
            for (int i = 0; i <= n; i++)
            {
                double b = Binomial(n, i) * Math.Pow(1.0 - t, n - i) * Math.Pow(t, i);
                x += b * PuntosControl[i].X;
                y += b * PuntosControl[i].Y;
            }
            return new PointF((float)x, (float)y);
        }

        /// <summary>Evaluacion con De Casteljau (mismo resultado, sin potencias ni coeficientes binomiales).</summary>
        public PointF EvaluarDeCasteljau(float t)
        {
            var work = (PointF[])PuntosControl.Clone();
            for (int level = work.Length - 1; level > 0; level--)
            {
                for (int i = 0; i < level; i++)
                {
                    work[i] = new PointF(work[i].X + (work[i + 1].X - work[i].X) * t,
                                         work[i].Y + (work[i + 1].Y - work[i].Y) * t);
                }
            }
            return work[0];
        }

        /// <summary>Devuelve segments + 1 puntos equiespaciados en t.</summary>
        public PointF[] Muestrear(int segments)
        {
            var pts = new PointF[segments + 1];
            for (int i = 0; i <= segments; i++) pts[i] = Evaluar(i / (float)segments);
            return pts;
        }

        public void Dibujar(Lienzo lienzo, int segments, int argb)
        {
            DibujarPoligonal(lienzo, Muestrear(segments), argb);
        }

        /// <summary>Une los puntos consecutivos con Bresenham (usado tambien por las B-Spline).</summary>
        public static void DibujarPoligonal(Lienzo lienzo, PointF[] pts, int argb)
        {
            for (int i = 0; i + 1 < pts.Length; i++)
            {
                DibujanteLineas.Bresenham(lienzo,
                    (int)Math.Floor(pts[i].X + 0.5f), (int)Math.Floor(pts[i].Y + 0.5f),
                    (int)Math.Floor(pts[i + 1].X + 0.5f), (int)Math.Floor(pts[i + 1].Y + 0.5f), argb);
            }
        }

        private static double Binomial(int n, int k)
        {
            double r = 1;
            for (int i = 1; i <= k; i++) r = r * (n - k + i) / i;
            return r;
        }
    }
}
