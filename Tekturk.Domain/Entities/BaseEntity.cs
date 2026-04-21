namespace Tekturk.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public Guid? CreatedUserId { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public Guid? UpdatedUserId { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedDate { get; set; }
    public Guid? DeletedUserId { get; set; }
    public bool IsActive { get; set; } = true; // Soft delete veya aktiflik durumu için
}