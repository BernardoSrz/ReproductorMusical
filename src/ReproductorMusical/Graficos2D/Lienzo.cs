using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ReproductorMusical.Graficos2D
{
    /// <summary>
    /// Lienzo de pixeles del proyecto. TODO el dibujo pasa por <see cref="PonerPixel(int,int,int)"/>:
    /// no se permite usar Graphics.DrawLine / DrawEllipse / RellenarPoligono para las figuras.
    ///
    /// Internamente es un arreglo de enteros ARGB; el Bitmap comparte esa memoria (no se copia nada
    /// en cada cuadro), asi que lo que se dibuja se ve de inmediato al pintar el Bitmap.
    /// Los colores deben ser opacos (alfa = 255); use <see cref="UtilColor.Rgb"/>.
    ///
    /// Recorte del area de visualizacion: <see cref="AreaRecorte"/>. Los pixeles fuera de ese
    /// rectangulo se descartan.
    ///
    /// Dueno: Bernardo (nucleo grafico). Las firmas publicas NO se cambian sin avisar al grupo.
    /// </summary>
    public sealed class Lienzo : IDisposable
    {
        private readonly int[] pixels;
        private GCHandle handle;
        private Rectangle clip;

        public int Ancho { get; private set; }
        public int Alto { get; private set; }

        /// <summary>Bitmap que comparte memoria con el lienzo (solo para mostrarlo en pantalla).</summary>
        public Bitmap Imagen { get; private set; }

        public Lienzo(int width, int height)
        {
            if (width <= 0 || height <= 0) throw new ArgumentException("Tamano de lienzo invalido.");
            Ancho = width;
            Alto = height;
            pixels = new int[width * height];
            handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            Imagen = new Bitmap(width, height, width * 4, PixelFormat.Format32bppPArgb, handle.AddrOfPinnedObject());
            clip = new Rectangle(0, 0, width, height);
        }

        /// <summary>Rectangulo de recorte activo (siempre dentro del lienzo).</summary>
        public Rectangle AreaRecorte
        {
            get { return clip; }
            set { clip = Rectangle.Intersect(value, new Rectangle(0, 0, Ancho, Alto)); }
        }

        public void RestablecerRecorte()
        {
            clip = new Rectangle(0, 0, Ancho, Alto);
        }

        public bool EnRecorte(int x, int y)
        {
            return x >= clip.Left && x < clip.Right && y >= clip.Top && y < clip.Bottom;
        }

        /// <summary>Escribe un pixel si cae dentro del rectangulo de recorte.</summary>
        public void PonerPixel(int x, int y, int argb)
        {
            if (x >= clip.Left && x < clip.Right && y >= clip.Top && y < clip.Bottom)
                pixels[y * Ancho + x] = argb;
        }

        public void PonerPixel(int x, int y, Color color)
        {
            PonerPixel(x, y, color.ToArgb());
        }

        /// <summary>Mezcla un color sobre el pixel existente (alpha entre 0 y 1). Respeta el recorte.</summary>
        public void MezclarPixel(int x, int y, int argb, float alpha)
        {
            if (x < clip.Left || x >= clip.Right || y < clip.Top || y >= clip.Bottom) return;
            int index = y * Ancho + x;
            pixels[index] = UtilColor.Interpolar(pixels[index], argb, alpha);
        }

        /// <summary>Linea horizontal entre x0 y x1 (inclusive). Respeta el recorte. Base de los rellenos.</summary>
        public void LineaHorizontal(int x0, int x1, int y, int argb)
        {
            if (y < clip.Top || y >= clip.Bottom) return;
            if (x0 > x1) { int t = x0; x0 = x1; x1 = t; }
            x0 = Math.Max(x0, clip.Left);
            x1 = Math.Min(x1, clip.Right - 1);
            int row = y * Ancho;
            for (int x = x0; x <= x1; x++) pixels[row + x] = argb;
        }

        /// <summary>Lee un pixel (ignora el recorte). Fuera del lienzo devuelve 0.</summary>
        public int ObtenerPixel(int x, int y)
        {
            if (x < 0 || x >= Ancho || y < 0 || y >= Alto) return 0;
            return pixels[y * Ancho + x];
        }

        /// <summary>Rellena todo el lienzo (ignora el recorte).</summary>
        public void Limpiar(int argb)
        {
            for (int i = 0; i < pixels.Length; i++) pixels[i] = argb;
        }

        /// <summary>Rectangulo relleno (respeta el recorte).</summary>
        public void RellenarRectangulo(int x, int y, int w, int h, int argb)
        {
            int x0 = Math.Max(x, clip.Left);
            int y0 = Math.Max(y, clip.Top);
            int x1 = Math.Min(x + w, clip.Right);
            int y1 = Math.Min(y + h, clip.Bottom);
            for (int yy = y0; yy < y1; yy++)
            {
                int row = yy * Ancho;
                for (int xx = x0; xx < x1; xx++) pixels[row + xx] = argb;
            }
        }

        public void Dispose()
        {
            if (Imagen != null) { Imagen.Dispose(); Imagen = null; }
            if (handle.IsAllocated) handle.Free();
        }
    }
}
