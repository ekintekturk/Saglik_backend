namespace Tekturk.Domain.Dtos;

// Kullanıcı kayıt olurken React'tan bize bu bilgiler gelecek
public class UserForRegisterDto
{
    public string Email { get; set; }
    public string Password { get; set; }
   
}