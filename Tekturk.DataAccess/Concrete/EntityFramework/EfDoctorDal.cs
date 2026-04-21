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
    public class EfDoctorDal : EfEntityRepositoryBase<Doctor, ApplicationDbContext>, IDoctorDal
    {
        public EfDoctorDal(ApplicationDbContext context) : base(context)
        {

        }

    }
}
