using System;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// CONTRATO del reproductor. La interfaz grafica solo conoce esta interfaz:
    /// no sabe si detras hay NAudio o una senal simulada.
    /// <see cref="ObtenerFrame"/> se llama desde el hilo de la interfaz (~60 veces por segundo)
    /// y debe devolver rapido. Dueno: Julio.
    /// </summary>
    public interface IServicioAudio : IDisposable
    {
        bool EstaCargado { get; }
        bool EstaReproduciendo { get; }

        /// <summary>Nombre para mostrar del archivo actual (vacio si no hay).</summary>
        string ArchivoActual { get; }

        /// <summary>Volumen entre 0 y 1.</summary>
        float Volumen { get; set; }

        TimeSpan Posicion { get; }
        TimeSpan Duracion { get; }

        /// <summary>Carga un MP3 o WAV. Lanza excepcion si no se puede abrir.</summary>
        void Cargar(string path);

        void Reproducir();
        void Pausar();
        void Detener();

        /// <summary>Foto del audio actual. En pausa o detenido devuelve silencio.</summary>
        AudioFrame ObtenerFrame();
    }
}
