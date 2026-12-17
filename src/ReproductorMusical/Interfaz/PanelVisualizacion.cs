using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Interfaz
{
    /// <summary>
    /// Panel que muestra el lienzo escalado y centrado (mantiene la proporcion).
    /// Solo PINTA el resultado final del Lienzo; las figuras no se dibujan con GDI+.
    /// </summary>
    public sealed class PanelVisualizacion : Panel
    {
        private readonly Lienzo lienzo;

        public PanelVisualizacion(Lienzo lienzo)
        {
            this.lienzo = lienzo;
            BackColor = Color.Black;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Evita parpadeo: OnPaint ya cubre todo el area.
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            float scale = Math.Min(ClientSize.Width / (float)lienzo.Ancho, ClientSize.Height / (float)lienzo.Alto);
            int w = (int)(lienzo.Ancho * scale);
            int h = (int)(lienzo.Alto * scale);
            if (w <= 0 || h <= 0) return;

            var dest = new Rectangle((ClientSize.Width - w) / 2, (ClientSize.Height - h) / 2, w, h);
            g.InterpolationMode = InterpolationMode.Bilinear;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(lienzo.Imagen, dest);
        }
    }
}
