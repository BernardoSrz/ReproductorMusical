using System;
using System.Collections.Generic;

namespace ReproductorMusical.Geometria3D
{
    /// <summary>
    /// Modelo "wireframe": solo vertices y aristas (pares de indices). Incluye cubo, piramide,
    /// octaedro e icosaedro, todos centrados en el origen y con radio ~1. Dueno: Laura.
    /// </summary>
    public sealed class MallaAlambrica
    {
        public string Nombre { get; private set; }
        public Vector3D[] Vertices { get; private set; }
        public int[][] Aristas { get; private set; }

        public MallaAlambrica(string name, Vector3D[] vertices, int[][] edges)
        {
            Nombre = name;
            Vertices = vertices;
            Aristas = edges;
        }

        public static MallaAlambrica Cubo()
        {
            float s = 0.7071f;   // radio ~1 desde el centro a un vertice mas o menos
            var v = new Vector3D[8];
            for (int i = 0; i < 8; i++)
                v[i] = new Vector3D((i & 1) == 0 ? -s : s, (i & 2) == 0 ? -s : s, (i & 4) == 0 ? -s : s);

            var edges = new List<int[]>();
            for (int i = 0; i < 8; i++)
                for (int bit = 1; bit <= 4; bit <<= 1)
                    if ((i & bit) == 0) edges.Add(new[] { i, i | bit });

            return new MallaAlambrica("Cubo", v, edges.ToArray());
        }

        public static MallaAlambrica Piramide()
        {
            var v = new[]
            {
                new Vector3D(-0.8f, -0.6f, -0.8f), new Vector3D(0.8f, -0.6f, -0.8f),
                new Vector3D(0.8f, -0.6f, 0.8f), new Vector3D(-0.8f, -0.6f, 0.8f),
                new Vector3D(0f, 0.9f, 0f)
            };
            var e = new[]
            {
                new[] { 0, 1 }, new[] { 1, 2 }, new[] { 2, 3 }, new[] { 3, 0 },
                new[] { 0, 4 }, new[] { 1, 4 }, new[] { 2, 4 }, new[] { 3, 4 }
            };
            return new MallaAlambrica("Piramide", v, e);
        }

        public static MallaAlambrica Octaedro()
        {
            var v = new[]
            {
                new Vector3D(1, 0, 0), new Vector3D(-1, 0, 0),
                new Vector3D(0, 1, 0), new Vector3D(0, -1, 0),
                new Vector3D(0, 0, 1), new Vector3D(0, 0, -1)
            };
            var edges = new List<int[]>();
            for (int i = 0; i < 6; i++)
                for (int j = i + 1; j < 6; j++)
                    if (j != (i ^ 1)) edges.Add(new[] { i, j });   // une todos menos los opuestos
            return new MallaAlambrica("Octaedro", v, edges.ToArray());
        }

        public static MallaAlambrica Icosaedro()
        {
            float t = (1f + (float)Math.Sqrt(5.0)) / 2f;   // razon aurea
            var raw = new[]
            {
                new Vector3D(-1, t, 0), new Vector3D(1, t, 0), new Vector3D(-1, -t, 0), new Vector3D(1, -t, 0),
                new Vector3D(0, -1, t), new Vector3D(0, 1, t), new Vector3D(0, -1, -t), new Vector3D(0, 1, -t),
                new Vector3D(t, 0, -1), new Vector3D(t, 0, 1), new Vector3D(-t, 0, -1), new Vector3D(-t, 0, 1)
            };

            float norm = raw[0].Longitud;
            var v = new Vector3D[raw.Length];
            for (int i = 0; i < raw.Length; i++) v[i] = raw[i] * (1f / norm);

            // Las aristas son los pares de vertices a la distancia minima (lado del icosaedro).
            float edgeLength = 2f / norm;
            var edges = new List<int[]>();
            for (int i = 0; i < v.Length; i++)
                for (int j = i + 1; j < v.Length; j++)
                    if (Math.Abs((v[i] - v[j]).Longitud - edgeLength) < 0.01f) edges.Add(new[] { i, j });

            return new MallaAlambrica("Icosaedro", v, edges.ToArray());
        }
    }
}
