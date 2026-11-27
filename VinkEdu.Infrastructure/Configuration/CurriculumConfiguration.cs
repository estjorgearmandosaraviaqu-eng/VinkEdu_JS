using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class CurriculumConfiguration : IEntityTypeConfiguration<Curriculum>
    {
        public void Configure(EntityTypeBuilder<Curriculum> builder)
        {
            builder.ToTable("Curriculums");

            builder.HasKey(c => c.IdCurriculum);

            builder.Property(c => c.IdCurriculum)
                .ValueGeneratedOnAdd();

            builder.Property(c => c.Universidad)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Carrera)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.AntecedentesPenales)
                .IsRequired();
        }
    }
}

