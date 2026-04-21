using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Tekturk.Domain.Dtos
{
    public class VaccinationAddDto
    {
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public string VaccineName { get; set; }
        public string DoseNumber { get; set; }
        public DateTime AdministeredDate { get; set; }
    }
}
