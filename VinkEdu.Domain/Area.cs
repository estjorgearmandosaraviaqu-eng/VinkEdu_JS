using System;
using System.Collections.Generic;
using System.Text;

namespace VinkEdu.Domain
{
    public class Area
    {
        public int IdArea { get; private set; }
        public string Nombre { get; private set; }
        public string Descripcion { get; private set; }

        public Area(int idArea, string nombre, string descripcion)
        {
            IdArea = idArea;
            Nombre = nombre;
            Descripcion = descripcion;
        }
    }
}