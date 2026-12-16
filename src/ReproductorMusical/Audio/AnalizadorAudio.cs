using System;
using ReproductorMusical.Utilidades;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// Convierte un bloque de muestras mono en un <see cref="AudioFrame"/>:
    ///   FormaOnda (amplitud), Espectro (FFT de 1024 puntos con ventana de Hann), Bandas (32 bandas
    ///   en escala logaritmica), Rms y resumen Graves/Medios/Agudos.
    /// No depende de NAudio, por eso se puede probar con senales sinteticas (por ejemplo un tono).
    ///
    /// Escala de nivel: la magnitud se pasa a decibelios y se mapea [-75 dB, -15 dB] -> [0, 1].
    /// Se aplica una pequena inclinacion (+3 dB por octava respecto a 500 Hz) porque la musica tiene
    /// mucha mas energia en graves que en agudos y las barras de la derecha quedarian siempre bajas.
    /// Dueno: Julio.
    /// </summary>
    public sealed class AnalizadorAudio
    {
        public const int TamanoFft = 1024;               // 1024 muestras -> 512 bins utiles

        private const float PisoDb = -75f;
        private const float TechoDb = -15f;
        private const float InclinacionDbPorOctava = 3f;
        private const float BandaMinHz = 40f;
        private const float BandaMaxHz = 16000f;
        private const float VelocidadSubida = 40f;          // sube rapido
        private const float VelocidadBajada = 7f;          // baja suave

        private readonly FFT fft = new FFT(TamanoFft);
        private readonly float[] window = FFT.VentanaHann(TamanoFft);
        private readonly float[] re = new float[TamanoFft];
        private readonly float[] im = new float[TamanoFft];
        private readonly float[] level = new float[AudioFrame.TamanoEspectro];
        private readonly float[] bandLevel = new float[AudioFrame.CantidadBandas];

        private readonly float[] smoothSpectrum = new float[AudioFrame.TamanoEspectro];
        private readonly float[] smoothBands = new float[AudioFrame.CantidadBandas];
        private float smoothRms;

        /// <summary>Olvida el suavizado (al detener o cambiar de cancion).</summary>
        public void Reiniciar()
        {
            Array.Clear(smoothSpectrum, 0, smoothSpectrum.Length);
            Array.Clear(smoothBands, 0, smoothBands.Length);
            smoothRms = 0f;
        }

        /// <summary>
        /// Analiza <paramref name="samples"/> (al menos TamanoFft muestras mono, las mas recientes al final)
        /// y llena <paramref name="frame"/>. dt = segundos desde el cuadro anterior (para el suavizado).
        /// </summary>
        public void Analizar(float[] samples, int sampleRate, double dt, AudioFrame frame)
        {
            if (samples == null || samples.Length < TamanoFft) throw new ArgumentException("Se necesitan " + TamanoFft + " muestras.");
            if (sampleRate <= 0) throw new ArgumentException("Frecuencia de muestreo invalida.");

            // 1) Forma de onda y senal ventaneada.
            for (int i = 0; i < TamanoFft; i++)
            {
                float s = samples[samples.Length - TamanoFft + i];
                if (s > 1f) s = 1f; else if (s < -1f) s = -1f;
                frame.FormaOnda[i] = s;
                re[i] = s * window[i];
                im[i] = 0f;
            }

            // 2) FFT y nivel (0..1) de cada bin.
            fft.Transformar(re, im);
            float binWidth = sampleRate / (float)TamanoFft;
            for (int k = 0; k < AudioFrame.TamanoEspectro; k++)
            {
                // Con ventana de Hann una senoidal de amplitud A da un pico de A*N/4.
                float mag = (float)Math.Sqrt(re[k] * re[k] + im[k] * im[k]) / (TamanoFft / 4f);
                float db = 20f * (float)Math.Log10(Math.Max(mag, 1e-6f));
                db += InclinacionDbPorOctava * (float)Math.Log(Math.Max(k * binWidth, 60f) / 500f, 2.0);
                level[k] = UtilMatematica.Limitar01((db - PisoDb) / (TechoDb - PisoDb));
            }

            // 3) 32 bandas logaritmicas entre 40 Hz y 16 kHz (sin pasar de Nyquist).
            CalcularBandas(sampleRate, binWidth);

            // 4) Suavizado temporal: ataque rapido, caida lenta.
            float attack = 1f - (float)Math.Exp(-VelocidadSubida * dt);
            float release = 1f - (float)Math.Exp(-VelocidadBajada * dt);
            for (int k = 0; k < AudioFrame.TamanoEspectro; k++)
                smoothSpectrum[k] = Seguir(smoothSpectrum[k], level[k], attack, release);
            for (int b = 0; b < AudioFrame.CantidadBandas; b++)
                smoothBands[b] = Seguir(smoothBands[b], bandLevel[b], attack, release);

            Array.Copy(smoothSpectrum, frame.Espectro, AudioFrame.TamanoEspectro);
            Array.Copy(smoothBands, frame.Bandas, AudioFrame.CantidadBandas);

            // 5) Intensidad global (RMS) y resumen por zonas.
            frame.CalcularRms();
            float loud = UtilMatematica.Limitar01(frame.Rms * 3f);
            smoothRms = Seguir(smoothRms, loud, attack, release);
            frame.Rms = smoothRms;
            frame.CalcularResumenBandas();
        }

        private void CalcularBandas(int sampleRate, float binWidth)
        {
            float nyquist = sampleRate / 2f;
            float fMin = BandaMinHz;
            float fMax = Math.Min(BandaMaxHz, nyquist * 0.95f);
            double ratio = fMax / fMin;

            for (int b = 0; b < AudioFrame.CantidadBandas; b++)
            {
                double lo = fMin * Math.Pow(ratio, b / (double)AudioFrame.CantidadBandas);
                double hi = fMin * Math.Pow(ratio, (b + 1) / (double)AudioFrame.CantidadBandas);
                double loBin = lo / binWidth;
                double hiBin = hi / binWidth;

                float value;
                if (hiBin - loBin < 1.0)
                {
                    // Banda mas estrecha que un bin: se interpola entre los dos bins vecinos.
                    value = InterpolarNivel((loBin + hiBin) / 2.0);
                }
                else
                {
                    int first = Math.Max(1, (int)Math.Ceiling(loBin));
                    int last = Math.Min(AudioFrame.TamanoEspectro - 1, (int)Math.Floor(hiBin));
                    value = 0f;
                    for (int k = first; k <= last; k++) value = Math.Max(value, level[k]);
                }
                bandLevel[b] = value;
            }
        }

        private float InterpolarNivel(double bin)
        {
            int i = (int)Math.Floor(bin);
            if (i < 1) return level[1];
            if (i >= AudioFrame.TamanoEspectro - 1) return level[AudioFrame.TamanoEspectro - 1];
            float f = (float)(bin - i);
            return level[i] * (1f - f) + level[i + 1] * f;
        }

        private static float Seguir(float current, float target, float attack, float release)
        {
            float k = target > current ? attack : release;
            return current + (target - current) * k;
        }
    }
}
