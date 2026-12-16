using System;

namespace ReproductorMusical.Graficos2D
{
    /// <summary>
    /// Rasterizacion de lineas. Version minima del commit base para que todos los modulos puedan
    /// compilar y dibujar. Dueno: Bernardo (revisa, amplia y documenta para el informe).
    /// Firmas acordadas: NO cambiar sin avisar.
    /// </summary>
    public static class DibujanteLineas
    {
        /// <summary>Algoritmo DDA (analizador diferencial digital).</summary>
        public static void Dda(Lienzo lienzo, int x0, int y0, int x1, int y1, int argb)
        {
            int dx = x1 - x0;
            int dy = y1 - y0;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
            if (steps == 0)
            {
                lienzo.PonerPixel(x0, y0, argb);
                return;
            }

            float xInc = dx / (float)steps;
            float yInc = dy / (float)steps;
            float x = x0;
            float y = y0;
            for (int i = 0; i <= steps; i++)
            {
                lienzo.PonerPixel((int)Math.Floor(x + 0.5f), (int)Math.Floor(y + 0.5f), argb);
                x += xInc;
                y += yInc;
            }
        }

        /// <summary>Algoritmo de Bresenham (solo aritmetica entera, todos los octantes).</summary>
        public static void Bresenham(Lienzo lienzo, int x0, int y0, int x1, int y1, int argb)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = -Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;

            while (true)
            {
                lienzo.PonerPixel(x0, y0, argb);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        /// <summary>Bresenham con grosor: en cada punto de la recta se estampa un cuadrado de lado "thickness".</summary>
        public static void BresenhamGruesa(Lienzo lienzo, int x0, int y0, int x1, int y1, int thickness, int argb)
        {
            if (thickness <= 1)
            {
                Bresenham(lienzo, x0, y0, x1, y1, argb);
                return;
            }

            int half = thickness / 2;
            int dx = Math.Abs(x1 - x0);
            int dy = -Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;

            while (true)
            {
                lienzo.RellenarRectangulo(x0 - half, y0 - half, thickness, thickness, argb);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }
    }
}
