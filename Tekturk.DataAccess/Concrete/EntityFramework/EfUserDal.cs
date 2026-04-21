using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Tekturk.Core.DataAccess.EntityFramework;
using Tekturk.DataAccess.Abstract;
using Tekturk.Domain.Entities;
using Tekturk.Infrastructure.Contexts;

namespace Tekturk.DataAccess.Concrete.EntityFramework
{
    public class EfUserDal : EfEntityRepositoryBase<User, ApplicationDbContext>, IUserDal
    {
        // Sistemden otomatik gelen veritabanını tutacağımız değişken
        private readonly ApplicationDbContext _context;

        // Constructor (Sistem veritabanını buraya enjekte ediyor)
        public EfUserDal(ApplicationDbContext context) : base(context)
        {
            _context = context; // Gelen veritabanını cebe atıyoruz
        }

        public async Task<User> GetUserWithDetailsAsync(string email)
        {
            // using veya new YOK! Direkt cebimizdeki _context'i kullanıyoruz:
            return await _context.Users
                .Include(u => u.Doctor)
                .Include(u => u.Patient)
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}