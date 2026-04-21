using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Business.Abstract;
using Tekturk.Core.Utilities.Results;
using Tekturk.DataAccess.Abstract;
using Tekturk.Domain.Entities;

namespace Tekturk.Business.Concrete
{
    public class UserManager :IUserService
    {
        private readonly IUserDal _userDal;
        public UserManager(IUserDal userDal)
        {
            _userDal = userDal;
        }
        public async Task<IDataResult<List<User>>> GetAllAsync()
        {
            var data = await _userDal.GetAllAsync();
            return new SuccessDataResult<List<User>>(data,"Kullanıcılar başarıyla listelendi.");
        }
    }
}
