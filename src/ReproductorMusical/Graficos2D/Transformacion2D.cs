using System;
using System.Drawing;

namespace ReproductorMusical.Graficos2D
{
    /// <summary>
    /// Transformaciones geometricas 2D con matrices homogeneas 3x3 (convencion de vector columna:
    /// p' = M * p). Traslacion, escala, rotacion y composicion.
    ///
    ///   | a b tx |   | x |
    ///   | c d ty | * | y |
    ///   | 0 0  1 |   | 1 |
    ///
    /// Composicion: (A * B) aplica primero B y despues A.
    /// Ejemplo: rotar alrededor de un punto = Traslacion(c) * Rotacion(a) * Traslacion(-c).
    /// Dueno: Bernardo.
    /// </summary>
    public sealed class Transformacion2D
    {
        private readonly float[,] m;

        private Transformacion2D(float[,] values)
        {
            m = values;
        }

        public static Transformacion2D Identidad
        {
            get
            {
                return new Transformacion2D(new float[,] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } });
            }
        }

        public static Transformacion2D Traslacion(float tx, float ty)
        {
            return new Transformacion2D(new float[,] { { 1, 0, tx }, { 0, 1, ty }, { 0, 0, 1 } });
        }

        public static Transformacion2D Escalado(float sx, float sy)
        {
            return new Transformacion2D(new float[,] { { sx, 0, 0 }, { 0, sy, 0 }, { 0, 0, 1 } });
        }

        /// <summary>Rotacion en radianes (positiva = sentido horario en pantalla, porque Y crece hacia abajo).</summary>
        public static Transformacion2D Rotacion(float radians)
        {
            float c = (float)Math.Cos(radians);
            float s = (float)Math.Sin(radians);
            return new Transformacion2D(new float[,] { { c, -s, 0 }, { s, c, 0 }, { 0, 0, 1 } });
        }

        public static Transformacion2D RotacionAlrededor(float radians, float cx, float cy)
        {
            return Traslacion(cx, cy) * Rotacion(radians) * Traslacion(-cx, -cy);
        }

        public static Transformacion2D EscaladoAlrededor(float sx, float sy, float cx, float cy)
        {
            return Traslacion(cx, cy) * Escalado(sx, sy) * Traslacion(-cx, -cy);
        }

        public static Transformacion2D operator *(Transformacion2D a, Transformacion2D b)
        {
            var r = new float[3, 3];
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    r[i, j] = a.m[i, 0] * b.m[0, j] + a.m[i, 1] * b.m[1, j] + a.m[i, 2] * b.m[2, j];
            return new Transformacion2D(r);
        }

        public PointF Aplicar(PointF p)
        {
            return new PointF(m[0, 0] * p.X + m[0, 1] * p.Y + m[0, 2],
                              m[1, 0] * p.X + m[1, 1] * p.Y + m[1, 2]);
        }

        public PointF[] Aplicar(PointF[] points)
        {
            var result = new PointF[points.Length];
            for (int i = 0; i < points.Length; i++) result[i] = Aplicar(points[i]);
            return result;
        }
    }
}
