using System;
using System.Diagnostics;
using System.IO;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using ReproductorMusical.Utilidades;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// Reproductor real basado en NAudio (solo se usa para decodificar y reproducir).
    /// Cadena de audio:
    ///   AudioFileReader (MP3/WAV) -> ProveedorCopiaMuestras (copia para el analisis) -> VolumeSampleProvider -> WaveOutEvent
    /// El volumen se aplica DESPUES de la copia para que las visualizaciones no se apaguen al bajarlo.
    /// El analisis (FFT, bandas, RMS) lo hace <see cref="AnalizadorAudio"/>, con codigo propio.
    /// Dueno: Julio.
    /// </summary>
    public sealed class ServicioAudioNAudio : IServicioAudio
    {
        private readonly AnalizadorAudio analizador = new AnalizadorAudio();
        private readonly AudioFrame frame = new AudioFrame();
        private readonly float[] samples = new float[AnalizadorAudio.TamanoFft];
        private readonly Stopwatch frameClock = Stopwatch.StartNew();

        private AudioFileReader reader;
        private ProveedorCopiaMuestras tap;
        private VolumeSampleProvider volumeProvider;
        private WaveOutEvent output;

        private string currentFile = string.Empty;
        private float volume = 0.8f;
        private double lastFrameTime;

        public bool EstaCargado { get { return reader != null; } }

        public bool EstaReproduciendo
        {
            get { return output != null && output.PlaybackState == PlaybackState.Playing; }
        }

        public string ArchivoActual { get { return currentFile; } }

        public float Volumen
        {
            get { return volume; }
            set
            {
                volume = UtilMatematica.Limitar01(value);
                if (volumeProvider != null) volumeProvider.Volume = volume;
            }
        }

        public TimeSpan Posicion
        {
            get { return reader != null ? reader.CurrentTime : TimeSpan.Zero; }
        }

        public TimeSpan Duracion
        {
            get { return reader != null ? reader.TotalTime : TimeSpan.Zero; }
        }

        public void Cargar(string path)
        {
            // Se crea todo primero: si el archivo es invalido se lanza la excepcion y se conserva lo anterior.
            var newReader = new AudioFileReader(path);
            WaveOutEvent newOutput = null;
            try
            {
                var newTap = new ProveedorCopiaMuestras(newReader);
                var newVolume = new VolumeSampleProvider(newTap) { Volume = volume };

                newOutput = new WaveOutEvent { DesiredLatency = 100, NumberOfBuffers = 3 };
                newOutput.Init(newVolume.ToWaveProvider());
                newOutput.PlaybackStopped += OnPlaybackStopped;

                ReleaseCurrent();

                reader = newReader;
                tap = newTap;
                volumeProvider = newVolume;
                output = newOutput;
                currentFile = Path.GetFileName(path);
                analizador.Reiniciar();
            }
            catch
            {
                if (newOutput != null) newOutput.Dispose();
                newReader.Dispose();
                throw;
            }
        }

        public void Reproducir()
        {
            if (output != null) output.Play();
        }

        public void Pausar()
        {
            if (output != null) output.Pause();
        }

        public void Detener()
        {
            if (output == null) return;
            output.Stop();
            tap.Rebobinar();
            analizador.Reiniciar();
        }

        public AudioFrame ObtenerFrame()
        {
            double now = frameClock.Elapsed.TotalSeconds;
            double dt = Math.Min(now - lastFrameTime, 0.1);
            lastFrameTime = now;

            if (!EstaReproduciendo)
            {
                frame.Limpiar();
                analizador.Reiniciar();
                frame.EstaReproduciendo = false;
                frame.TiempoSegundos = Posicion.TotalSeconds;
                return frame;
            }

            tap.CopiarUltimas(samples);
            analizador.Analizar(samples, reader.WaveFormat.SampleRate, dt, frame);
            frame.TiempoSegundos = Posicion.TotalSeconds;
            frame.EstaReproduciendo = true;
            return frame;
        }

        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            // Fin natural de la cancion: se deja listo para reproducir otra vez desde el inicio.
            if (reader != null && tap != null && reader.Position >= reader.Length)
            {
                tap.Rebobinar();
                analizador.Reiniciar();
            }
        }

        private void ReleaseCurrent()
        {
            if (output != null)
            {
                output.PlaybackStopped -= OnPlaybackStopped;
                output.Stop();
                output.Dispose();
                output = null;
            }
            if (reader != null)
            {
                reader.Dispose();
                reader = null;
            }
            tap = null;
            volumeProvider = null;
        }

        public void Dispose()
        {
            ReleaseCurrent();
        }
    }
}
