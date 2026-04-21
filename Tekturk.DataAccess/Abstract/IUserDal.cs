using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.DataAccess;
using Tekturk.Domain.Entities;

namespace Tekturk.DataAccess.Abstract
{
    public interface IUserDal : IEntityRepository<User>
    {
        // Normal Get metodundan farklı olarak detayları (Doktor, Hasta) da getiren özel metodumuz:
        Task<User> GetUserWithDetailsAsync(string email);
    }
}
