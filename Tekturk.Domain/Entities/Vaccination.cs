using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Tekturk.Domain.Entities
{
    public class Vaccination : BaseEntity
    {
        public Guid PatientId { get; set; }

        // ŞOV KISMI: Aşıyı hangi doktorun işlediğini tutalım!
        public Guid DoctorId { get; set; }

        public string VaccineName { get; set; } // Örn: Tetanoz, Biontech
        public string DoseNumber { get; set; } // Örn: 1. Doz, Rapel

        public DateTime AdministeredDate { get; set; } // Vurulma Tarihi

        // HAYAT KURTARAN SORU İŞARETLERİ GELDİ (400 Hatası savar!)
        public virtual Patient? Patient { get; set; }
        public virtual Doctor? Doctor { get; set; }
    }
}
