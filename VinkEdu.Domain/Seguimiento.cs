using System;
namespace VinkEdu.Domain
{
    public class Seguimiento
    {
        public int IdSeguimiento { get; set; }
        public Registro Registro { get; private set; }
        public DateTime FechaSeguimiento { get; private set; }
        public string Desempeno { get; private set; }
        public string Avances { get; private set; }
        public string Participacion { get; private set; }
        public string Observaciones { get; private set; }
        public string ResponsableSeguimiento { get; private set; }
        private Seguimiento()
        {
        }

        public Seguimiento(
            Registro registro,
            DateTime fechaSeguimiento,
            string desempeno,
            string avances,
            string participacion,
            string observaciones,
            string responsableSeguimiento)
        {
            if (registro == null)
            {
                throw new ArgumentException(
                    "Debe indicar un registro.");
            }

            if (string.IsNullOrWhiteSpace(desempeno))
            {
                throw new ArgumentException(
                    "Debe indicar el desempeño.");
            }

            if (string.IsNullOrWhiteSpace(avances))
            {
                throw new ArgumentException(
                    "Debe registrar los avances.");
            }

            if (string.IsNullOrWhiteSpace(participacion))
            {
                throw new ArgumentException(
                    "Debe indicar la participación.");
            }

            if (string.IsNullOrWhiteSpace(responsableSeguimiento))
            {
                throw new ArgumentException(
                    "Debe indicar al responsable del seguimiento.");
            }

            Registro = registro;
            FechaSeguimiento = fechaSeguimiento;
            Desempeno = desempeno;
            Avances = avances;
            Participacion = participacion;
            Observaciones = observaciones ?? "";
            ResponsableSeguimiento = responsableSeguimiento;
        }
    }
}

