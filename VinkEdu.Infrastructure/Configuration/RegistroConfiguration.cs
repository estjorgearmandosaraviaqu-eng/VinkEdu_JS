using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class RegistroConfiguration : IEntityTypeConfiguration<Registro>
    {
        public void Configure(EntityTypeBuilder<Registro> builder)
        {
            builder.ToTable("Registros");

            builder.HasKey(r => r.IdRegistro);

            builder.Property(r => r.IdRegistro)
                .ValueGeneratedOnAdd();

            builder.Property(r => r.TipoParticipante)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(r => r.FechaIngreso)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(r => r.FechaPrevistaFinalizacion)
                .HasColumnType("date");

            builder.Property(r => r.FechaRealFinalizacion)
                .HasColumnType("date");

            builder.Property(r => r.Estado)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();
        }
    }
}

