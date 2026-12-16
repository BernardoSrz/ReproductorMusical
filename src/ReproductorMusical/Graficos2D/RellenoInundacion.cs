using System.Collections.Generic;
using System.Drawing;

namespace ReproductorMusical.Graficos2D
{
    /// <summary>
    /// Relleno por inundacion (Flood Fill). Version minima del commit base: 4 vecinos con pila
    /// explicita (sin recursion, para no desbordar la pila). Respeta el recorte del lienzo.
    /// Dueno: Bernardo (revisa, amplia y documenta para el informe).
    /// </summary>
    public static class RellenoInundacion
    {
        public static void Rellenar4Vecinos(Lienzo lienzo, int startX, int startY, int fillArgb)
        {
            if (!lienzo.EnRecorte(startX, startY)) return;
            int target = lienzo.ObtenerPixel(startX, startY);
            if (target == fillArgb) return;

            var stack = new Stack<long>();
            stack.Push(Empaquetar(startX, startY));
            while (stack.Count > 0)
            {
                long p = stack.Pop();
                int x = (int)(p >> 32);
                int y = (int)(p & 0xFFFFFFFFL);
                if (!lienzo.EnRecorte(x, y) || lienzo.ObtenerPixel(x, y) != target) continue;

                lienzo.PonerPixel(x, y, fillArgb);
                stack.Push(Empaquetar(x + 1, y));
                stack.Push(Empaquetar(x - 1, y));
                stack.Push(Empaquetar(x, y + 1));
                stack.Push(Empaquetar(x, y - 1));
            }
        }

        /// <summary>
        /// Flood Fill por lineas de barrido (scanline): en vez de apilar pixel a pixel, llena tramos
        /// horizontales completos y apila solo los tramos de arriba y abajo. Mucho mas rapido.
        /// Con eightConnected = true tambien cruza por las diagonales.
        /// </summary>
        public static void RellenarPorBarrido(Lienzo lienzo, int startX, int startY, int fillArgb, bool eightConnected)
        {
            if (!lienzo.EnRecorte(startX, startY)) return;
            int target = lienzo.ObtenerPixel(startX, startY);
            if (target == fillArgb) return;

            var stack = new Stack<Point>();
            stack.Push(new Point(startX, startY));
            while (stack.Count > 0)
            {
                Point p = stack.Pop();
                if (!lienzo.EnRecorte(p.X, p.Y) || lienzo.ObtenerPixel(p.X, p.Y) != target) continue;

                int left = p.X;
                while (lienzo.EnRecorte(left - 1, p.Y) && lienzo.ObtenerPixel(left - 1, p.Y) == target) left--;
                int right = p.X;
                while (lienzo.EnRecorte(right + 1, p.Y) && lienzo.ObtenerPixel(right + 1, p.Y) == target) right++;

                lienzo.LineaHorizontal(left, right, p.Y, fillArgb);

                int from = eightConnected ? left - 1 : left;
                int to = eightConnected ? right + 1 : right;
                ApilarTramos(lienzo, stack, from, to, p.Y - 1, target);
                ApilarTramos(lienzo, stack, from, to, p.Y + 1, target);
            }
        }

        public static void RellenarPorBarrido(Lienzo lienzo, int startX, int startY, int fillArgb)
        {
            RellenarPorBarrido(lienzo, startX, startY, fillArgb, false);
        }

        private static void ApilarTramos(Lienzo lienzo, Stack<Point> stack, int from, int to, int y, int target)
        {
            bool inSpan = false;
            for (int x = from; x <= to; x++)
            {
                bool match = lienzo.EnRecorte(x, y) && lienzo.ObtenerPixel(x, y) == target;
                if (match && !inSpan) stack.Push(new Point(x, y));
                inSpan = match;
            }
        }

        private static long Empaquetar(int x, int y)
        {
            return ((long)x << 32) | (uint)y;
        }
    }
}
