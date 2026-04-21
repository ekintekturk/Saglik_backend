using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Entities
{
    public class Patient : BaseEntity
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string IdentityNumber { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; } // Doğum Tarihi

        public User? User { get; set; } = null!;
        public ICollection<Appointment>? Appointments { get; set; } = new List<Appointment>();
        public virtual ICollection<Vaccination> Vaccination { get; set; }
        public virtual ICollection<Prescription> Prescription { get; set; } 
        public virtual ICollection<Diagnosis> Diagnoses { get; set; }

    }
}
