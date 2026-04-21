using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Dtos
{
    public class AppointmentAddDto
    {
        // React'ten gelen UserId'yi alacağız, backend'de gerçek PatientId'yi biz bulacağız.
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Notes { get; set; }
    }
}
