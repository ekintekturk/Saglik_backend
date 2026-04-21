using System;

namespace Tekturk.Domain.Dtos
{
    public class VaccinationDto
    {
        public Guid Id { get; set; }
        public string VaccineName { get; set; }
        public string DoseNumber { get; set; }
        public DateTime AdministeredDate { get; set; }
    }
}