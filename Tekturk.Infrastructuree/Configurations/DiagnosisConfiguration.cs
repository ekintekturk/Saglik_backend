using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tekturk.Domain.Entities;

namespace Tekturk.Infrastructure.Configurations;

public class DiagnosisConfiguration : IEntityTypeConfiguration<Diagnosis>
{
    public void Configure(EntityTypeBuilder<Diagnosis> builder)
    {
        builder.ToTable("Diagnoses");

        builder.Property(d => d.Code)
               .IsRequired()
               .HasMaxLength(10); // ICD-10 kodları genelde kısadır (Örn: E11.9)

        builder.Property(d => d.Name)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(d => d.Details)
               .HasMaxLength(1000); // Doktor notu uzun olabilir
    }
}