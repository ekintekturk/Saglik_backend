using Microsoft.EntityFrameworkCore;
using Tekturk.Infrastructure.Contexts;
using Tekturk.API.Extensions;

// PostgreSQL'in katı DateTime kurallarını esnetip, bizim yerel saatlerimizi kabul etmesini sağlar!
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

// --- 1. ÇEKİRDEK SERVİSLER ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// --- YENİ EKLENEN: CORS POLİTİKASI (VIP LİSTESİ) ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMyFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",         // Senin geliştirme ortamın
                "https://tekturksaglik.com",     // Canlı Frontend siten
                "https://www.tekturksaglik.com"  // Canlı Frontend siten (www)
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// --- 2. BİZİM YAZDIĞIMIZ EXTENSION'LAR (MODÜLLER) ---
builder.Services.AddSwaggerConfig();                 // Swagger ve Kilit simgesi ayarları
builder.Services.AddJwtConfig(builder.Configuration); // JWT ve Kimlik Doğrulama ayarları
builder.Services.AddProjectServices();                 // Bütün Interface - Manager bağımlılıklarımız (DI)

// --- 3. VERİTABANI BAĞLANTISI ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var builderApp = builder.Build();

// Uygulama açılırken bekleyen migration'ları otomatik uygular (canlı sunucuda tabloları kendisi kurar)
using (var scope = builderApp.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

// --- HTTP REQUEST PIPELINE ---
if (builderApp.Environment.IsDevelopment())
{
    builderApp.UseSwagger();
    builderApp.UseSwaggerUI();
}

builderApp.UseHttpsRedirection();

// CORS POLİTİKASINI DEVREYE ALIYORUZ (Mutlaka UseAuthentication'dan önce olmalı)
builderApp.UseCors("AllowMyFrontend");

// Kapıdaki Güvenlik Görevlileri
builderApp.UseAuthentication();
builderApp.UseAuthorization();

builderApp.MapControllers();

builderApp.Run();