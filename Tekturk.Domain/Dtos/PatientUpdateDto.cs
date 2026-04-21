using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Dtos
{

    
        public class PatientUpdateDto
        {
            public Guid Id { get; set; }
            public string FullName { get; set; }
            public string IdentityNumber { get; set; }
            public DateTime DateOfBirth { get; set; }
        }
    }

