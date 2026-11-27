using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class TareaConfiguration : IEntityTypeConfiguration<Tarea>
    {
        public void Configure(EntityTypeBuilder<Tarea> builder)
        {
            builder.ToTable("Tareas");

            builder.HasKey(t => t.IdTarea);

            builder.Property(t => t.IdTarea)
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Descripcion)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(t => t.FechaAsignacion)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(t => t.FechaInicio)
                .HasColumnType("date");

            builder.Property(t => t.FechaLimite)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(t => t.FechaFinalizacion)
                .HasColumnType("date");

            builder.Property(t => t.Estado)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(t => t.Observaciones)
                .HasMaxLength(500)
                .IsRequired();
        }
    }
}

