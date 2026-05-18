using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Domain.Entities;

namespace Tekturk.Infrastructure.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);

            // seed data veritabanıa otomatik hardcoded veriii
            builder.HasData(
                new Department
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Dahiliye",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new Department
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Kardiyoloji",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new Department
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Göz Hastalıkları",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                }


                );
                
        }


    }
}
