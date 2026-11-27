using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class AreaConfiguration : IEntityTypeConfiguration<Area>
    {
        public void Configure(EntityTypeBuilder<Area> builder)
        {
            builder.ToTable("Areas");

            builder.HasKey(a => a.IdArea);

            builder.Property(a => a.IdArea)
                .ValueGeneratedNever();

            builder.Property(a => a.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(a => a.Nombre)
                .IsUnique();

            builder.Property(a => a.Descripcion)
                .IsRequired()
                .HasMaxLength(250);

            builder.HasData(
                new Area(1, "Apoyo Educativo",
                    "Proyectos relacionados con el apoyo educativo."),

                new Area(2, "Desarrollo Social",
                    "Proyectos orientados al desarrollo social."),

                new Area(3, "Apoyo Psicológico",
                    "Proyectos relacionados con el apoyo psicológico."),

                new Area(4, "Asistencia Legal",
                    "Proyectos relacionados con la asistencia legal."),

                new Area(5, "Servicios de Consultoría",
                    "Servicios de asesoramiento y consultoría.")
            );
        }
    }
}
