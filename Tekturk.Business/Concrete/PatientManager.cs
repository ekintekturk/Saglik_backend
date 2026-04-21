using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tekturk.Business.Abstract;
using Tekturk.Core.Utilities.Results;
using Tekturk.DataAccess.Abstract;
using Tekturk.Domain.Entities;
using Tekturk.Domain.Dtos;

namespace Tekturk.Business.Concrete
{
    public class PatientManager : IPatientService
    {
        private readonly IPatientDal _patientDal;

        public PatientManager(IPatientDal patientDal)
        {
            _patientDal = patientDal;
        }

        public async Task<IResult> AddAsync(Patient patient)
        {
            await _patientDal.AddAsync(patient);
            return new SuccessResult("Hasta sisteme başarıyla eklendi.");
        }

        public async Task<IResult> DeleteAsync(Patient patient)
        {
            await _patientDal.DeleteAsync(patient);
            return new SuccessResult("Hasta sistemden başarıyla silindi.");
        }

        public async Task<IResult> UpdateAsync(Patient patient)
        {
            await _patientDal.UpdateAsync(patient);
            return new SuccessResult("Hasta bilgileri başarıyla güncellendi.");
        }

        public async Task<IDataResult<List<Patient>>> GetAllAsync()
        {
            var data = await _patientDal.GetAllAsync();
            return new SuccessDataResult<List<Patient>>(data, "Hastalar listelendi.");
        }

        public async Task<IDataResult<Patient>> GetByIdAsync(Guid id)
        {
            var data = await _patientDal.GetAsync(p => p.Id == id);
            return new SuccessDataResult<Patient>(data);
        }

        public async Task<IDataResult<PatientDetailDto>> GetPatientDetailsAsync(Guid id)
        {
            var patient = await _patientDal.GetPatientDetailsAsync(id);

            if (patient == null)
            {
                return new ErrorDataResult<PatientDetailDto>(default, "Sistemde böyle bir hasta bulunamadı.");
            }

            var patientDto = new PatientDetailDto
            {
                Id = patient.Id,
                FullName = patient.FullName,
                IdentityNumber = patient.IdentityNumber,
                DateOfBirth = patient.DateOfBirth,

                Vaccinations = patient.Vaccination?.Select(v => new VaccinationDto
                {
                    Id = v.Id,
                    VaccineName = v.VaccineName,
                    DoseNumber = v.DoseNumber,
                    AdministeredDate = v.AdministeredDate
                }).ToList() ?? new List<VaccinationDto>(),

                Prescriptions = patient.Prescription?.Select(p => new PrescriptionDto
                {
                    Id = p.Id,
                    MedicationName = p.MedicationName,
                    Dosage = p.Dosage,
                    Instructions = p.Instructions
                }).ToList() ?? new List<PrescriptionDto>(),

                Diagnoses = patient.Diagnoses?.Select(d => new DiagnosisDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    CreatedDate = d.CreatedDate
                }).ToList() ?? new List<DiagnosisDto>(),

                // İŞTE TERTEMİZ DÜZELTİLMİŞ RANDEVU KISMI:
                Appointments = patient.Appointments?.Select(a => new AppointmentDto
                {
                    Id = a.Id,
                    DepartmentName = a.Doctor != null ? a.Doctor.Title : "Poliklinik Belirtilmemiş",
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status
                }).ToList() ?? new List<AppointmentDto>()
            };

            return new SuccessDataResult<PatientDetailDto>(patientDto, "Hasta detayları başarıyla getirildi.");
        }
    }
}