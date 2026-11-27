using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace VinkEdu.Domain
{
    public class Tarea
    {
        public int IdTarea { get; set; }
        public ParticipanteArea ParticipanteArea { get; private set; }
        public string Nombre { get; private set; }
        public string Descripcion { get; private set; }
        public DateTime FechaAsignacion { get; private set; }
        public DateTime? FechaInicio { get; private set; }
        public DateTime FechaLimite { get; private set; }
        public DateTime? FechaFinalizacion { get; private set; }
        public EstadoTarea Estado { get; private set; }
        public string Observaciones { get; private set; }
        private Tarea()
        {
        }

        public Tarea(
            ParticipanteArea participanteArea,
            string nombre,
            string descripcion,
            DateTime fechaAsignacion,
            DateTime fechaLimite)
        {
            if (participanteArea == null)
            {
                throw new ArgumentException(
                    "Debe indicar un participante asignado a un área.");
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException(
                    "El nombre de la tarea es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(descripcion))
            {
                throw new ArgumentException(
                    "La descripción de la tarea es obligatoria.");
            }

            if (fechaLimite < fechaAsignacion)
            {
                throw new ArgumentException(
                    "La fecha límite no puede ser anterior a la asignación.");
            }

            ParticipanteArea = participanteArea;
            Nombre = nombre;
            Descripcion = descripcion;
            FechaAsignacion = fechaAsignacion;
            FechaLimite = fechaLimite;
            Estado = EstadoTarea.Pendiente;
            Observaciones = "";
        }

        public void IniciarTarea(DateTime fechaInicio)
        {
            if (Estado != EstadoTarea.Pendiente)
            {
                throw new ArgumentException(
                    "Solo se pueden iniciar tareas pendientes.");
            }

            if (fechaInicio < FechaAsignacion)
            {
                throw new ArgumentException(
                    "La fecha de inicio no puede ser anterior a la asignación.");
            }

            FechaInicio = fechaInicio;
            Estado = EstadoTarea.EnProceso;
        }

        public void CompletarTarea(DateTime fechaFinalizacion)
        {
            if (Estado != EstadoTarea.EnProceso)
            {
                throw new ArgumentException(
                    "Solo se pueden completar tareas en proceso.");
            }

            if (fechaFinalizacion < FechaInicio)
            {
                throw new ArgumentException(
                    "La fecha de finalización no puede ser anterior al inicio.");
            }

            FechaFinalizacion = fechaFinalizacion;
            Estado = EstadoTarea.Completada;
        }

        public void ActualizarObservaciones(string nuevasObservaciones)
        {
            Observaciones = nuevasObservaciones ?? "";
        }

    }
}
