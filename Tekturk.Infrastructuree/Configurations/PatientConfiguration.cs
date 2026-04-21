using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tekturk.Domain.Entities;

namespace Tekturk.Infrastructure.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        // Zorunlu alanlar ve uzunluk kısıtlamaları
        builder.Property(p => p.FullName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(p => p.IdentityNumber)
               .IsRequired()
               .HasMaxLength(11);

        // Benzersizlik (Unique Constraint) kısıtlaması
        // Mock data bile girsen, iki hastaya aynı TCKN'yi verememeni sağlar
        builder.HasIndex(p => p.IdentityNumber)
               .IsUnique();
    }
}