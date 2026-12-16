using System;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// CONTRATO entre el modulo de audio y todos los efectos visuales.
    /// Es una "foto" del audio en un instante. Todos los valores ya vienen normalizados:
    ///   FormaOnda : [-1, 1]  amplitud de las ultimas muestras (mono), mas reciente al final.
    ///   Espectro : [0, 1]   magnitud FFT de 512 bins (de 0 Hz a Nyquist).
    ///   Bandas    : [0, 1]   32 bandas (graves a la izquierda, agudos a la derecha).
    ///   Rms, Graves, Medios, Agudos : [0, 1] intensidad global y por zonas.
    /// La instancia se REUTILIZA: no la guarden, copien lo que necesiten durante Actualizar.
    /// Las firmas NO se cambian sin avisar al grupo. Dueno: Julio.
    /// </summary>
    public sealed class AudioFrame
    {
        public const int TamanoFormaOnda = 1024;
        public const int TamanoEspectro = 512;
        public const int CantidadBandas = 32;

        public float[] FormaOnda { get; private set; }
        public float[] Espectro { get; private set; }
        public float[] Bandas { get; private set; }

        public float Rms { get; set; }
        public float Graves { get; set; }
        public float Medios { get; set; }
        public float Agudos { get; set; }

        /// <summary>Posicion de reproduccion en segundos.</summary>
        public double TiempoSegundos { get; set; }

        public bool EstaReproduciendo { get; set; }

        public AudioFrame()
        {
            FormaOnda = new float[TamanoFormaOnda];
            Espectro = new float[TamanoEspectro];
            Bandas = new float[CantidadBandas];
        }

        /// <summary>Pone todo en silencio.</summary>
        public void Limpiar()
        {
            Array.Clear(FormaOnda, 0, FormaOnda.Length);
            Array.Clear(Espectro, 0, Espectro.Length);
            Array.Clear(Bandas, 0, Bandas.Length);
            Rms = Graves = Medios = Agudos = 0f;
        }

        /// <summary>Calcula Rms a partir de FormaOnda.</summary>
        public void CalcularRms()
        {
            double sum = 0;
            for (int i = 0; i < FormaOnda.Length; i++) sum += FormaOnda[i] * FormaOnda[i];
            Rms = (float)Math.Sqrt(sum / FormaOnda.Length);
        }

        /// <summary>Calcula Graves (bandas 0-5), Medios (6-17) y Agudos (18-31) a partir de Bandas.</summary>
        public void CalcularResumenBandas()
        {
            Graves = Average(Bandas, 0, 6);
            Medios = Average(Bandas, 6, 18);
            Agudos = Average(Bandas, 18, CantidadBandas);
        }

        private static float Average(float[] a, int from, int to)
        {
            float s = 0f;
            for (int i = from; i < to; i++) s += a[i];
            return s / (to - from);
        }
    }
}
