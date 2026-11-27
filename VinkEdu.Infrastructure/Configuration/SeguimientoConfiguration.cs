using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class SeguimientoConfiguration : IEntityTypeConfiguration<Seguimiento>
    {
        public void Configure(EntityTypeBuilder<Seguimiento> builder)
        {
            builder.ToTable("Seguimientos");

            builder.HasKey(s => s.IdSeguimiento);

            builder.Property(s => s.IdSeguimiento)
                .ValueGeneratedOnAdd();

            builder.Property(s => s.FechaSeguimiento)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(s => s.Desempeno)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Avances)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(s => s.Participacion)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.Observaciones)
                .HasMaxLength(1000);

            builder.Property(s => s.ResponsableSeguimiento)
                .IsRequired()
                .HasMaxLength(150);
        }
    }
}
