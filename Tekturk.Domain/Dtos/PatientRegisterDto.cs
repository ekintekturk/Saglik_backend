using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Dtos
{
    public class PatientRegisterDto
    {
        // Hesap İçin
        public string Email { get; set; }
        public string Password { get; set; }

        // Hasta Profili İçin (Senin veritabanında başka alan varsa buraya ekleyebilirsin)
        public string FullName { get; set; }
        public string IdentityNumber { get; set; } // TC Kimlik No
        public DateTime DateOfBirth { get; set; }
    }
}
