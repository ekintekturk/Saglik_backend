using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Business.Abstract;
using Tekturk.Core.Utilities.Results;
using Tekturk.DataAccess.Abstract;
using Tekturk.Domain.Entities;

namespace Tekturk.Business.Concrete
{
   public class VaccinationManager : IVaccinationService
    {
        private readonly IVaccinationDal _vaccinationDal;
        public VaccinationManager(IVaccinationDal vaccinationDal)
        {
            _vaccinationDal = vaccinationDal;
        }
        public async Task<IResult> AddAsync(Vaccination vaccination)
        {
            await _vaccinationDal.AddAsync(vaccination);
            return new SuccessResult("Aşı kaydı hastanın sistemine başarıyla işlendi.");
        }
    }
}
