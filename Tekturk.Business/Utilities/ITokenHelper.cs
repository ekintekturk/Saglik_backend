using Tekturk.Domain.Entities;

namespace Tekturk.Business.Utilities;

public interface ITokenHelper
{
    string CreateToken(User user);
}