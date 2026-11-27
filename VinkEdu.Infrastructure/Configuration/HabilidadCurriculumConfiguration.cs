using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class HabilidadCurriculumConfiguration
        : IEntityTypeConfiguration<HabilidadCurriculum>
    {
        public void Configure(EntityTypeBuilder<HabilidadCurriculum> builder)
        {
            builder.ToTable("HabilidadesCurriculum");

            builder.HasKey(h => h.IdHabilidad);

            builder.Property(h => h.IdHabilidad)
                .ValueGeneratedOnAdd();

            builder.Property(h => h.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(h => h.IdCurriculum)
                .IsRequired();
        }
    }
}
