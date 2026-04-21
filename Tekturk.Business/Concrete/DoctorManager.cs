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
    public class DoctorManager:IDoctorService
    {
        private readonly IDoctorDal _doctorDal;

        //Veritabanı arayüzünü dalı içeri (Dependency Injection
        public DoctorManager(IDoctorDal doctorDal)
        {
            _doctorDal = doctorDal;
        }
        public async Task<IResult> AddAsync(Doctor doctor)
        {
            await _doctorDal.AddAsync(doctor);
            return new SuccessResult("Doktor sisteme başarıyla eklendi.");
        }
        public async Task<IResult> DeleteAsync (Doctor doctor)
        {
            await _doctorDal.DeleteAsync(doctor);
            return new SuccessResult("Doktor sistemden silindi");
        }
        public async Task<IDataResult<List<Doctor>>> GetAllAsync()
        {
            var data =await _doctorDal.GetAllAsync();
            return new SuccessDataResult<List<Doctor>>(data,"Doktorlar listelendi.");

            // return new SuccessDataResult<List<Doctor>>(await _doctorDal.GetAllAsync()); bu da olurdu ama neden boş yere uzatalım
        }
        public async Task<IDataResult<Doctor>> GetByIdAsync(Guid id)
        {
            var data = await _doctorDal.GetAsync(d=>d.Id == id);
            return new SuccessDataResult<Doctor>(data);
        }

        public async Task<IResult> UpdateAsync (Doctor doctor)
        {
            await _doctorDal.UpdateAsync(doctor);
            return new SuccessResult("Doktor bilgileri güncellendi");
        }

    }
}
