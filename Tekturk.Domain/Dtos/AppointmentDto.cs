using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Dtos
{
    

   
        public class AppointmentDto
        {
            public Guid Id { get; set; }
            public string DepartmentName { get; set; }
            public DateTime AppointmentDate { get; set; }
            public string Status { get; set; }
        }
    
}
