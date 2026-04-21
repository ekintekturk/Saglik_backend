using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.Utilities.Results;
using Tekturk.Domain.Dtos;
using Tekturk.Domain.Entities;

namespace Tekturk.Business.Abstract
{
    public interface IPatientService
    {

        Task<IDataResult<PatientDetailDto>> GetPatientDetailsAsync(Guid id);
        Task<IDataResult<List<Patient>>> GetAllAsync();
        Task<IDataResult<Patient>> GetByIdAsync(Guid id);
        Task<IResult> AddAsync(Patient patient);
        Task<IResult> UpdateAsync(Patient patient);
        Task<IResult> DeleteAsync(Patient patient);

       
    }

    
}
