using Microsoft.EntityFrameworkCore;
using Tekturk.Infrastructure.Contexts;
using Tekturk.API.Extensions;

// PostgreSQL'in katı DateTime kurallarını esnetip, bizim yerel saatlerimizi kabul etmesini sağlar!
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

// --- 1. ÇEKİRDEK SERVİSLER ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// --- 2. BİZİM YAZDIĞIMIZ EXTENSION'LAR (MODÜLLER) ---
builder.Services.AddSwaggerConfig();                 // Swagger ve Kilit simgesi ayarları
builder.Services.AddJwtConfig(builder.Configuration); // JWT ve Kimlik Doğrulama ayarları
builder.Services.AddProjectServices();                 // Bütün Interface - Manager bağımlılıklarımız (DI)

// --- 3. VERİTABANI BAĞLANTISI ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
app.UseCors(opt => opt.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());

// --- HTTP REQUEST PIPELINE ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Kapıdaki Güvenlik Görevlileri
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();