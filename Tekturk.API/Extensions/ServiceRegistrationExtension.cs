using Microsoft.Extensions.DependencyInjection;
using Tekturk.Business.Abstract;
using Tekturk.Business.Concrete;
using Tekturk.Business.Utilities;
using Tekturk.DataAccess.Abstract;
using Tekturk.DataAccess.Concrete.EntityFramework;

namespace Tekturk.API.Extensions;

public static class ServiceRegistrationExtension
{
    public static IServiceCollection AddProjectServices(this IServiceCollection services)
    {
        // 1. DataAccess (Veritabanı işlemleri)
        services.AddScoped<IDepartmentDal, EfDepartmentDal>();
        services.AddScoped<IUserDal, EfUserDal>();
        services.AddScoped<IDoctorDal, EfDoctorDal>();   
        services.AddScoped<IPatientDal, EfPatientDal>();
        services.AddScoped<IAppointmentDal, EfAppointmentDal>();
        
        services.AddScoped<IDiagnosisDal, EfDiagnosisDal>();
       
        services.AddScoped<IVaccinationDal, EfVaccinationDal>();

        services.AddScoped<IPrescriptionDal, EfPrescriptionDal>();
        services.AddScoped<IPrescriptionService, PrescriptionManager>();

        // 2. Business (İş Kuralları)
        services.AddScoped<IDepartmentService, DepartmentManager>();
        services.AddScoped<IAuthService, AuthManager>();
        services.AddScoped<IDoctorService, DoctorManager>();   
        services.AddScoped<IPatientService, PatientManager>();
        services.AddScoped<IUserService, UserManager>();
        services.AddScoped<IDiagnosisService, DiagnosisManager>();
        services.AddScoped<IAppointmentService, AppointmentManager>();
        services.AddScoped<IVaccinationService, VaccinationManager>();

        // 3. Utilities (Araçlar / Bilet Makinesi vb.)
        services.AddScoped<ITokenHelper, JwtHelper>();

        // İleride Doktor eklendiğinde gelip buraya: 
        // services.AddScoped<IDoctorDal, EfDoctorDal>(); gelicek.

        return services;
    }
}