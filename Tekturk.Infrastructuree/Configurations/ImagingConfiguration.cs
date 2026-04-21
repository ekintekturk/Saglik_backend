using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tekturk.Domain.Entities;

namespace Tekturk.Infrastructure.Configurations;

public class ImagingConfiguration : IEntityTypeConfiguration<Imaging>
{
    public void Configure(EntityTypeBuilder<Imaging> builder)
    {
        builder.ToTable("Imagings");

        builder.Property(i => i.ImagingType)
               .IsRequired()
               .HasMaxLength(100); // Örn: Akciğer Grafisi

        builder.Property(i => i.Status)
               .IsRequired()
               .HasMaxLength(50); // Örn: Bekliyor, Tamamlandı

        builder.Property(i => i.ResultReport)
               .HasMaxLength(2000); // Radyoloji raporları epey uzun olabilir
    }
}