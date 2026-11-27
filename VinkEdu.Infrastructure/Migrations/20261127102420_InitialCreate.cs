using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VinkEdu.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Areas",
                columns: table => new
                {
                    IdArea = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.IdArea);
                });

            migrationBuilder.CreateTable(
                name: "Personas",
                columns: table => new
                {
                    IdPersona = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Carnet = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "date", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personas", x => x.IdPersona);
                });

            migrationBuilder.CreateTable(
                name: "Curriculums",
                columns: table => new
                {
                    IdCurriculum = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPersona = table.Column<int>(type: "int", nullable: false),
                    Universidad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Carrera = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AntecedentesPenales = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Curriculums", x => x.IdCurriculum);
                    table.ForeignKey(
                        name: "FK_Curriculums_Personas_IdPersona",
                        column: x => x.IdPersona,
                        principalTable: "Personas",
                        principalColumn: "IdPersona",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Registros",
                columns: table => new
                {
                    IdRegistro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPersona = table.Column<int>(type: "int", nullable: false),
                    TipoParticipante = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaIngreso = table.Column<DateTime>(type: "date", nullable: false),
                    FechaPrevistaFinalizacion = table.Column<DateTime>(type: "date", nullable: true),
                    FechaRealFinalizacion = table.Column<DateTime>(type: "date", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registros", x => x.IdRegistro);
                    table.ForeignKey(
                        name: "FK_Registros_Personas_IdPersona",
                        column: x => x.IdPersona,
                        principalTable: "Personas",
                        principalColumn: "IdPersona",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HabilidadesCurriculum",
                columns: table => new
                {
                    IdHabilidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCurriculum = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HabilidadesCurriculum", x => x.IdHabilidad);
                    table.ForeignKey(
                        name: "FK_HabilidadesCurriculum_Curriculums_IdCurriculum",
                        column: x => x.IdCurriculum,
                        principalTable: "Curriculums",
                        principalColumn: "IdCurriculum",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Autorizaciones",
                columns: table => new
                {
                    IdAutorizacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreResponsable = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApellidoResponsable = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CarnetResponsable = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Parentesco = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TelefonoResponsable = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaAutorizacion = table.Column<DateTime>(type: "date", nullable: false),
                    IdRegistro = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autorizaciones", x => x.IdAutorizacion);
                    table.ForeignKey(
                        name: "FK_Autorizaciones_Registros_IdRegistro",
                        column: x => x.IdRegistro,
                        principalTable: "Registros",
                        principalColumn: "IdRegistro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParticipantesAreas",
                columns: table => new
                {
                    IdParticipanteArea = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRegistro = table.Column<int>(type: "int", nullable: false),
                    IdArea = table.Column<int>(type: "int", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParticipantesAreas", x => x.IdParticipanteArea);
                    table.ForeignKey(
                        name: "FK_ParticipantesAreas_Areas_IdArea",
                        column: x => x.IdArea,
                        principalTable: "Areas",
                        principalColumn: "IdArea",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParticipantesAreas_Registros_IdRegistro",
                        column: x => x.IdRegistro,
                        principalTable: "Registros",
                        principalColumn: "IdRegistro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Seguimientos",
                columns: table => new
                {
                    IdSeguimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRegistro = table.Column<int>(type: "int", nullable: false),
                    FechaSeguimiento = table.Column<DateTime>(type: "date", nullable: false),
                    Desempeno = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Avances = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Participacion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ResponsableSeguimiento = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seguimientos", x => x.IdSeguimiento);
                    table.ForeignKey(
                        name: "FK_Seguimientos_Registros_IdRegistro",
                        column: x => x.IdRegistro,
                        principalTable: "Registros",
                        principalColumn: "IdRegistro",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tareas",
                columns: table => new
                {
                    IdTarea = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdParticipanteArea = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "date", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "date", nullable: true),
                    FechaLimite = table.Column<DateTime>(type: "date", nullable: false),
                    FechaFinalizacion = table.Column<DateTime>(type: "date", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tareas", x => x.IdTarea);
                    table.ForeignKey(
                        name: "FK_Tareas_ParticipantesAreas_IdParticipanteArea",
                        column: x => x.IdParticipanteArea,
                        principalTable: "ParticipantesAreas",
                        principalColumn: "IdParticipanteArea",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Areas",
                columns: new[] { "IdArea", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Proyectos relacionados con el apoyo educativo.", "Apoyo Educativo" },
                    { 2, "Proyectos orientados al desarrollo social.", "Desarrollo Social" },
                    { 3, "Proyectos relacionados con el apoyo psicológico.", "Apoyo Psicológico" },
                    { 4, "Proyectos relacionados con la asistencia legal.", "Asistencia Legal" },
                    { 5, "Servicios de asesoramiento y consultoría.", "Servicios de Consultoría" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Areas_Nombre",
                table: "Areas",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Autorizaciones_IdRegistro",
                table: "Autorizaciones",
                column: "IdRegistro",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Curriculums_IdPersona",
                table: "Curriculums",
                column: "IdPersona",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HabilidadesCurriculum_IdCurriculum",
                table: "HabilidadesCurriculum",
                column: "IdCurriculum");

            migrationBuilder.CreateIndex(
                name: "IX_ParticipantesAreas_IdArea",
                table: "ParticipantesAreas",
                column: "IdArea");

            migrationBuilder.CreateIndex(
                name: "IX_ParticipantesAreas_IdRegistro",
                table: "ParticipantesAreas",
                column: "IdRegistro",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_Carnet",
                table: "Personas",
                column: "Carnet",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personas_Correo",
                table: "Personas",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Registros_IdPersona",
                table: "Registros",
                column: "IdPersona");

            migrationBuilder.CreateIndex(
                name: "IX_Seguimientos_IdRegistro",
                table: "Seguimientos",
                column: "IdRegistro");

            migrationBuilder.CreateIndex(
                name: "IX_Tareas_IdParticipanteArea",
                table: "Tareas",
                column: "IdParticipanteArea");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Autorizaciones");

            migrationBuilder.DropTable(
                name: "HabilidadesCurriculum");

            migrationBuilder.DropTable(
                name: "Seguimientos");

            migrationBuilder.DropTable(
                name: "Tareas");

            migrationBuilder.DropTable(
                name: "Curriculums");

            migrationBuilder.DropTable(
                name: "ParticipantesAreas");

            migrationBuilder.DropTable(
                name: "Areas");

            migrationBuilder.DropTable(
                name: "Registros");

            migrationBuilder.DropTable(
                name: "Personas");
        }
    }
}
