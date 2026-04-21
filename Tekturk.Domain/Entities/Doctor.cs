using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Entities
{
    public class Doctor :BaseEntity
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; } // baseden dolayı guid yaptık int yerine 

        public string Title { get; set; } = string.Empty; // Örn: Prof. Dr., Op. Dr.
        public string Specialization { get; set; } = string.Empty; // Örn: Çocuk Kardiyolojisi

        public User? User { get; set; } = null!;
        public Department? Department { get; set; } = null!;

        public ICollection<Appointment>? Appointments { get; set; } = new List<Appointment>();

    }
}
