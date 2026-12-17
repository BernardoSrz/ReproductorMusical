using System;

namespace ReproductorMusical.Geometria3D
{
    /// <summary>Vector / punto 3D inmutable. Dueno: Laura.</summary>
    public struct Vector3D
    {
        public readonly float X;
        public readonly float Y;
        public readonly float Z;

        public Vector3D(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static Vector3D operator +(Vector3D a, Vector3D b) { return new Vector3D(a.X + b.X, a.Y + b.Y, a.Z + b.Z); }
        public static Vector3D operator -(Vector3D a, Vector3D b) { return new Vector3D(a.X - b.X, a.Y - b.Y, a.Z - b.Z); }
        public static Vector3D operator *(Vector3D a, float s) { return new Vector3D(a.X * s, a.Y * s, a.Z * s); }

        public float Longitud { get { return (float)Math.Sqrt(X * X + Y * Y + Z * Z); } }

        public static float Punto(Vector3D a, Vector3D b) { return a.X * b.X + a.Y * b.Y + a.Z * b.Z; }

        public static Vector3D Cruz(Vector3D a, Vector3D b)
        {
            return new Vector3D(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        }

        public override string ToString()
        {
            return "(" + X + ", " + Y + ", " + Z + ")";
        }
    }
}
