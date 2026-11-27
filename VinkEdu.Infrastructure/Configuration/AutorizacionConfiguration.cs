using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class AutorizacionConfiguration
        : IEntityTypeConfiguration<Autorizacion>
    {
        public void Configure(EntityTypeBuilder<Autorizacion> builder)
        {
            builder.ToTable("Autorizaciones");

            builder.HasKey(a => a.IdAutorizacion);

            builder.Property(a => a.IdAutorizacion)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.NombreResponsable)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.ApellidoResponsable)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.CarnetResponsable)
                .IsRequired()
                .HasMaxLength(8);

            builder.Property(a => a.Parentesco)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(a => a.TelefonoResponsable)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.FechaAutorizacion)
                .HasColumnType("date")
                .IsRequired();
        }
    }
}