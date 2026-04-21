using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Domain.Enums;


namespace Tekturk.Domain.Entities
{
    public class User:BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public UserRole Role { get; set; }

        //Navigation Prop User ya hastadır ya da doktor
        public Patient? Patient { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
