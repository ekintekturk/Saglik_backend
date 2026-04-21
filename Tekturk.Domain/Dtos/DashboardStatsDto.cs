using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tekturk.Domain.Dtos
{
    public class DashboardStatsDto
    {
        public int TotalPatients { get; set; }
        public int PediatricPatients { get; set; } // 18 yaş altı
        public int SeniorPatients { get; set; }    // 65 yaş üstü
        public int TodayAppointments { get; set; }
        public int ActiveAppointments { get; set; }
        public int TotalPrescriptions { get; set; }
    }
}
