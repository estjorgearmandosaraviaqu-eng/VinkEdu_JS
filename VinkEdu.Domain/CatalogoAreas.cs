using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;

namespace VinkEdu.Domain
{
    public static class CatalogoAreas
    {
        public static readonly List<Area> Areas = new List<Area>
        {
            new Area(1, "Apoyo Educativo",
                "Proyectos relacionados con el apoyo educativo."),

            new Area(2, "Desarrollo Social",
                "Proyectos orientados al desarrollo social."),

            new Area(3, "Apoyo Psicológico",
                "Proyectos relacionados con el apoyo psicológico."),

            new Area(4, "Asistencia Legal",
                "Proyectos relacionados con la asistencia legal."),

            new Area(5, "Servicios de Consultoría",
                "Servicios de asesoramiento y consultoría.")
        };
    }
}
