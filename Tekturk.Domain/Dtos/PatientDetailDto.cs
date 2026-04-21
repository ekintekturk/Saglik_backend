using System;
using System.Collections.Generic;

namespace Tekturk.Domain.Dtos
{
    public class PatientDetailDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }

        // İşte React'in beklediği temiz listeler
        public List<VaccinationDto> Vaccinations { get; set; } = new List<VaccinationDto>();
        public List<PrescriptionDto> Prescriptions { get; set; } = new List<PrescriptionDto>();
        public List<DiagnosisDto> Diagnoses { get; set; } = new List<DiagnosisDto>();
        public List<AppointmentDto> Appointments { get; set; }
    }
}