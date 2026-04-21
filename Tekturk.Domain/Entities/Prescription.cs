using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Entities
{
    public class Prescription : BaseEntity
    {
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }

        public string MedicationName { get; set; } // Örn: Glifor 1000mg
        public string Dosage { get; set; } // Örn: Günde 2 kez
        public string Instructions { get; set; } // Örn: Tok karnına

        public virtual Patient? Patient { get; set; }
        public virtual Doctor? Doctor { get; set; }
    }
}