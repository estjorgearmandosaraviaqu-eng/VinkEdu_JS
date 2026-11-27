
using System;
using System.Collections.Generic;
using VinkEdu.Domain;
using VinkEdu.Application;

namespace VinkEdu.Pruebas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== VINKEDU ==========\n");

            // 1. Crear persona
            Persona persona1 = new Persona(
                "Carlos",
                "Mendez",
                "12345678",
                "70000000",
                new DateTime(2000, 5, 15),
                "carlos@gmail.com"
            );

            // 2. Crear curriculum
            Curriculum curriculum1 = new Curriculum(
                persona1,
                "UNIFRANZ",
                "Ingenieria de Sistemas",
                new List<string>
                {
                    "Programacion",
                    "Trabajo en equipo",
                    "Comunicacion"
                },
                false
            );

            // 3. Crear registro
            Registro registro1 = new Registro(
                persona1,
                "Voluntario",
                DateTime.Today,
                EstadoRegistro.Aceptado,
                null,
                curriculum1
            );

            // 4. Registrar participante
            GestorRegistros gestorRegistros = new GestorRegistros();
            gestorRegistros.Registrar(registro1);

            Console.WriteLine("--- REGISTRO DE CARLOS ---");
            Console.WriteLine("Nombre: " + persona1.Nombre);
            Console.WriteLine("Apellido: " + persona1.Apellido);
            Console.WriteLine("Edad: " + persona1.CalcularEdad());
            Console.WriteLine("Tipo: " + registro1.TipoParticipante);
            Console.WriteLine("Estado: " + registro1.Estado);

            // 5. Mostrar curriculum
            Console.WriteLine("\n--- CURRICULUM DE CARLOS ---");
            Console.WriteLine("Universidad: " + curriculum1.Universidad);
            Console.WriteLine("Carrera: " + curriculum1.Carrera);
            Console.WriteLine("Antecedentes penales: " +
                curriculum1.AntecedentesPenales);

            Console.WriteLine("Habilidades:");

            foreach (HabilidadCurriculum habilidad in curriculum1.Habilidades)
            {
                Console.WriteLine("- " + habilidad.Nombre);
            }

            // 6. Asignar un área
            Area area1 = CatalogoAreas.Areas[0];

            ParticipanteArea asignacion1 = new ParticipanteArea(
                registro1,
                area1,
                DateTime.Today
            );

            GestorParticipanteArea gestorAreas =
                new GestorParticipanteArea();

            gestorAreas.AsignarArea(asignacion1);

            Console.WriteLine("\n--- ASIGNACION DE AREA ---");
            Console.WriteLine("Area: " + asignacion1.Area.Nombre);

            // 7. Crear y registrar una tarea
            Tarea tarea1 = new Tarea(
                asignacion1,
                "Preparar material educativo",
                "Preparar los recursos para el proximo taller educativo.",
                DateTime.Today,
                DateTime.Today.AddDays(7)
            );

            GestorTareas gestorTareas = new GestorTareas();
            gestorTareas.RegistrarTarea(tarea1);

            Console.WriteLine("\n--- GESTION DE TAREAS ---");
            Console.WriteLine("Tarea: " + tarea1.Nombre);
            Console.WriteLine("Descripcion: " + tarea1.Descripcion);
            Console.WriteLine("Estado inicial: " + tarea1.Estado);

            // 8. Iniciar tarea
            tarea1.IniciarTarea(DateTime.Today);

            Console.WriteLine("\nEstado despues de iniciar: " + tarea1.Estado);

            // 9. Completar tarea
            tarea1.CompletarTarea(DateTime.Today.AddDays(2));

            Console.WriteLine("Estado despues de completar: " + tarea1.Estado);
            Console.WriteLine("Fecha de finalizacion: " +
                tarea1.FechaFinalizacion?.ToShortDateString());

            // 10. Registrar seguimiento
            Seguimiento seguimiento1 = new Seguimiento(
                registro1,
                DateTime.Today,
                "Bueno",
                "Preparo el material para el taller educativo.",
                "Activa",
                "Cumplio con las actividades asignadas.",
                "Coordinador del area"
            );

            GestorSeguimientos gestorSeguimientos =
                new GestorSeguimientos();

            gestorSeguimientos.RegistrarSeguimiento(seguimiento1);

            Console.WriteLine("\n--- SEGUIMIENTO DE CARLOS ---");
            Console.WriteLine("Participante: " +
                seguimiento1.Registro.Persona.Nombre);
            Console.WriteLine("Fecha: " +
                seguimiento1.FechaSeguimiento.ToShortDateString());
            Console.WriteLine("Desempeño: " + seguimiento1.Desempeno);
            Console.WriteLine("Avances: " + seguimiento1.Avances);
            Console.WriteLine("Participacion: " + seguimiento1.Participacion);
            Console.WriteLine("Observaciones: " + seguimiento1.Observaciones);
            Console.WriteLine("Responsable: " +
                seguimiento1.ResponsableSeguimiento);

            Console.WriteLine("\n========== FIN DE LAS PRUEBAS ==========");
        }
    }
}


