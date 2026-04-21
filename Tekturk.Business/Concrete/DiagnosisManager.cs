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
    public class DiagnosisManager : IDiagnosisService
    {
        private readonly IDiagnosisDal _diagnosisDal;
        public DiagnosisManager(IDiagnosisDal diagnosisDal)
        {
            _diagnosisDal = diagnosisDal;
        }
        public async Task<IResult> AddAsync(Diagnosis diagnosis)
        {
            await _diagnosisDal.AddAsync(diagnosis);
            return new SuccessResult("Tanı sisteme başarıyla işlendi.");
        }
    }
}
