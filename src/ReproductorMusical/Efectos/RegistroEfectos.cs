using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// Busca por reflexion todas las clases que implementan IEfecto y crea una instancia de cada una.
    /// Por eso agregar un efecto nuevo NO obliga a modificar archivos de otra persona.
    /// </summary>
    public static class RegistroEfectos
    {
        public static List<IEfecto> CrearTodos()
        {
            var list = new List<IEfecto>();
            foreach (Type type in typeof(RegistroEfectos).Assembly.GetTypes())
            {
                if (type.IsAbstract || type.IsInterface || !typeof(IEfecto).IsAssignableFrom(type)) continue;
                if (type.GetConstructor(Type.EmptyTypes) == null) continue;

                try
                {
                    list.Add((IEfecto)Activator.CreateInstance(type));
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("No se pudo crear el efecto " + type.Name + ": " + ex);
                }
            }

            list.Sort((a, b) => string.Compare(a.Nombre, b.Nombre, StringComparison.CurrentCultureIgnoreCase));
            return list;
        }
    }
}
