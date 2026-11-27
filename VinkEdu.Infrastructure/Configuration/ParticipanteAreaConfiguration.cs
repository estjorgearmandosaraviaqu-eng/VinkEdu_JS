using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinkEdu.Domain;

namespace VinkEdu.Infrastructure.Configuration
{
    public class ParticipanteAreaConfiguration : IEntityTypeConfiguration<ParticipanteArea>
    {
        public void Configure(EntityTypeBuilder<ParticipanteArea> builder)
        {
            builder.ToTable("ParticipantesAreas");

            builder.HasKey(pa => pa.IdParticipanteArea);

            builder.Property(pa => pa.IdParticipanteArea)
                .ValueGeneratedOnAdd();

            builder.Property(pa => pa.FechaAsignacion)
                .HasColumnType("date")
                .IsRequired();
        }
    }
}
