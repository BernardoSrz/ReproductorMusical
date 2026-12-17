using System;

namespace ReproductorMusical.Geometria3D
{
    /// <summary>
    /// Matriz homogenea 4x4 para transformaciones 3D (convencion de vector columna: p' = M * p).
    /// Traslacion, escala y rotaciones alrededor de X, Y y Z. Composicion con el operador *:
    /// (A * B) aplica primero B y despues A.
    ///
    ///   Rotacion en Y (angulo t):  x' =  x cos t + z sin t     Rotacion en X:  y' = y cos t - z sin t
    ///                              z' = -x sin t + z cos t                     z' = y sin t + z cos t
    ///
    /// Dueno: Laura.
    /// </summary>
    public sealed class Matriz4
    {
        private readonly float[,] m;

        private Matriz4(float[,] values)
        {
            m = values;
        }

        public static Matriz4 Identidad
        {
            get
            {
                return new Matriz4(new float[,]
                {
                    { 1, 0, 0, 0 },
                    { 0, 1, 0, 0 },
                    { 0, 0, 1, 0 },
                    { 0, 0, 0, 1 }
                });
            }
        }

        public static Matriz4 Traslacion(float tx, float ty, float tz)
        {
            return new Matriz4(new float[,]
            {
                { 1, 0, 0, tx },
                { 0, 1, 0, ty },
                { 0, 0, 1, tz },
                { 0, 0, 0, 1 }
            });
        }

        public static Matriz4 Escalado(float sx, float sy, float sz)
        {
            return new Matriz4(new float[,]
            {
                { sx, 0, 0, 0 },
                { 0, sy, 0, 0 },
                { 0, 0, sz, 0 },
                { 0, 0, 0, 1 }
            });
        }

        public static Matriz4 RotacionX(float radians)
        {
            float c = (float)Math.Cos(radians), s = (float)Math.Sin(radians);
            return new Matriz4(new float[,]
            {
                { 1, 0, 0, 0 },
                { 0, c, -s, 0 },
                { 0, s, c, 0 },
                { 0, 0, 0, 1 }
            });
        }

        public static Matriz4 RotacionY(float radians)
        {
            float c = (float)Math.Cos(radians), s = (float)Math.Sin(radians);
            return new Matriz4(new float[,]
            {
                { c, 0, s, 0 },
                { 0, 1, 0, 0 },
                { -s, 0, c, 0 },
                { 0, 0, 0, 1 }
            });
        }

        public static Matriz4 RotacionZ(float radians)
        {
            float c = (float)Math.Cos(radians), s = (float)Math.Sin(radians);
            return new Matriz4(new float[,]
            {
                { c, -s, 0, 0 },
                { s, c, 0, 0 },
                { 0, 0, 1, 0 },
                { 0, 0, 0, 1 }
            });
        }

        public static Matriz4 operator *(Matriz4 a, Matriz4 b)
        {
            var r = new float[4, 4];
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                {
                    float sum = 0f;
                    for (int k = 0; k < 4; k++) sum += a.m[i, k] * b.m[k, j];
                    r[i, j] = sum;
                }
            return new Matriz4(r);
        }

        /// <summary>Aplica la matriz a un punto (w = 1). Las transformaciones afines no cambian w.</summary>
        public Vector3D Transformar(Vector3D v)
        {
            return new Vector3D(
                m[0, 0] * v.X + m[0, 1] * v.Y + m[0, 2] * v.Z + m[0, 3],
                m[1, 0] * v.X + m[1, 1] * v.Y + m[1, 2] * v.Z + m[1, 3],
                m[2, 0] * v.X + m[2, 1] * v.Y + m[2, 2] * v.Z + m[2, 3]);
        }

        public Vector3D[] Transformar(Vector3D[] points)
        {
            var result = new Vector3D[points.Length];
            for (int i = 0; i < points.Length; i++) result[i] = Transformar(points[i]);
            return result;
        }
    }
}
