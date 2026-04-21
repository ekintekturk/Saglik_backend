using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.DataAccess;
using Tekturk.Domain.Entities;

namespace Tekturk.DataAccess.Abstract
{
    public interface IPatientDal:IEntityRepository<Patient>
    {
        // include yaoacak özel metot
        Task<Patient?> GetPatientDetailsAsync(Guid id);
    }
}
