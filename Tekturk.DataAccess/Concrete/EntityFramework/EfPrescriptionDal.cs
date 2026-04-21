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
    public class EfPrescriptionDal : EfEntityRepositoryBase<Prescription, ApplicationDbContext>, IPrescriptionDal
    {
        public EfPrescriptionDal(ApplicationDbContext context) : base(context)
        {
        }
    }
}
