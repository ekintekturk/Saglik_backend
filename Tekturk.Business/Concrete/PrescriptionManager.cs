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
    public class PrescriptionManager : IPrescriptionService
    {
        private readonly IPrescriptionDal _prescriptionDal;

        public PrescriptionManager(IPrescriptionDal prescriptionDal)
        {
            _prescriptionDal = prescriptionDal;
        }
        public async Task<IResult> AddAsync(Prescription prescription)
        {
            await _prescriptionDal.AddAsync(prescription);
            return new SuccessResult("Reçete sisteme başarıyla eklendi.");
        }
    }
}
