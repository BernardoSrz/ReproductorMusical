using System;
using System.Diagnostics;
using ReproductorMusical.Utilidades;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// Audio SIMULADO (120 BPM) para que cada modulo pueda probar sus efectos sin esperar al audio
    /// real. No lee ningun archivo. Se reemplaza por ServicioAudioNAudio (Julio).
    /// </summary>
    public sealed class ServicioAudioSimulado : IServicioAudio
    {
        private static readonly TimeSpan FakeDuration = TimeSpan.FromSeconds(210);

        private readonly Stopwatch clock = new Stopwatch();
        private readonly AudioFrame frame = new AudioFrame();
        private double startOffset;
        private bool playing;
        private float volume = 0.8f;

        public bool EstaCargado { get { return true; } }
        public bool EstaReproduciendo { get { return playing; } }
        public string ArchivoActual { get { return "Senal simulada (modulo de audio pendiente)"; } }

        public float Volumen
        {
            get { return volume; }
            set { volume = UtilMatematica.Limitar01(value); }
        }

        public TimeSpan Duracion { get { return FakeDuration; } }

        public TimeSpan Posicion
        {
            get { return TimeSpan.FromSeconds(Elapsed % FakeDuration.TotalSeconds); }
        }

        private double Elapsed
        {
            get { return playing ? startOffset + clock.Elapsed.TotalSeconds : startOffset; }
        }

        public void Cargar(string path)
        {
            // Se ignora el archivo: la senal es simulada.
            Detener();
        }

        public void Reproducir()
        {
            if (playing) return;
            clock.Restart();
            playing = true;
        }

        public void Pausar()
        {
            if (!playing) return;
            startOffset = Elapsed;
            clock.Stop();
            playing = false;
        }

        public void Detener()
        {
            clock.Reset();
            startOffset = 0;
            playing = false;
        }

        public AudioFrame ObtenerFrame()
        {
            if (!playing)
            {
                frame.Limpiar();
                frame.EstaReproduciendo = false;
                frame.TiempoSegundos = Elapsed;
                return frame;
            }

            double t = Elapsed;
            float kick = (float)Math.Exp(-5.0 * ((t * 2.0) % 1.0));          // 120 BPM
            float hat = (float)Math.Exp(-8.0 * ((t * 4.0 + 0.5) % 1.0));     // contratiempo

            for (int i = 0; i < AudioFrame.CantidadBandas; i++)
            {
                float k = i / (float)(AudioFrame.CantidadBandas - 1);
                float low = kick * (float)Math.Pow(1.0 - k, 2.0);
                float high = hat * (float)Math.Pow(k, 1.5) * 0.7f;
                float wobble = 0.15f * (0.5f + 0.5f * (float)Math.Sin(t * (1.5 + i * 0.37) + i)) * (1f - 0.6f * k);
                frame.Bandas[i] = UtilMatematica.Limitar01(low + high + wobble) * volume;
            }

            for (int j = 0; j < AudioFrame.TamanoEspectro; j++)
            {
                int band = j * AudioFrame.CantidadBandas / AudioFrame.TamanoEspectro;
                float ripple = 0.8f + 0.2f * (float)Math.Sin(j * 0.7 + t * 5.0);
                frame.Espectro[j] = UtilMatematica.Limitar01(frame.Bandas[band] * ripple);
            }

            float amp = (0.15f + 0.6f * kick) * volume;
            for (int i = 0; i < AudioFrame.TamanoFormaOnda; i++)
            {
                double x = i / (double)AudioFrame.TamanoFormaOnda;
                double w = Math.Sin(2 * Math.PI * (x * 4 + t * 2)) * 0.6
                         + Math.Sin(2 * Math.PI * (x * 17 - t * 5)) * 0.3 * (0.3 + hat);
                frame.FormaOnda[i] = Math.Max(-1f, Math.Min(1f, (float)w * amp));
            }

            frame.CalcularRms();
            frame.CalcularResumenBandas();
            frame.TiempoSegundos = t;
            frame.EstaReproduciendo = true;
            return frame;
        }

        public void Dispose()
        {
            clock.Stop();
        }
    }
}
