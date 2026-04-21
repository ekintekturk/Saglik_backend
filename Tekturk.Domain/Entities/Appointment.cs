using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Entities
{
    public class Appointment:BaseEntity
    {
        public Guid PatientId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }

        public string Notes { get; set; } = string.Empty; // Hastanın şikayeti
        public string Status { get; set; } = "Active"; // Active, Cancelled, Completed
        public Patient? Patient { get; set; }
        public Doctor? Doctor{ get; set; }
    }
}
