using System;

namespace ReproductorMusical.Utilidades
{
    /// <summary>Funciones matematicas pequenas compartidas por todos los modulos.</summary>
    public static class UtilMatematica
    {
        public static float Limitar01(float v)
        {
            return v < 0f ? 0f : (v > 1f ? 1f : v);
        }

        public static float Interpolar(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        /// <summary>Convierte v desde [inMin, inMax] a [outMin, outMax] (sin recortar).</summary>
        public static float Mapear(float v, float inMin, float inMax, float outMin, float outMax)
        {
            return outMin + (v - inMin) * (outMax - outMin) / (inMax - inMin);
        }
    }
}
