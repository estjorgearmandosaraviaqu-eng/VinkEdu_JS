using System;
using System.Collections.Generic;
using System.Text;

namespace VinkEdu.Domain
{
    public class Persona
    {
        public int IdPersona { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Carnet { get; private set; }
        public string Telefono { get; private set; }
        public DateTime FechaNacimiento { get; set; }
        public string Correo { get; set; }
        private Persona()
        {
        }
        public Persona(string nombre, string apellido, string carnet, string telefono, DateTime fechaNacimiento, string correo)
        {
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(carnet) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("Todos los campos son obligatorios.");
            }

            if (carnet.Length != 8)
            {
                throw new ArgumentException("El carnet debe tener exactamente 8 caracteres.");
            }

            if (fechaNacimiento > DateTime.Today)
            {
                throw new ArgumentException("Ingrese una fecha de nacimiento válida.");
            }

            Nombre = nombre;
            Apellido = apellido;
            Carnet = carnet;
            Telefono = telefono;
            FechaNacimiento = fechaNacimiento;
            Correo = correo;
        }
        public void ActualizarTelefono(string nuevoTelefono)
        {
            if (string.IsNullOrWhiteSpace(nuevoTelefono))
            {
                throw new ArgumentException("El teléfono no puede quedar vacío.");
            }

            Telefono = nuevoTelefono;
        }
        public int CalcularEdad()
        {
            int edad = DateTime.Today.Year - FechaNacimiento.Year;

            if (DateTime.Today.Month < FechaNacimiento.Month ||
                (DateTime.Today.Month == FechaNacimiento.Month &&
                 DateTime.Today.Day < FechaNacimiento.Day))
            {
                edad--;
            }

            return edad;
        }
        public bool EsMenorDeEdad()
        {
            return CalcularEdad() < 18;
        }

    }
}
