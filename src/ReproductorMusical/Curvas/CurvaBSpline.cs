using System;
using System.Drawing;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Curvas
{
    /// <summary>
    /// B-Spline cubica uniforme. Cada tramo usa 4 puntos de control consecutivos P0..P3 y
    /// las funciones base (t en [0,1]):
    ///   B0 = (1-t)^3 / 6
    ///   B1 = (3t^3 - 6t^2 + 4) / 6
    ///   B2 = (-3t^3 + 3t^2 + 3t + 1) / 6
    ///   B3 = t^3 / 6
    /// La curva es C2 (muy suave) pero NO pasa por los puntos de control: es "atraida" por ellos.
    /// Con Cerrada = true los puntos se toman de forma circular y la curva se cierra sobre si misma.
    /// Dueno: Tammy.
    /// </summary>
    public sealed class CurvaBSpline
    {
        public PointF[] PuntosControl { get; private set; }
        public bool Cerrada { get; private set; }

        public CurvaBSpline(PointF[] controlPoints, bool closed)
        {
            if (controlPoints == null || controlPoints.Length < 4)
                throw new ArgumentException("Una B-Spline cubica necesita al menos 4 puntos de control.");
            PuntosControl = controlPoints;
            Cerrada = closed;
        }

        /// <summary>Cantidad de tramos cubicos de la curva.</summary>
        public int CantidadTramos
        {
            get { return Cerrada ? PuntosControl.Length : PuntosControl.Length - 3; }
        }

        /// <summary>Punto del tramo "segment" en t (0..1).</summary>
        public PointF EvaluarTramo(int segment, float t)
        {
            int n = PuntosControl.Length;
            PointF p0 = PuntosControl[(segment) % n];
            PointF p1 = PuntosControl[(segment + 1) % n];
            PointF p2 = PuntosControl[(segment + 2) % n];
            PointF p3 = PuntosControl[(segment + 3) % n];

            float t2 = t * t;
            float t3 = t2 * t;
            float b0 = (1f - t) * (1f - t) * (1f - t) / 6f;
            float b1 = (3f * t3 - 6f * t2 + 4f) / 6f;
            float b2 = (-3f * t3 + 3f * t2 + 3f * t + 1f) / 6f;
            float b3 = t3 / 6f;

            return new PointF(b0 * p0.X + b1 * p1.X + b2 * p2.X + b3 * p3.X,
                              b0 * p0.Y + b1 * p1.Y + b2 * p2.Y + b3 * p3.Y);
        }

        /// <summary>Muestrea la curva completa con samplesPerSegment puntos por tramo.</summary>
        public PointF[] Muestrear(int samplesPerSegment)
        {
            int segs = CantidadTramos;
            int total = segs * samplesPerSegment + 1;
            var pts = new PointF[total];
            int k = 0;
            for (int s = 0; s < segs; s++)
                for (int i = 0; i < samplesPerSegment; i++)
                    pts[k++] = EvaluarTramo(s, i / (float)samplesPerSegment);

            // Ultimo punto: fin del ultimo tramo (si es cerrada coincide con el primero).
            pts[k] = EvaluarTramo(segs - 1, 1f);
            return pts;
        }

        public void Dibujar(Lienzo lienzo, int samplesPerSegment, int argb)
        {
            CurvaBezier.DibujarPoligonal(lienzo, Muestrear(samplesPerSegment), argb);
        }
    }
}
