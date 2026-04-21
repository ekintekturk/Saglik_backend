namespace Tekturk.Domain.Dtos;

public class DoctorRegisterDto
{
    // 1. Hesap (User) İçin Gerekenler
    public string Email { get; set; }
    public string Password { get; set; }

    // 2. Profil (Doctor) İçin Gerekenler
    public string Title { get; set; }
    public string FullName { get; set; }
  
    public string Specialization { get; set; }
    public Guid DepartmentId { get; set; }
}