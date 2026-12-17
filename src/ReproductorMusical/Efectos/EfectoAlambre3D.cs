using System;
using System.Drawing;
using ReproductorMusical.Audio;
using ReproductorMusical.Geometria3D;
using ReproductorMusical.Graficos2D;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// Efecto 3D con modelos wireframe y proyeccion en perspectiva:
    ///   - un objeto principal (cubo, piramide, octaedro o icosaedro, cambia cada ~10 s) que escala con
    ///     los graves, gira mas rapido con los medios y cambia de color con los agudos
    ///   - un octaedro interior que gira en sentido contrario
    ///   - un piso de rejilla que se aleja hacia el horizonte (muestra la perspectiva)
    /// Dueno: Laura.
    /// </summary>
    public sealed class EfectoAlambre3D : IEfecto
    {
        private const float DistanciaCamara = 5.0f;
        private const float CambiarMallaCada = 10f;

        private readonly MallaAlambrica[] meshes =
        {
            MallaAlambrica.Cubo(), MallaAlambrica.Icosaedro(), MallaAlambrica.Piramide(), MallaAlambrica.Octaedro()
        };
        private readonly MallaAlambrica inner = MallaAlambrica.Octaedro();

        private int meshIndex;
        private float timeInMesh;
        private float angleX, angleY, angleZ;
        private float gridScroll;
        private float bass, mid, treble, rms;

        public string Nombre { get { return "Wireframe 3D"; } }

        public void Actualizar(AudioFrame frame, double deltaSegundos)
        {
            float dt = (float)deltaSegundos;
            bass = Seguir(bass, frame.Graves, dt);
            mid = Seguir(mid, frame.Medios, dt);
            treble = Seguir(treble, frame.Agudos, dt);
            rms = Seguir(rms, frame.Rms, dt);

            float speed = 0.5f + mid * 4f;
            angleY += dt * speed;
            angleX += dt * speed * 0.55f;
            angleZ += dt * (0.15f + treble * 1.5f);
            gridScroll = (gridScroll + dt * (0.4f + rms * 3f)) % 1f;

            timeInMesh += dt;
            if (timeInMesh > CambiarMallaCada)
            {
                timeInMesh = 0f;
                meshIndex = (meshIndex + 1) % meshes.Length;
            }
        }

        public void Dibujar(Lienzo lienzo, Paleta paleta)
        {
            var projection = new Proyeccion(lienzo.Ancho, lienzo.Alto, lienzo.Alto * 1.1f);

            DibujarPiso(lienzo, paleta, projection);

            float scale = 0.95f + bass * 0.75f;
            Matriz4 outer = Matriz4.Traslacion(0f, 0.1f, DistanciaCamara)
                          * Matriz4.RotacionZ(angleZ) * Matriz4.RotacionX(angleX) * Matriz4.RotacionY(angleY)
                          * Matriz4.Escalado(scale, scale, scale);
            int outerColor = paleta.Degradado(0.15f + treble * 0.85f);
            DibujarMalla(lienzo, projection, meshes[meshIndex], outer, outerColor, true);

            float innerScale = 0.42f + bass * 0.30f;
            Matriz4 inside = Matriz4.Traslacion(0f, 0.1f, DistanciaCamara)
                           * Matriz4.RotacionY(-angleY * 1.6f) * Matriz4.RotacionX(-angleX * 1.3f)
                           * Matriz4.Escalado(innerScale, innerScale, innerScale);
            DibujarMalla(lienzo, projection, inner, inside, paleta.Acento, false);
        }

        private static void DibujarMalla(Lienzo lienzo, Proyeccion projection, MallaAlambrica mesh, Matriz4 model, int argb, bool thick)
        {
            Vector3D[] world = model.Transformar(mesh.Vertices);
            foreach (int[] edge in mesh.Aristas)
            {
                PointF a, b;
                if (!projection.IntentarProyectar(world[edge[0]], out a) || !projection.IntentarProyectar(world[edge[1]], out b)) continue;

                int x0 = (int)Math.Floor(a.X + 0.5f), y0 = (int)Math.Floor(a.Y + 0.5f);
                int x1 = (int)Math.Floor(b.X + 0.5f), y1 = (int)Math.Floor(b.Y + 0.5f);
                DibujanteLineas.Bresenham(lienzo, x0, y0, x1, y1, argb);
                if (thick)
                {
                    DibujanteLineas.Bresenham(lienzo, x0 + 1, y0, x1 + 1, y1, argb);
                    DibujanteLineas.Bresenham(lienzo, x0, y0 + 1, x1, y1 + 1, argb);
                }
            }
        }

        /// <summary>Rejilla en el plano y = -1.3: lineas hacia el horizonte y lineas transversales que avanzan.</summary>
        private void DibujarPiso(Lienzo lienzo, Paleta paleta, Proyeccion projection)
        {
            const float y = -1.35f;
            const float nearZ = 1.2f;
            const float farZ = 16f;
            const int lines = 13;

            int baseColor = UtilColor.Escalar(paleta.Secundario, 0.55f);

            // Lineas que se alejan (paralelas al eje Z).
            for (int i = 0; i < lines; i++)
            {
                float x = (i - (lines - 1) / 2f) * 1.1f;
                DibujarLineaMundo(lienzo, projection, new Vector3D(x, y, nearZ), new Vector3D(x, y, farZ), baseColor);
            }

            // Lineas transversales (paralelas al eje X) que se desplazan hacia la camara.
            float halfWidth = (lines - 1) / 2f * 1.1f;
            for (int k = 0; k < 14; k++)
            {
                float z = nearZ + (float)Math.Pow(k + gridScroll, 1.35) * 1.15f;
                if (z > farZ) break;
                float fade = 1f - (z - nearZ) / (farZ - nearZ);
                DibujarLineaMundo(lienzo, projection, new Vector3D(-halfWidth, y, z), new Vector3D(halfWidth, y, z),
                              UtilColor.Escalar(paleta.Primario, 0.12f + 0.5f * fade));
            }
        }

        private static void DibujarLineaMundo(Lienzo lienzo, Proyeccion projection, Vector3D a, Vector3D b, int argb)
        {
            PointF pa, pb;
            if (!projection.IntentarProyectar(a, out pa) || !projection.IntentarProyectar(b, out pb)) return;
            DibujanteLineas.Bresenham(lienzo, (int)Math.Floor(pa.X + 0.5f), (int)Math.Floor(pa.Y + 0.5f),
                                         (int)Math.Floor(pb.X + 0.5f), (int)Math.Floor(pb.Y + 0.5f), argb);
        }

        private static float Seguir(float current, float target, float dt)
        {
            float rate = target > current ? 25f : 7f;
            return current + (target - current) * (1f - (float)Math.Exp(-rate * dt));
        }
    }
}
