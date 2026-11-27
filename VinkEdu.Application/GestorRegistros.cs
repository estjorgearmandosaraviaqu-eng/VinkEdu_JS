using System;
using System.Collections.Generic;
using System.Text;
using VinkEdu.Domain;

namespace VinkEdu.Application
{
    public class GestorRegistros
    {
        private List<Registro> registros = new List<Registro>();
        public void Registrar(Registro nuevoRegistro)
        {
            foreach (Registro registro in registros)
            {
                if (registro.Persona == nuevoRegistro.Persona &&
                    registro.Estado == EstadoRegistro.Aceptado &&
                    registro.FechaRealFinalizacion == null)
                {
                    throw new ArgumentException(
                        "La persona ya tiene una participación activa.");
                }
            }
            registros.Add(nuevoRegistro);
        }
    }
}
