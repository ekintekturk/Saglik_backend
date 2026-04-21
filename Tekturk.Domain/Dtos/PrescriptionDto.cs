using System;

namespace Tekturk.Domain.Dtos
{
    public class PrescriptionDto
    {
        public Guid Id { get; set; }
        public string MedicationName { get; set; }
        public string Dosage { get; set; }
        public string Instructions { get; set; }
    }
}