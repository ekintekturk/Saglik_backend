using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Tekturk.Core.Utilities.Security.Hashing
{
    public class HashingHelper
    {
        // açık şifreyi alıp hash ve salt üretiyoruz out ile dışarı fırlatıyoruz
        public static void CreatePasswordHash(string password,out byte[] passwordHash, out byte[] passwordSalt)
        {
            using(var hmac = new HMACSHA512()) //.NET teki şifrelem yöntemi
            {
                passwordSalt = hmac.Key;
                passwordHash=hmac.ComputeHash(Encoding.UTF8.GetBytes(password)); // şifreyi byte yapıp eziyoruz
            }

        }

        //giriş yaparken girilen şifreyi alıyor sonra  veritabanındaki saltı kullanarak tekrar eziyoruz
        //eğer sonuç veritabanındaki hashle birebir aynıysa true döner 
        public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using(var hmac=new HMACSHA512(passwordSalt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                for(int i = 0; i<computedHash.Length; i++)
                {
                    //byte ları tek tek karşılaştırıyoruz  bir tanesi uyuşmazsa false dönecek
                    if (computedHash[i] !=passwordHash[i])
                    {
                        return false;
                    }
                }
                return true;
            }
        }
    }
}
