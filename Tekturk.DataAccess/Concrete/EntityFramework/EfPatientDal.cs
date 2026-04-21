using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.DataAccess.EntityFramework;
using Tekturk.DataAccess.Abstract;
using Tekturk.Domain.Entities;
using Tekturk.Infrastructure.Contexts;

namespace Tekturk.DataAccess.Concrete.EntityFramework
{
    public class EfPatientDal :EfEntityRepositoryBase<Patient,ApplicationDbContext>,IPatientDal
    {
        private readonly ApplicationDbContext _context;
        public EfPatientDal(ApplicationDbContext context):base(context)
        {
            _context = context;
        }
        public async Task<Patient?> GetPatientDetailsAsync(Guid id)
        {
            return await _context.Patients
                .Include(p => p.Vaccination)
                .Include(p => p.Diagnoses)
                .Include(p => p.Prescription)
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Doctor) // SİHİRLİ SATIR! "Randevuyu getir, içindeki Doktoru da getir!"
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
