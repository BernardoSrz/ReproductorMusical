using System;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// Transformada rapida de Fourier (FFT) propia: Cooley-Tukey iterativa radix-2 "in place".
    /// Complejidad O(N log N), N debe ser potencia de 2. NO usa NAudio ni ninguna otra biblioteca.
    ///
    /// Idea: la DFT de N puntos se divide en DFT de las muestras pares e impares ("mariposas").
    /// Se reordenan las muestras por inversion de bits y luego se combinan etapas de tamano
    /// 2, 4, 8, ..., N usando factores de giro W = e^(-2*pi*i*k/N) precalculados.
    ///
    /// Dueno: Julio.
    /// </summary>
    public sealed class FFT
    {
        private readonly int n;
        private readonly int[] bitReverse;
        private readonly float[] cos;   // cos(2*pi*k/N), k = 0..N/2-1
        private readonly float[] sin;   // -sin(2*pi*k/N)  (signo de la transformada directa)

        public int Tamano { get { return n; } }

        public FFT(int size)
        {
            if (!EsPotenciaDeDos(size)) throw new ArgumentException("El tamano de la FFT debe ser potencia de 2.", "size");
            n = size;

            bitReverse = new int[n];
            int bits = 0;
            while ((1 << bits) < n) bits++;
            for (int i = 0; i < n; i++)
            {
                int r = 0;
                for (int b = 0; b < bits; b++)
                    if ((i & (1 << b)) != 0) r |= 1 << (bits - 1 - b);
                bitReverse[i] = r;
            }

            cos = new float[n / 2];
            sin = new float[n / 2];
            for (int k = 0; k < n / 2; k++)
            {
                double angle = 2.0 * Math.PI * k / n;
                cos[k] = (float)Math.Cos(angle);
                sin[k] = (float)-Math.Sin(angle);
            }
        }

        public static bool EsPotenciaDeDos(int value)
        {
            return value > 0 && (value & (value - 1)) == 0;
        }

        /// <summary>Ventana de Hann: reduce la "fuga espectral" al cortar la senal en bloques.</summary>
        public static float[] VentanaHann(int size)
        {
            var w = new float[size];
            for (int i = 0; i < size; i++)
                w[i] = 0.5f * (1f - (float)Math.Cos(2.0 * Math.PI * i / (size - 1)));
            return w;
        }

        /// <summary>
        /// FFT directa en el lugar. re e im tienen N elementos: parte real e imaginaria de la entrada
        /// y, al terminar, del resultado.
        /// </summary>
        public void Transformar(float[] re, float[] im)
        {
            if (re == null || im == null || re.Length != n || im.Length != n)
                throw new ArgumentException("Los arreglos deben tener exactamente " + n + " elementos.");

            // 1) Reordenamiento por inversion de bits.
            for (int i = 0; i < n; i++)
            {
                int j = bitReverse[i];
                if (j > i)
                {
                    float t = re[i]; re[i] = re[j]; re[j] = t;
                    t = im[i]; im[i] = im[j]; im[j] = t;
                }
            }

            // 2) Etapas de mariposas: longitud 2, 4, 8, ..., N.
            for (int len = 2; len <= n; len <<= 1)
            {
                int half = len >> 1;
                int step = n / len;   // paso en la tabla de factores de giro
                for (int start = 0; start < n; start += len)
                {
                    for (int k = 0; k < half; k++)
                    {
                        float wr = cos[k * step];
                        float wi = sin[k * step];
                        int a = start + k;
                        int b = a + half;

                        float tr = re[b] * wr - im[b] * wi;
                        float ti = re[b] * wi + im[b] * wr;

                        re[b] = re[a] - tr;
                        im[b] = im[a] - ti;
                        re[a] += tr;
                        im[a] += ti;
                    }
                }
            }
        }
    }
}
