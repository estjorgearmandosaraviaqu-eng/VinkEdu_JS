using System;
using System.Collections.Generic;
using System.Text;

namespace VinkEdu.Domain
{
    public class ParticipanteArea
    {
        public int IdParticipanteArea { get; set; }
        public Registro Registro { get; private set; }
        public Area Area { get; private set; }
        public DateTime FechaAsignacion { get; private set; }
        private ParticipanteArea()
        {
        }

        public ParticipanteArea( Registro registro, Area area, DateTime fechaAsignacion)
        {
            if (registro == null)
            {
                throw new ArgumentException("Debe indicar un registro.");
            }

            if (area == null)
            {
                throw new ArgumentException("Debe seleccionar un área.");
            }
            if (registro.Estado != EstadoRegistro.Aceptado)
            {
                throw new ArgumentException(
                    "Solo se pueden asignar áreas a participantes aceptados.");
            }

            if (fechaAsignacion < registro.FechaIngreso)
            {
                throw new ArgumentException(
                    "La fecha de asignación no puede ser anterior al ingreso.");
            }

            Registro = registro;
            Area = area;
            FechaAsignacion = fechaAsignacion;
        }
    }
}
