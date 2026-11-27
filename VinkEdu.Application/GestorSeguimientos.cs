
using System;
using System.Collections.Generic;
using VinkEdu.Domain;

namespace VinkEdu.Application
{
    public class GestorSeguimientos
    {
        private List<Seguimiento> seguimientos =
            new List<Seguimiento>();

        public void RegistrarSeguimiento(Seguimiento nuevoSeguimiento)
        {
            if (nuevoSeguimiento == null)
            {
                throw new ArgumentException(
                    "Debe indicar un seguimiento.");
            }

            foreach (Seguimiento seguimiento in seguimientos)
            {
                if (seguimiento.Registro == nuevoSeguimiento.Registro &&
                    seguimiento.FechaSeguimiento.Date ==
                    nuevoSeguimiento.FechaSeguimiento.Date)
                {
                    throw new ArgumentException(
                        "Ya existe un seguimiento para este participante en esa fecha.");
                }
            }

            seguimientos.Add(nuevoSeguimiento);
        }
    }
}

