using System;
using System.Collections.Generic;
using System.Text;
using VinkEdu.Domain;

namespace VinkEdu.Application
{
    public class GestorParticipanteArea
    {
        private List<ParticipanteArea> asignaciones =
            new List<ParticipanteArea>();

        public void AsignarArea(ParticipanteArea nuevaAsignacion)
        {
            if (nuevaAsignacion == null)
            {
                throw new ArgumentException(
                    "Debe indicar una asignación.");
            }

            foreach (ParticipanteArea asignacion in asignaciones)
            {
                if (asignacion.Registro == nuevaAsignacion.Registro)
                {
                    throw new ArgumentException(
                        "Este registro ya tiene un área asignada.");
                }
            }

            asignaciones.Add(nuevaAsignacion);
        }
    }
}

