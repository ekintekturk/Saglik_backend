using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tekturk.Domain.Entities;

namespace Tekturk.Infrastructure.Configurations;

public class VaccinationConfiguration : IEntityTypeConfiguration<Vaccination>
{
    public void Configure(EntityTypeBuilder<Vaccination> builder)
    {
        builder.ToTable("Vaccinations");

        builder.Property(v => v.VaccineName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(v => v.DoseNumber)
               .IsRequired()
               .HasMaxLength(50); // Örn: 1. Doz, Rapel
    }
}