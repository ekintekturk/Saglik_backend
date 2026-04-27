using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Business.Abstract;
using Tekturk.Business.Utilities;
using Tekturk.Core.Utilities.Results;
using Tekturk.Core.Utilities.Security.Hashing;
using Tekturk.DataAccess.Abstract;
using Tekturk.Domain.Dtos;
using Tekturk.Domain.Entities;
using Tekturk.Domain.Enums;

namespace Tekturk.Business.Concrete
{
    public class AuthManager :IAuthService
    {
        private readonly IUserDal _userDal;
        private readonly ITokenHelper _tokenHelper;

        //veritabanına kayıt için Iuserdalı alıyoruz
        public AuthManager(IUserDal userDal , ITokenHelper tokenHelper)
        {
            _userDal = userDal;
            _tokenHelper = tokenHelper;
        }
        public async Task<IDataResult<User>> Register(UserForRegisterDto userForRegisterDto, Tekturk.Domain.Enums.UserRole role = Tekturk.Domain.Enums.UserRole.Patient)
        {
            // şifreyi bytlelaraçevirmek için yer ayırıyoruz hash ve salt
            byte[] passwordHash, passwordSalt;

            //hashing helpera şfireyi yollayıp ezdiriyoruz
            HashingHelper.CreatePasswordHash(userForRegisterDto.Password, out passwordHash, out passwordSalt);

            // veritabanına gidecek yeni kullanıcı ->
            var user = new User
            {
                Email = userForRegisterDto.Email,
                PasswordHash = passwordHash, // Ezilmiş şifre
                PasswordSalt = passwordSalt, // Tuz
                Role = role,
                IsActive = true,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow
            };
            // veritabanına kayıt kısmı
            await _userDal.AddAsync(user);
            return new SuccessDataResult<User>(user, "Kullanıcı başarıyla kaydedildi.");
        }
        public async Task<IDataResult<string>> Login(UserForLoginDto userForLoginDto)
        {
            // önce daha önce bu mail kullanılmış mı bakıyoruz
            // Artık sadece User değil, ceplerinde Doktor ve Hasta bilgileriyle dolu bir User geliyor!
            var userToCheck = await _userDal.GetUserWithDetailsAsync(userForLoginDto.Email); ;
            if (userToCheck == null)
            {
                return new ErrorDataResult<string>(default, "Kullanıcı bulunamadı.");
            }
            // mail varsa girdği şifreyi hashinghelper ile veritabanındaki saltla ezip kontrol ediyourz
            if(!HashingHelper.VerifyPasswordHash(userForLoginDto.Password,userToCheck.PasswordHash,userToCheck.PasswordSalt))
            {
                return new ErrorDataResult<string>(default, "Parola hatası.");
            }
            // şifre doğru makineye userı verip bileti alıyruz
            var token = _tokenHelper.CreateToken(userToCheck);
            return new SuccessDataResult<string>(token, "Sisteme başarıyla giriş yapıldı.");
        }

        public async Task<IResult> UserExists(string email)
        {
            //gelen email adresi veritabanında var mı yok mu
            var user =await _userDal.GetAsync(u=>u.Email == email);
            if(user!=null)
            {
                return new ErrorResult("Bu e-posta adresi kullanılıyor.");
            }
            return new SuccessResult();
        }

        public async Task<IResult> UpdateProfile(string currentUserEmail, UpdateProfileDto updateProfileDto)
        {
            // 1. İşlemi yapan kullanıcıyı veritabanından bul
            var user = await _userDal.GetAsync(u => u.Email == currentUserEmail);
            if (user == null)
            {
                return new ErrorResult("Kullanıcı bulunamadı.");
            }

            // 2. Güvenlik Duvarı: Mevcut şifreyi doğru girmiş mi?
            if (string.IsNullOrEmpty(updateProfileDto.CurrentPassword) ||
                !HashingHelper.VerifyPasswordHash(updateProfileDto.CurrentPassword, user.PasswordHash, user.PasswordSalt))
            {
                return new ErrorResult("Güvenlik onayı reddedildi: Mevcut şifrenizi yanlış girdiniz!");
            }

            // 3. Eğer yeni şifre yazılmışsa, yeni şifreyi Hash'le (Ez) ve kaydet
            if (!string.IsNullOrEmpty(updateProfileDto.NewPassword))
            {
                byte[] passwordHash, passwordSalt;
                HashingHelper.CreatePasswordHash(updateProfileDto.NewPassword, out passwordHash, out passwordSalt);

                user.PasswordHash = passwordHash;
                user.PasswordSalt = passwordSalt;
            }

            // 4. Eğer e-posta değiştirilmek isteniyorsa ve eski e-postadan farklıysa
            if (!string.IsNullOrEmpty(updateProfileDto.Email) && updateProfileDto.Email != currentUserEmail)
            {
                // Yeni e-posta başkası tarafından kullanılıyor mu diye bak
                var emailCheck = await UserExists(updateProfileDto.Email);
                if (!emailCheck.Success)
                {
                    return new ErrorResult("Bu yeni e-posta adresi sistemde zaten kayıtlı!");
                }
                user.Email = updateProfileDto.Email;
            }

            // 5. Güncel verileri veritabanına kaydet
            // (Not: Repository yapına göre burası UpdateAsync de olabilir, sendeki yapıya göre Update yaz)
            await _userDal.UpdateAsync(user);

            return new SuccessResult("Profil bilgileriniz başarıyla güncellendi.");
        }
    }
}
