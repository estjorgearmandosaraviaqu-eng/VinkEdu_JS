
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class PersonaConfiguration : IEntityTypeConfiguration<Persona>
    {
        public void Configure(EntityTypeBuilder<Persona> builder)
        {
            // Nombre de la tabla
            builder.ToTable("Personas");

            // Clave primaria
            builder.HasKey(p => p.IdPersona);

            // Identificador autoincremental
            builder.Property(p => p.IdPersona)
                .ValueGeneratedOnAdd();

            // Datos personales
            builder.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Apellido)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Carnet)
                .IsRequired()
                .HasMaxLength(8);

            builder.HasIndex(p => p.Carnet)
                .IsUnique();

            builder.Property(p => p.Telefono)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(p => p.FechaNacimiento)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(p => p.Correo)
                .IsRequired()
                .HasMaxLength(150);

            builder.HasIndex(p => p.Correo)
                .IsUnique();
        }
    }
}
