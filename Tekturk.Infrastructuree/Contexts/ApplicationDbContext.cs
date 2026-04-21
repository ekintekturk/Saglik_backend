using Microsoft.EntityFrameworkCore;
using Tekturk.Domain.Entities;


namespace Tekturk.Infrastructure.Contexts;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Veritabanına yansıyacak tablolarımız (DbSet'ler)
    public DbSet<User> Users { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Diagnosis> Diagnoses { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }
    public DbSet<Vaccination> Vaccinations { get; set; }
    public DbSet<Imaging> Imagings { get; set; }

    public DbSet<Appointment> Appointments { get; set; }

    //  SaveChanges ezme işlemi
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        //  API katmanına geçince IHttpContextAccessor'dan anlık giriş yapan kullanıcının ID'sini buraya çekeceğiz.
        // Şimdilik null bırakıyoruz ki sistem patlamasın.
        Guid? currentUserId = null;

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                    entry.Entity.CreatedUserId = currentUserId;
                    break;

                case EntityState.Modified:
                    // Eğer kayıt siliniyorsa (Soft Delete tetiklendiyse)
                    if (entry.Entity.IsDeleted && entry.Entity.DeletedDate == null)
                    {
                        entry.Entity.DeletedDate = DateTime.UtcNow;
                        entry.Entity.DeletedUserId = currentUserId;
                        entry.Entity.IsActive = false; // Silinen kayıt otomatik inaktif olur
                    }
                    else // Normal bir güncelleme ise
                    {
                        entry.Entity.UpdatedDate = DateTime.UtcNow;
                        entry.Entity.UpdatedUserId = currentUserId;
                    }
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
    // İlişkileri ve kısıtlamaları (Fluent API) yazacağımız yer
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Infrastructure projesi (Assembly) içindeki tüm Configuration sınıflarını otomatik bulur ve uygular.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}