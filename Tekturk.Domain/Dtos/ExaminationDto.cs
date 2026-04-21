using System;

namespace Tekturk.Domain.Dtos
{
    public class ExaminationDto 
    {
        public Guid PatientId { get; set; }

       
        public Guid DoctorId { get; set; }

        public string DiagnosisCode { get; set; }
        public string DiagnosisDetails { get; set; }
        public string Medication { get; set; }
        public string Dosage { get; set; }
        public string Instructions { get; set; }
    }
}