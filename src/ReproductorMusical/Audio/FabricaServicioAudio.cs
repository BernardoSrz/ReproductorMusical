using System;
using System.Linq;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// Unico lugar donde se decide que implementacion de audio usa la aplicacion.
    /// Normalmente es el reproductor real con NAudio. Si se ejecuta con el argumento --demo
    /// (Propiedades del proyecto > Depurar > Argumentos de la linea de comandos) se usa la senal
    /// simulada, util para probar efectos sin audio.
    /// </summary>
    public static class FabricaServicioAudio
    {
        public static IServicioAudio Crear()
        {
            bool demo = Environment.GetCommandLineArgs().Any(a => string.Equals(a, "--demo", StringComparison.OrdinalIgnoreCase));
            return demo ? (IServicioAudio)new ServicioAudioSimulado() : new ServicioAudioNAudio();
        }
    }
}
