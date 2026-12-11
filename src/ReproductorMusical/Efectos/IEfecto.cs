using ReproductorMusical.Audio;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// CONTRATO de todo efecto visual. Para agregar uno basta con crear una clase publica que
    /// implemente IEfecto y tenga constructor sin parametros: aparece sola en el selector de la
    /// interfaz (ver RegistroEfectos). No hay que tocar VentanaPrincipal.
    ///
    ///   Actualizar : se llama una vez por cuadro; aqui se leen los datos del audio y se avanza la animacion.
    ///   Dibujar : dibuja en el lienzo usando SOLO los algoritmos propios y los colores de la paleta.
    ///
    /// Las firmas NO se cambian sin avisar al grupo.
    /// </summary>
    public interface IEfecto
    {
        /// <summary>Nombre que se muestra en el selector.</summary>
        string Nombre { get; }

        void Actualizar(AudioFrame frame, double deltaSegundos);

        void Dibujar(Lienzo lienzo, Paleta paleta);
    }
}
