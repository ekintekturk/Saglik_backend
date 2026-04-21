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
    public class AppointmentManager :IAppointmentService
    {
        private readonly IAppointmentDal _appointmentDal;
        public AppointmentManager(IAppointmentDal appointmentDal)
        {
            _appointmentDal = appointmentDal;
        }
        public async Task<IResult> AddAsync(Appointment appointment)
        {
            // Mesai saatleri kontrolü 9-5
            if(appointment.AppointmentDate.Hour<9 || appointment.AppointmentDate.Hour >=17)
            {
                return new ErrorResult("Randevular sadece 09;00 ile 17:00 saatleri arasında alınabilir.");
            }
            //Slot kontrolü
            //Randevular kafasına göre alınamaz. 20 dakikalık periyorlarla alınabilir.
            if(appointment.AppointmentDate.Minute %20 !=0)
            {
                return new ErrorResult("Randevular 20 dakikalık periyotlarla alınmalıdır (Örn: 10:00, 10:20, 10:40).");
            }
            //Çakışma kontrolü
            //Aynı doktora ,aynı tarihte ve saatte iptal edilmemiş(IsActive = true) başka bir randevu var mı
            var existingAppointment = await _appointmentDal.GetAsync(a =>
            a.DoctorId == appointment.DoctorId &&
            a.AppointmentDate == appointment.AppointmentDate &&
            a.IsActive == true);
            if(existingAppointment != null)
            {
                return new ErrorResult("Seçtiğiniz saatte doktorun başka bir randevusu bulunmaktadır. Lütfen farklı bir saat seçiniz.");
            }
            await _appointmentDal.AddAsync(appointment);
            return new SuccessResult("Randevu başarıyla oluşturuldu");
        }


        public async Task<IResult> DeleteAsync(Appointment appointment)
        {
            await _appointmentDal.DeleteAsync(appointment);
            return new SuccessResult("Randevu sistemden silindi.");
        }
        public async Task<IDataResult<List<Appointment>>> GetAllAsync()
        {
            var data = await _appointmentDal.GetAllAsync();
            return new SuccessDataResult<List<Appointment>>(data,"Randevular listelendi.");
        }
        public async Task<IDataResult<Appointment>>GetByIdAsync(Guid id)
        {
            var data = await _appointmentDal.GetAsync(a=>a.Id==id);
            return new SuccessDataResult<Appointment>(data);
        }
        public async Task<IResult>UpdateAsync(Appointment appointment)
        {
            await _appointmentDal.UpdateAsync(appointment);
            return new SuccessResult("Randevu bilgileri güncellendi");
        }
    }
}
