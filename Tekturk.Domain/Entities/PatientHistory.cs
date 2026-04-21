using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Entities
{
    public class PatientHistory : BaseEntity
    {
        public Guid PatientId { get; set; }
        public string Diagnosis { get; set; } // Tanı
        public string Treatment { get; set; } // Tedavi/Notlar
        public string Medications { get; set; } // İlaçlar (JSON veya string olarak tutabiliriz)

        public virtual Patient? Patient { get; set; }
    }
}
