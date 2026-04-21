using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Entities
{
    public class Imaging : BaseEntity
    {
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }

        public string ImagingType { get; set; } // Örn: Akciğer Grafisi, Beyin MR
        public string ResultReport { get; set; } // Radyoloji sonuç raporu
        public string Status { get; set; } // "Bekliyor", "Tamamlandı"

        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}       
