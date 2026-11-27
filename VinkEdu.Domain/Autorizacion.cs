using System;
using System.Collections.Generic;
using System.Text;

namespace VinkEdu.Domain
{
    public class Autorizacion
    {
        public int IdAutorizacion { get; set; }
        public string NombreResponsable { get; set; }
        public string ApellidoResponsable { get; set; }
        public string CarnetResponsable { get; set; }
        public string Parentesco { get; set; }
        public string TelefonoResponsable { get; set; }
        public DateTime FechaAutorizacion { get; set; }
        private Autorizacion()
        {
        }
        public Autorizacion(string nombreResponsable, string apellidoResponsable, string carnetResponsable, string parentesco, string telefonoResponsable, DateTime fechaAutorizacion)
        {
            if (string.IsNullOrWhiteSpace(nombreResponsable) ||
                string.IsNullOrWhiteSpace(apellidoResponsable) ||
                string.IsNullOrWhiteSpace(carnetResponsable) ||
                string.IsNullOrWhiteSpace(parentesco) ||
                string.IsNullOrWhiteSpace(telefonoResponsable))
            {
                throw new ArgumentException("Todos los campos son obligatorios.");
            }
            if (fechaAutorizacion > DateTime.Today)
            {
                throw new ArgumentException("La fecha de autorización no puede ser futura.");
            }

            NombreResponsable = nombreResponsable;
            ApellidoResponsable = apellidoResponsable;
            CarnetResponsable = carnetResponsable;
            Parentesco = parentesco;
            TelefonoResponsable = telefonoResponsable;
            FechaAutorizacion = fechaAutorizacion;

        }
    }
}
