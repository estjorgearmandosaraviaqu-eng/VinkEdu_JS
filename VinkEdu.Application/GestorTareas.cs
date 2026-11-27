
using System;
using System.Collections.Generic;
using VinkEdu.Domain;

namespace VinkEdu.Application
{
    public class GestorTareas
    {
        private List<Tarea> tareas = new List<Tarea>();

        public void RegistrarTarea(Tarea nuevaTarea)
        {
            if (nuevaTarea == null)
            {
                throw new ArgumentException(
                    "Debe indicar una tarea.");
            }

            foreach (Tarea tarea in tareas)
            {
                if (tarea.ParticipanteArea == nuevaTarea.ParticipanteArea &&
                    tarea.Nombre == nuevaTarea.Nombre)
                {
                    throw new ArgumentException(
                        "Ya existe una tarea con ese nombre para esta asignación.");
                }
            }

            tareas.Add(nuevaTarea);
        }
    }
}

