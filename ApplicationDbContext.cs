using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Domain;
using Tekturk.Domain.Entities;

namespace Tekturk.Infrastructure.Contexts
{
    public  class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // veritabanı tablolarımız dbsetler
        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        // savechanges ezme kısmı
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) 
        {
            // changetracker ile o an veritabanına giden baseentityleri yakalayıyoruz
            var entries = ChangeTracker.Entries<BaseEntity>();
            foreach(var entry in entries)
            {
                switch(entry.State)
                {
                    case EntityState.Added; // yeni bir kayıt ekleniyorsa
                        entry.Entity.CreatedDate = DateTime.UtcNow;
                        break;

                    case EntityState.Modified: // eğer mevcut bir kayıt güncelleniyorsa
                        entry.Entity.UpdatedDate = DateTime.UtcNow;
                        break;
                }
            }
            // tarihleri otomatik bastık sonra ef coreun orjinal kaydetmesini çalıştırıyoruz
            return base.SaveChangesAsync(cancellationToken);
        }
        //İlişkileri ve kısıtlamalar yazılacak
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Infrastructure projesi (Assembly) içindeki tüm Configuration sınıflarını otomatik bulur ve uygular.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
        // konfigürasyonlar burada 
        


    }
    
    
    
}
