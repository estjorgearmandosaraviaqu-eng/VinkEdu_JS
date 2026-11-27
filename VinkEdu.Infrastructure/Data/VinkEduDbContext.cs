
using Microsoft.EntityFrameworkCore;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Data
{
    public class VinkEduDbContext : DbContext
    {
        public VinkEduDbContext(
            DbContextOptions<VinkEduDbContext> options)
            : base(options)
        {
        }

        // Tablas principales
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Registro> Registros { get; set; }
        public DbSet<Autorizacion> Autorizaciones { get; set; }
        public DbSet<Curriculum> Curriculums { get; set; }
        public DbSet<HabilidadCurriculum> HabilidadesCurriculum { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<ParticipanteArea> ParticipantesAreas { get; set; }
        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Seguimiento> Seguimientos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(VinkEduDbContext).Assembly);

            // Evitar una relación adicional entre Registro y Curriculum
            modelBuilder.Entity<Registro>()
                .Ignore(r => r.Curriculum);

            // PERSONA - REGISTRO (1:N)
            modelBuilder.Entity<Registro>()
                .HasOne(r => r.Persona)
                .WithMany()
                .HasForeignKey("IdPersona");

            // PERSONA - CURRICULUM (1:1)
            modelBuilder.Entity<Curriculum>()
                .HasOne(c => c.Persona)
                .WithOne()
                .HasForeignKey<Curriculum>("IdPersona");

            // REGISTRO - AUTORIZACION (1:0..1)
            modelBuilder.Entity<Autorizacion>()
                .HasOne<Registro>()
                .WithOne(r => r.Autorizacion)
                .HasForeignKey<Autorizacion>("IdRegistro")
                .IsRequired();

            // REGISTRO - PARTICIPANTE AREA (1:0..1)
            modelBuilder.Entity<ParticipanteArea>()
                .HasOne(pa => pa.Registro)
                .WithOne()
                .HasForeignKey<ParticipanteArea>("IdRegistro");

            // AREA - PARTICIPANTE AREA (1:N)
            modelBuilder.Entity<ParticipanteArea>()
                .HasOne(pa => pa.Area)
                .WithMany()
                .HasForeignKey("IdArea");

            // PARTICIPANTE AREA - TAREA (1:N)
            modelBuilder.Entity<Tarea>()
                .HasOne(t => t.ParticipanteArea)
                .WithMany()
                .HasForeignKey("IdParticipanteArea");

            // REGISTRO - SEGUIMIENTO (1:N)
            modelBuilder.Entity<Seguimiento>()
                .HasOne(s => s.Registro)
                .WithMany()
                .HasForeignKey("IdRegistro");

            // CURRICULUM - HABILIDADES (1:N)
            modelBuilder.Entity<HabilidadCurriculum>()
                .HasOne(h => h.Curriculum)
                .WithMany(c => c.Habilidades)
                .HasForeignKey(h => h.IdCurriculum);
        }

    }
}

