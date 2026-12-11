using System;
using System.Windows.Forms;
using ReproductorMusical.Interfaz;

namespace ReproductorMusical
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new VentanaPrincipal());
        }
    }
}
