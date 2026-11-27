
using System;
using System.Collections.Generic;

namespace VinkEdu.Domain
{
    public class Curriculum
    {
        public int IdCurriculum { get; set; }
        public Persona Persona { get; set; }
        public string Universidad { get; set; }
        public string Carrera { get; set; }

        public List<HabilidadCurriculum> Habilidades { get; private set; }
            = new List<HabilidadCurriculum>();

        public bool AntecedentesPenales { get; set; }

        private Curriculum()
        {
        }

        public Curriculum(
            Persona persona,
            string universidad,
            string carrera,
            List<string> habilidades,
            bool antecedentesPenales)
        {
            if (persona == null)
            {
                throw new ArgumentException(
                    "Debe indicar una persona.");
            }

            if (string.IsNullOrWhiteSpace(universidad))
            {
                throw new ArgumentException(
                    "Debe indicar la universidad.");
            }

            if (string.IsNullOrWhiteSpace(carrera))
            {
                throw new ArgumentException(
                    "Debe indicar la carrera.");
            }

            if (habilidades == null || habilidades.Count == 0)
            {
                throw new ArgumentException(
                    "Debe registrar al menos una habilidad.");
            }

            Persona = persona;
            Universidad = universidad;
            Carrera = carrera;
            AntecedentesPenales = antecedentesPenales;

            foreach (string habilidad in habilidades)
            {
                Habilidades.Add(
                    new HabilidadCurriculum(this, habilidad));
            }
        }
    }
}
