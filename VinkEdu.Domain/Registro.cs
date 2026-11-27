using System;
using System.Collections.Generic;
using System.Text;

namespace VinkEdu.Domain
{
    public class Registro
    {
        public int IdRegistro { get; set; }

        public Persona Persona { get; set; }

        public string TipoParticipante { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime? FechaPrevistaFinalizacion { get; set; }

        public DateTime? FechaRealFinalizacion { get; private set; }
        public EstadoRegistro Estado { get; private set; }
        public Autorizacion? Autorizacion { get; set; }
        public Curriculum Curriculum { get; set; }
        private Registro()
{
}
        public Registro(Persona persona, string tipoParticipante, DateTime fechaIngreso, EstadoRegistro estado, Autorizacion? autorizacion, Curriculum curriculum)
        {
            if (persona == null)
            {
                throw new ArgumentException("Debe indicar una persona.");
            }

            if (string.IsNullOrWhiteSpace(tipoParticipante))
            {
                throw new ArgumentException("Debe indicar el tipo de participante.");
            }

            if (persona.EsMenorDeEdad() && autorizacion == null)
            {
                throw new ArgumentException("Los menores de edad necesitan una autorización.");
            }

            if (curriculum == null)
            {
                throw new ArgumentException("El currículum es obligatorio.");
            }

            if (curriculum.Persona != persona)
            {
                throw new ArgumentException("El currículum debe pertenecer a la persona registrada.");
            }

            Persona = persona;
            TipoParticipante = tipoParticipante;
            FechaIngreso = fechaIngreso;
            Estado = estado;
            Autorizacion = autorizacion;
            Curriculum = curriculum;
        }
        public void CambiarEstado(EstadoRegistro nuevoEstado)
        {
            Estado = nuevoEstado;
        }
        public void FinalizarParticipacion(DateTime fecha)
        {
            if (fecha < FechaIngreso)
            {
                throw new ArgumentException(
                    "La fecha de finalización no puede ser anterior a la fecha de ingreso.");
            }

            FechaRealFinalizacion = fecha;
        }
        public void EstablecerFechaPrevistaFinalizacion(DateTime fecha)
        {
            if (fecha < FechaIngreso)
            {
                throw new ArgumentException(
                    "La fecha prevista de finalización no puede ser anterior a la fecha de ingreso."
                );
            }

            FechaPrevistaFinalizacion = fecha;
        }


    }
}
