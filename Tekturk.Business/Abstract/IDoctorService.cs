using Tekturk.Core.Utilities.Results;
using Tekturk.Domain.Entities;

namespace Tekturk.Business.Abstract;

public interface IDoctorService
{
    Task<IDataResult<List<Doctor>>> GetAllAsync();
    Task<IDataResult<Doctor>> GetByIdAsync(Guid id);
    Task<IResult> AddAsync(Doctor doctor);
    Task<IResult> UpdateAsync(Doctor doctor);
    Task<IResult> DeleteAsync(Doctor doctor);
}