using Tekturk.Core.DataAccess;
using Tekturk.Domain.Entities;

namespace Tekturk.DataAccess.Abstract
{
    public interface IPrescriptionDal : IEntityRepository<Prescription>
    {
    }
}