using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Core.Utilities.Results;
using Tekturk.Domain.Dtos;
using Tekturk.Domain.Entities;

namespace Tekturk.Business.Abstract
{
    public interface IAuthService
    {
        Task<IDataResult<User>> Register(UserForRegisterDto userForRegisterDto, Tekturk.Domain.Enums.UserRole role = Tekturk.Domain.Enums.UserRole.Patient);
        Task<IDataResult<string>> Login(UserForLoginDto userForLoginDto); // User yerine string (Token) dönecek
        Task<IResult> UserExists(string email); // mail daha önceden alınmış mı kontrolü için 
        Task<IResult> UpdateProfile(string currentUserEmail, UpdateProfileDto updateProfileDto);
       
    }
}
