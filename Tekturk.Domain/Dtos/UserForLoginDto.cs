namespace Tekturk.Domain.Dtos;

// Kullanıcı giriş yaparken React'tan sadece bu ikisi gelecek
public class UserForLoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}