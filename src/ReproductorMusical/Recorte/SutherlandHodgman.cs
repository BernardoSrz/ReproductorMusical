using System.Collections.Generic;
using System.Drawing;

namespace ReproductorMusical.Recorte
{
    /// <summary>
    /// Algoritmo de Sutherland-Hodgman para recortar un poligono contra un rectangulo.
    /// Se recorta contra un borde a la vez (izquierdo, derecho, superior, inferior); la lista de
    /// vertices que sale de un borde es la entrada del siguiente. Para cada arista (prev -> cur):
    ///   - cur dentro,  prev fuera  -> se agrega la interseccion y luego cur
    ///   - cur dentro,  prev dentro -> se agrega cur
    ///   - cur fuera,   prev dentro -> se agrega la interseccion
    ///   - cur fuera,   prev fuera  -> no se agrega nada
    /// Dueno: Tammy.
    /// </summary>
    public static class SutherlandHodgman
    {
        private enum Edge { Left, Right, Top, Bottom }

        /// <summary>Devuelve los vertices del poligono recortado (lista vacia si no hay interseccion).</summary>
        public static List<PointF> Recortar(IList<PointF> polygon, RectangleF window)
        {
            var output = new List<PointF>(polygon);
            output = ClipAgainst(output, window, Edge.Left);
            output = ClipAgainst(output, window, Edge.Right);
            output = ClipAgainst(output, window, Edge.Top);
            output = ClipAgainst(output, window, Edge.Bottom);
            return output;
        }

        private static List<PointF> ClipAgainst(List<PointF> input, RectangleF w, Edge edge)
        {
            var result = new List<PointF>();
            if (input.Count == 0) return result;

            for (int i = 0; i < input.Count; i++)
            {
                PointF current = input[i];
                PointF previous = input[(i + input.Count - 1) % input.Count];
                bool currentInside = Inside(current, w, edge);
                bool previousInside = Inside(previous, w, edge);

                if (currentInside)
                {
                    if (!previousInside) result.Add(Intersect(previous, current, w, edge));
                    result.Add(current);
                }
                else if (previousInside)
                {
                    result.Add(Intersect(previous, current, w, edge));
                }
            }
            return result;
        }

        private static bool Inside(PointF p, RectangleF w, Edge edge)
        {
            switch (edge)
            {
                case Edge.Left: return p.X >= w.Left;
                case Edge.Right: return p.X <= w.Right;
                case Edge.Top: return p.Y >= w.Top;
                default: return p.Y <= w.Bottom;
            }
        }

        private static PointF Intersect(PointF a, PointF b, RectangleF w, Edge edge)
        {
            switch (edge)
            {
                case Edge.Left:
                    return new PointF(w.Left, a.Y + (b.Y - a.Y) * (w.Left - a.X) / (b.X - a.X));
                case Edge.Right:
                    return new PointF(w.Right, a.Y + (b.Y - a.Y) * (w.Right - a.X) / (b.X - a.X));
                case Edge.Top:
                    return new PointF(a.X + (b.X - a.X) * (w.Top - a.Y) / (b.Y - a.Y), w.Top);
                default:
                    return new PointF(a.X + (b.X - a.X) * (w.Bottom - a.Y) / (b.Y - a.Y), w.Bottom);
            }
        }
    }
}
