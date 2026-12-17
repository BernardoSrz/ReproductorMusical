using System.Drawing;

namespace ReproductorMusical.Geometria3D
{
    /// <summary>
    /// Proyeccion en perspectiva. La camara esta en el origen mirando hacia +Z; el plano de
    /// proyeccion esta a distancia "DistanciaFocal". Por semejanza de triangulos:
    ///   x_pantalla = cx + DistanciaFocal * x / z
    ///   y_pantalla = cy - DistanciaFocal * y / z        (Y de pantalla crece hacia abajo)
    /// Cuanto mas lejos (z grande) menor es el objeto en pantalla: eso es la perspectiva.
    /// Los puntos con z menor o igual a PlanoCercano (detras de la camara) no se pueden proyectar.
    /// Dueno: Laura.
    /// </summary>
    public sealed class Proyeccion
    {
        public float DistanciaFocal { get; set; }
        public float PlanoCercano { get; set; }
        public float CentroX { get; private set; }
        public float CentroY { get; private set; }

        public Proyeccion(int screenWidth, int screenHeight, float focalLength)
        {
            CentroX = screenWidth / 2f;
            CentroY = screenHeight / 2f;
            DistanciaFocal = focalLength;
            PlanoCercano = 0.1f;
        }

        public bool IntentarProyectar(Vector3D p, out PointF screen)
        {
            if (p.Z <= PlanoCercano)
            {
                screen = PointF.Empty;
                return false;
            }
            screen = new PointF(CentroX + DistanciaFocal * p.X / p.Z, CentroY - DistanciaFocal * p.Y / p.Z);
            return true;
        }
    }
}
