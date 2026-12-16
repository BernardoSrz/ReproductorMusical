using System;

namespace ReproductorMusical.Graficos2D
{
    /// <summary>
    /// Circulos y elipses con el algoritmo del punto medio. Version minima del commit base.
    /// Dueno: Bernardo (revisa, amplia y documenta para el informe).
    /// Firmas acordadas: NO cambiar sin avisar.
    /// </summary>
    public static class DibujanteCirculos
    {
        /// <summary>Contorno de circunferencia (punto medio, simetria de 8 octantes).</summary>
        public static void CirculoPuntoMedio(Lienzo lienzo, int cx, int cy, int r, int argb)
        {
            if (r <= 0)
            {
                lienzo.PonerPixel(cx, cy, argb);
                return;
            }

            int x = 0;
            int y = r;
            int d = 1 - r;
            while (x <= y)
            {
                Trazar8(lienzo, cx, cy, x, y, argb);
                x++;
                if (d < 0)
                {
                    d += 2 * x + 1;
                }
                else
                {
                    y--;
                    d += 2 * (x - y) + 1;
                }
            }
        }

        /// <summary>Contorno de elipse alineada a los ejes (punto medio, regiones 1 y 2).</summary>
        public static void ElipsePuntoMedio(Lienzo lienzo, int cx, int cy, int rx, int ry, int argb)
        {
            if (rx <= 0 || ry <= 0)
            {
                DibujanteLineas.Bresenham(lienzo, cx - Math.Max(rx, 0), cy - Math.Max(ry, 0),
                                              cx + Math.Max(rx, 0), cy + Math.Max(ry, 0), argb);
                return;
            }

            double rx2 = (double)rx * rx;
            double ry2 = (double)ry * ry;
            int x = 0;
            int y = ry;
            double dx = 0;
            double dy = 2 * rx2 * y;

            // Region 1: pendiente de la curva menor a 1 en valor absoluto.
            double d1 = ry2 - rx2 * ry + 0.25 * rx2;
            while (dx < dy)
            {
                Trazar4(lienzo, cx, cy, x, y, argb);
                if (d1 < 0)
                {
                    x++;
                    dx += 2 * ry2;
                    d1 += dx + ry2;
                }
                else
                {
                    x++;
                    y--;
                    dx += 2 * ry2;
                    dy -= 2 * rx2;
                    d1 += dx - dy + ry2;
                }
            }

            // Region 2: pendiente mayor a 1.
            double d2 = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - rx2 * ry2;
            while (y >= 0)
            {
                Trazar4(lienzo, cx, cy, x, y, argb);
                if (d2 > 0)
                {
                    y--;
                    dy -= 2 * rx2;
                    d2 += rx2 - dy;
                }
                else
                {
                    y--;
                    x++;
                    dx += 2 * ry2;
                    dy -= 2 * rx2;
                    d2 += dx - dy + rx2;
                }
            }
        }

        /// <summary>Circulo relleno: el mismo recorrido del punto medio, pero dibujando lineas horizontales.</summary>
        public static void CirculoRelleno(Lienzo lienzo, int cx, int cy, int r, int argb)
        {
            if (r <= 0)
            {
                lienzo.PonerPixel(cx, cy, argb);
                return;
            }

            int x = 0;
            int y = r;
            int d = 1 - r;
            while (x <= y)
            {
                lienzo.LineaHorizontal(cx - x, cx + x, cy + y, argb);
                lienzo.LineaHorizontal(cx - x, cx + x, cy - y, argb);
                lienzo.LineaHorizontal(cx - y, cx + y, cy + x, argb);
                lienzo.LineaHorizontal(cx - y, cx + y, cy - x, argb);
                x++;
                if (d < 0)
                {
                    d += 2 * x + 1;
                }
                else
                {
                    y--;
                    d += 2 * (x - y) + 1;
                }
            }
        }

        /// <summary>Elipse rellena (punto medio + lineas horizontales).</summary>
        public static void ElipseRelleno(Lienzo lienzo, int cx, int cy, int rx, int ry, int argb)
        {
            if (rx <= 0 || ry <= 0)
            {
                ElipsePuntoMedio(lienzo, cx, cy, rx, ry, argb);
                return;
            }

            double rx2 = (double)rx * rx;
            double ry2 = (double)ry * ry;
            int x = 0;
            int y = ry;
            double dx = 0;
            double dy = 2 * rx2 * y;

            double d1 = ry2 - rx2 * ry + 0.25 * rx2;
            while (dx < dy)
            {
                lienzo.LineaHorizontal(cx - x, cx + x, cy + y, argb);
                lienzo.LineaHorizontal(cx - x, cx + x, cy - y, argb);
                if (d1 < 0)
                {
                    x++;
                    dx += 2 * ry2;
                    d1 += dx + ry2;
                }
                else
                {
                    x++;
                    y--;
                    dx += 2 * ry2;
                    dy -= 2 * rx2;
                    d1 += dx - dy + ry2;
                }
            }

            double d2 = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - rx2 * ry2;
            while (y >= 0)
            {
                lienzo.LineaHorizontal(cx - x, cx + x, cy + y, argb);
                lienzo.LineaHorizontal(cx - x, cx + x, cy - y, argb);
                if (d2 > 0)
                {
                    y--;
                    dy -= 2 * rx2;
                    d2 += rx2 - dy;
                }
                else
                {
                    y--;
                    x++;
                    dx += 2 * ry2;
                    dy -= 2 * rx2;
                    d2 += dx - dy + rx2;
                }
            }
        }

        private static void Trazar8(Lienzo c, int cx, int cy, int x, int y, int argb)
        {
            c.PonerPixel(cx + x, cy + y, argb);
            c.PonerPixel(cx - x, cy + y, argb);
            c.PonerPixel(cx + x, cy - y, argb);
            c.PonerPixel(cx - x, cy - y, argb);
            c.PonerPixel(cx + y, cy + x, argb);
            c.PonerPixel(cx - y, cy + x, argb);
            c.PonerPixel(cx + y, cy - x, argb);
            c.PonerPixel(cx - y, cy - x, argb);
        }

        private static void Trazar4(Lienzo c, int cx, int cy, int x, int y, int argb)
        {
            c.PonerPixel(cx + x, cy + y, argb);
            c.PonerPixel(cx - x, cy + y, argb);
            c.PonerPixel(cx + x, cy - y, argb);
            c.PonerPixel(cx - x, cy - y, argb);
        }
    }
}
