using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Entities
{
    public class Diagnosis :BaseEntity
    {
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }

        public string Code { get; set; } // Örn: E11.9
        public string Name { get; set; } // Örn: Tip 2 Diyabet
        public string Details { get; set; } // Doktorun notları

        // Navigation Properties
        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}
