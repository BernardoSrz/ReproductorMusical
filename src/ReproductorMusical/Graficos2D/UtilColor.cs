using System;

namespace ReproductorMusical.Graficos2D
{
    /// <summary>
    /// Utilidades de color. Todos los colores del proyecto son enteros ARGB opacos (alfa = 255),
    /// que es lo que espera <see cref="Lienzo"/>.
    /// </summary>
    public static class UtilColor
    {
        public static int Rgb(int r, int g, int b)
        {
            return unchecked((int)0xFF000000u) | (Limitar(r) << 16) | (Limitar(g) << 8) | Limitar(b);
        }

        public static int R(int argb) { return (argb >> 16) & 0xFF; }
        public static int G(int argb) { return (argb >> 8) & 0xFF; }
        public static int B(int argb) { return argb & 0xFF; }

        /// <summary>Interpolacion lineal entre dos colores (t en [0,1]).</summary>
        public static int Interpolar(int a, int b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            int r = (int)(R(a) + (R(b) - R(a)) * t + 0.5f);
            int g = (int)(G(a) + (G(b) - G(a)) * t + 0.5f);
            int bl = (int)(B(a) + (B(b) - B(a)) * t + 0.5f);
            return Rgb(r, g, bl);
        }

        /// <summary>Multiplica el brillo del color por f (f &gt; 1 aclara, f &lt; 1 oscurece).</summary>
        public static int Escalar(int argb, float f)
        {
            return Rgb((int)(R(argb) * f), (int)(G(argb) * f), (int)(B(argb) * f));
        }

        /// <summary>HSV a ARGB. h en grados [0,360), s y v en [0,1].</summary>
        public static int DesdeHsv(float h, float s, float v)
        {
            h = h % 360f;
            if (h < 0f) h += 360f;
            float c = v * s;
            float x = c * (1f - Math.Abs((h / 60f) % 2f - 1f));
            float m = v - c;
            float r, g, b;
            if (h < 60f) { r = c; g = x; b = 0; }
            else if (h < 120f) { r = x; g = c; b = 0; }
            else if (h < 180f) { r = 0; g = c; b = x; }
            else if (h < 240f) { r = 0; g = x; b = c; }
            else if (h < 300f) { r = x; g = 0; b = c; }
            else { r = c; g = 0; b = x; }
            return Rgb((int)((r + m) * 255f + 0.5f), (int)((g + m) * 255f + 0.5f), (int)((b + m) * 255f + 0.5f));
        }

        private static int Limitar(int v)
        {
            return v < 0 ? 0 : (v > 255 ? 255 : v);
        }
    }
}
