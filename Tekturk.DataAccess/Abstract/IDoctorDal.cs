using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.DataAccess;
using Tekturk.Domain.Entities;

namespace Tekturk.DataAccess.Abstract
{
    public interface IDoctorDal :IEntityRepository<Doctor>
    {
        // özel orguların alanı
    }
}
