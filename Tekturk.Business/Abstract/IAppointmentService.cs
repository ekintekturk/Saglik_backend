using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.Utilities.Results;
using Tekturk.Domain.Entities;

namespace Tekturk.Business.Abstract
{
    public interface IAppointmentService
    {
        Task<IDataResult<List<Appointment>>> GetAllAsync();
        Task<IDataResult<Appointment>>GetByIdAsync(Guid id);
        Task<IResult> AddAsync(Appointment appointment);
        Task<IResult> UpdateAsync(Appointment appointment);
        Task<IResult> DeleteAsync(Appointment appointment);


    }
}
