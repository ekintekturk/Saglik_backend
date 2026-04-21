using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tekturk.Business.Abstract;
using Tekturk.Domain.Dtos;
using Tekturk.Domain.Entities;

namespace Tekturk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExaminationsController : ControllerBase
    {
        private readonly IDiagnosisService _diagnosisService;
        private readonly IPrescriptionService _prescriptionService;
        public ExaminationsController(IDiagnosisService diagnosisService, IPrescriptionService prescriptionService)
        {
            _diagnosisService = diagnosisService;
            _prescriptionService = prescriptionService;
        }
        [HttpPost("complete")]
        public async Task<IActionResult> CompleteExamination([FromBody] ExaminationDto dto)
        {
            try
            {
                // 1. GÜVENLİK DEDEKTÖRÜ
                if (dto.DoctorId == Guid.Empty)
                {
                    return BadRequest(new { success = false, message = "C# Diyor ki: React'ten bana DoctorId boş geldi!" });
                }

                // 2. AKILLI KOD AYIRICI (10 Karakter Sınırını Korumak İçin)
                string safeCode = "N/A";
                if (!string.IsNullOrEmpty(dto.DiagnosisCode))
                {
                    safeCode = dto.DiagnosisCode.Split('-')[0].Trim();
                    if (safeCode.Length > 10) safeCode = safeCode.Substring(0, 10);
                }

                // 3. TANIYI KAYDET 
                var diagnosis = new Diagnosis
                {
                    PatientId = dto.PatientId,
                    DoctorId = dto.DoctorId,
                    Code = safeCode,
                    Name = $"{dto.DiagnosisCode} - {dto.DiagnosisDetails}",
                    Details = dto.DiagnosisDetails ?? "Detay belirtilmedi.",
                    CreatedDate = DateTime.UtcNow
                };

                var diagResult = await _diagnosisService.AddAsync(diagnosis);
                if (!diagResult.Success) return BadRequest(diagResult);

                // 4. EĞER REÇETE YAZILMIŞSA ONU DA KAYDET
                if (!string.IsNullOrEmpty(dto.Medication))
                {
                    var prescription = new Prescription
                    {
                        PatientId = dto.PatientId,
                        DoctorId = dto.DoctorId,
                        MedicationName = dto.Medication,
                        Dosage = dto.Dosage,
                        Instructions = dto.Instructions,
                        CreatedDate = DateTime.UtcNow
                    };
                    await _prescriptionService.AddAsync(prescription);
                }

                return Ok(new { success = true, message = "Muayene, tanı ve reçete başarıyla kaydedildi!" });
            }
            catch (Exception ex)
            {
                // İŞTE CANLI ORTAM (PRODUCTION) HATA YAKALAYICISI!
                // Eğer SQL patlarsa, hatanın asıl nedenini bulup React'e fırlatıyoruz:
                string gercekHata = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return StatusCode(500, new { success = false, message = $"SQL PATLADI: {gercekHata}" });
            }
        }
    }
    }
