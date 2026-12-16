using System;
using System.Drawing;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Recorte
{
    /// <summary>
    /// Algoritmo de Cohen-Sutherland para recortar segmentos contra un rectangulo.
    /// A cada extremo se le asigna un codigo de 4 bits segun la region donde cae:
    ///   LEFT=0001  RIGHT=0010  TOP=0100  BOTTOM=1000   (TOP = Y menor, porque en pantalla Y crece hacia abajo)
    ///   - (c0 | c1) == 0  -> los dos extremos estan dentro: se acepta el segmento.
    ///   - (c0 & c1) != 0  -> los dos extremos estan del mismo lado de afuera: se descarta.
    ///   - en otro caso se mueve un extremo exterior hasta el borde y se repite.
    /// Dueno: Tammy.
    /// </summary>
    public static class CohenSutherland
    {
        private const int Left = 1;
        private const int Right = 2;
        private const int Top = 4;
        private const int Bottom = 8;

        public static int CalcularCodigo(float x, float y, RectangleF r)
        {
            int code = 0;
            if (x < r.Left) code |= Left;
            else if (x > r.Right) code |= Right;
            if (y < r.Top) code |= Top;
            else if (y > r.Bottom) code |= Bottom;
            return code;
        }

        /// <summary>
        /// Recorta el segmento (x0,y0)-(x1,y1) contra el rectangulo. Devuelve false si queda totalmente
        /// fuera; si devuelve true, los extremos quedan reemplazados por los del tramo visible.
        /// </summary>
        public static bool Recortar(RectangleF r, ref float x0, ref float y0, ref float x1, ref float y1)
        {
            int code0 = CalcularCodigo(x0, y0, r);
            int code1 = CalcularCodigo(x1, y1, r);

            while (true)
            {
                if ((code0 | code1) == 0) return true;      // aceptacion trivial
                if ((code0 & code1) != 0) return false;     // rechazo trivial

                int outCode = code0 != 0 ? code0 : code1;
                float x, y;

                if ((outCode & Top) != 0)
                {
                    x = x0 + (x1 - x0) * (r.Top - y0) / (y1 - y0);
                    y = r.Top;
                }
                else if ((outCode & Bottom) != 0)
                {
                    x = x0 + (x1 - x0) * (r.Bottom - y0) / (y1 - y0);
                    y = r.Bottom;
                }
                else if ((outCode & Right) != 0)
                {
                    y = y0 + (y1 - y0) * (r.Right - x0) / (x1 - x0);
                    x = r.Right;
                }
                else
                {
                    y = y0 + (y1 - y0) * (r.Left - x0) / (x1 - x0);
                    x = r.Left;
                }

                if (outCode == code0)
                {
                    x0 = x; y0 = y;
                    code0 = CalcularCodigo(x0, y0, r);
                }
                else
                {
                    x1 = x; y1 = y;
                    code1 = CalcularCodigo(x1, y1, r);
                }
            }
        }

        /// <summary>Recorta el segmento y dibuja solo el tramo visible con Bresenham.</summary>
        public static void DibujarRecortada(Lienzo lienzo, RectangleF window, float x0, float y0, float x1, float y1, int argb)
        {
            if (Recortar(window, ref x0, ref y0, ref x1, ref y1))
            {
                DibujanteLineas.Bresenham(lienzo,
                    (int)Math.Floor(x0 + 0.5f), (int)Math.Floor(y0 + 0.5f),
                    (int)Math.Floor(x1 + 0.5f), (int)Math.Floor(y1 + 0.5f), argb);
            }
        }
    }
}
