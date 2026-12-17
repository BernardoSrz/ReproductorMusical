using System;
using ReproductorMusical.Utilidades;

namespace ReproductorMusical.Graficos2D
{
    /// <summary>
    /// Esquema de color seleccionable por el usuario. Los efectos NO deben usar colores fijos:
    /// deben pedirlos a la paleta para que la opcion de personalizacion funcione.
    /// Ademas de las paletas predefinidas se puede crear una a partir de un color elegido
    /// (<see cref="DesdeColor"/>). Dueno: Laura (Interfaz y personalizacion).
    /// </summary>
    public sealed class Paleta
    {
        public string Nombre { get; private set; }
        public int Fondo { get; private set; }
        public int Primario { get; private set; }
        public int Secundario { get; private set; }
        public int Acento { get; private set; }

        private Paleta(string name, int bg, int primary, int secondary, int accent)
        {
            Nombre = name;
            Fondo = bg;
            Primario = primary;
            Secundario = secondary;
            Acento = accent;
        }

        /// <summary>Color del degradado de la paleta: t=0 Primario, t=0.5 Secundario, t=1 Acento.</summary>
        public int Degradado(float t)
        {
            t = UtilMatematica.Limitar01(t);
            return t < 0.5f
                ? UtilColor.Interpolar(Primario, Secundario, t * 2f)
                : UtilColor.Interpolar(Secundario, Acento, (t - 0.5f) * 2f);
        }

        public override string ToString() { return Nombre; }

        /// <summary>
        /// Paleta personalizada: el color elegido es el primario; secundario y acento son el mismo
        /// color con el tono desplazado +40 y +80 grados; el fondo es una version muy oscura.
        /// </summary>
        public static Paleta DesdeColor(string name, int rgb)
        {
            float h, s, v;
            ColorAHsv(rgb, out h, out s, out v);
            s = Math.Max(s, 0.55f);      // evita paletas grises por colores muy apagados
            v = Math.Max(v, 0.75f);

            return new Paleta(name,
                UtilColor.DesdeHsv(h, 0.55f, 0.07f),
                UtilColor.DesdeHsv(h, s, v),
                UtilColor.DesdeHsv(h + 40f, s, v),
                UtilColor.DesdeHsv(h + 80f, Math.Max(0.4f, s - 0.15f), 1f));
        }

        private static void ColorAHsv(int rgb, out float h, out float s, out float v)
        {
            float r = UtilColor.R(rgb) / 255f, g = UtilColor.G(rgb) / 255f, b = UtilColor.B(rgb) / 255f;
            float max = Math.Max(r, Math.Max(g, b));
            float min = Math.Min(r, Math.Min(g, b));
            float d = max - min;

            v = max;
            s = max <= 0f ? 0f : d / max;
            if (d <= 0f) h = 0f;
            else if (max == r) h = 60f * (((g - b) / d) % 6f);
            else if (max == g) h = 60f * ((b - r) / d + 2f);
            else h = 60f * ((r - g) / d + 4f);
            if (h < 0f) h += 360f;
        }

        public static readonly Paleta[] Todas =
        {
            new Paleta("Neon",      UtilColor.Rgb(10, 10, 24), UtilColor.Rgb(0, 229, 255),   UtilColor.Rgb(180, 60, 255), UtilColor.Rgb(255, 64, 160)),
            new Paleta("Fuego",     UtilColor.Rgb(18, 6, 4),   UtilColor.Rgb(255, 214, 10),  UtilColor.Rgb(255, 111, 0),  UtilColor.Rgb(214, 40, 40)),
            new Paleta("Oceano",    UtilColor.Rgb(4, 14, 24),  UtilColor.Rgb(0, 200, 160),   UtilColor.Rgb(0, 120, 255),  UtilColor.Rgb(160, 230, 255)),
            new Paleta("Atardecer", UtilColor.Rgb(20, 8, 24),  UtilColor.Rgb(255, 94, 98),   UtilColor.Rgb(255, 153, 102), UtilColor.Rgb(255, 206, 84)),
            new Paleta("Bosque",    UtilColor.Rgb(6, 16, 10),  UtilColor.Rgb(120, 255, 150), UtilColor.Rgb(60, 200, 120),  UtilColor.Rgb(230, 255, 120)),
            new Paleta("Monocromo", UtilColor.Rgb(16, 16, 16), UtilColor.Rgb(120, 120, 120), UtilColor.Rgb(200, 200, 200), UtilColor.Rgb(255, 255, 255)),
        };
    }
}
