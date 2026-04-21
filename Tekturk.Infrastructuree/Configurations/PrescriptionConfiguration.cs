using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tekturk.Domain.Entities;

namespace Tekturk.Infrastructure.Configurations;

public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.ToTable("Prescriptions");

        builder.Property(p => p.MedicationName)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(p => p.Dosage)
               .IsRequired()
               .HasMaxLength(50); // Örn: Günde 2 kez

        builder.Property(p => p.Instructions)
               .HasMaxLength(250); // Örn: Tok karnına bol su ile
    }
}