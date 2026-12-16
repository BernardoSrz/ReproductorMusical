using System;
using NAudio.Wave;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// Se coloca entre el lector de audio y la salida: deja pasar las muestras sin tocarlas y
    /// ademas guarda una copia (mezclada a mono) en un buffer circular. El analizador lee de ahi
    /// las ultimas muestras para calcular la forma de onda y la FFT.
    /// Dueno: Julio.
    /// </summary>
    public sealed class ProveedorCopiaMuestras : ISampleProvider
    {
        private const int RingSize = 8192;           // potencia de 2
        private const int RingMask = RingSize - 1;

        private readonly AudioFileReader reader;
        private readonly int channels;
        private readonly float[] ring = new float[RingSize];
        private readonly object sync = new object();
        private int writePos;

        public ProveedorCopiaMuestras(AudioFileReader reader)
        {
            this.reader = reader;
            channels = Math.Max(1, reader.WaveFormat.Channels);
        }

        public WaveFormat WaveFormat
        {
            get { return reader.WaveFormat; }
        }

        /// <summary>Lo llama el hilo de audio.</summary>
        public int Read(float[] buffer, int offset, int count)
        {
            lock (sync)
            {
                int read = reader.Read(buffer, offset, count);
                for (int i = 0; i + channels <= read; i += channels)
                {
                    float sum = 0f;
                    for (int c = 0; c < channels; c++) sum += buffer[offset + i + c];
                    ring[writePos] = sum / channels;
                    writePos = (writePos + 1) & RingMask;
                }
                return read;
            }
        }

        /// <summary>Copia en dest las ultimas dest.Length muestras mono (la mas reciente al final).</summary>
        public void CopiarUltimas(float[] dest)
        {
            lock (sync)
            {
                int start = (writePos - dest.Length) & RingMask;
                for (int i = 0; i < dest.Length; i++) dest[i] = ring[(start + i) & RingMask];
            }
        }

        /// <summary>Vuelve al inicio de la cancion y limpia el buffer (con el hilo de audio sincronizado).</summary>
        public void Rebobinar()
        {
            lock (sync)
            {
                reader.Position = 0;
                Array.Clear(ring, 0, ring.Length);
                writePos = 0;
            }
        }

        public void LimpiarBuffer()
        {
            lock (sync)
            {
                Array.Clear(ring, 0, ring.Length);
                writePos = 0;
            }
        }
    }
}
