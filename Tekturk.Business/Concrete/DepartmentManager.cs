using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekturk.Business.Abstract;
using Tekturk.Core.Utilities.Results;
using Tekturk.DataAccess.Abstract;
using Tekturk.DataAccess.Concrete.EntityFramework;
using Tekturk.Domain.Entities;

namespace Tekturk.Business.Concrete
{
   public class DepartmentManager :IDepartmentService
    {
        private readonly IDepartmentDal _departmentDal;
        
        // dependency Injecton: manager dbctx i asla tanımaz sadece dal tanır

    public DepartmentManager(IDepartmentDal departmentDal)
        {
            _departmentDal = departmentDal;
        }
        
    public async Task<IDataResult<IEnumerable<object>>>GetAllActiveDepartmentAsync()
        {
            try
            {
                // dataaccessteki evrensel filter (expression) burada işe yarıyor
                var departments = await _departmentDal.GetAllAsync(d => d.IsActive && d.IsDeleted == false);

                //fronta karmaşık veritanını loglarını değil sadece ihtiyaç olan id ve name gidiyor
                var mappedDepartments = departments.Select(d => new { d.Id, d.Name });

                // successdataresult burada devreye giriyor
                return new SuccessDataResult<IEnumerable<object>>(mappedDepartments, "Poliklinikler başarıyla listelendi.");
            }
            catch (Exception ex)
            {
                // hata olunca sistem patlamayacak reacta errordataresult olarak düşecek
                return new ErrorDataResult<IEnumerable<object>>(null, "Poliklinikler getirilirken hata oluştu: " + ex.Message);
            }
            
        }
        public async Task<IResult> AddAsync(Department department)
        {
            

            await _departmentDal.AddAsync(department);
            return new SuccessResult("Poliklinik sisteme başarıyla eklendi.");
        }


    }
}
