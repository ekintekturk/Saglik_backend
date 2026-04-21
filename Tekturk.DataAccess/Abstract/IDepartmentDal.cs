using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.DataAccess;
using Tekturk.Domain.Entities;

namespace Tekturk.DataAccess.Abstract
{
    public interface IDepartmentDal : IEntityRepository<Department>

    {
        // IEntityRepository içindeki Add, Update, Delete, Get, GetAll metotları otomatik olarak buraya miras geldi.
        // Eğer ileride Department'a özel, evrensel olmayan karmaşık bir SQL sorgusu gerekirse buraya yazacağız.
    }
}
