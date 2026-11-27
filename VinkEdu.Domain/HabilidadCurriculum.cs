
using System;

namespace VinkEdu.Domain
{
    public class HabilidadCurriculum
    {
        public int IdHabilidad { get; set; }
        public int IdCurriculum { get; private set; }
        public Curriculum Curriculum { get; private set; }
        public string Nombre { get; private set; }

        private HabilidadCurriculum()
        {
        }

        public HabilidadCurriculum(Curriculum curriculum, string nombre)
        {
            if (curriculum == null)
            {
                throw new ArgumentException(
                    "Debe indicar un currículum.");
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException(
                    "El nombre de la habilidad es obligatorio.");
            }

            Curriculum = curriculum;
            Nombre = nombre;
        }
    }
}
