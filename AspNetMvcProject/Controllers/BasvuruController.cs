using Microsoft.AspNetCore.Mvc;
using AspNetMvcProject.Data;
using AspNetMvcProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcProject.Controllers
{
    public class BasvuruController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BasvuruController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Basvuru
        public IActionResult Index()
        {
            return View();
        }

        // POST: Basvuru
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Basvurular model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // TC Kimlik kontrol
                    var existingApplication = await _context.Basvurular
                        .FirstOrDefaultAsync(b => b.TCKimlik == model.TCKimlik);
                    
                    if (existingApplication != null)
                    {
                        ModelState.AddModelError("TCKimlik", "Bu TC Kimlik No ile daha önce başvuru yapılmış.");
                        return View(model);
                    }

                    // Dosyaları işle
                    await ProcessFileUploadsAsync(model);
                    
                    // Eğer dosya yükleme hatası varsa
                    if (!ModelState.IsValid)
                    {
                        return View(model);
                    }

                    model.BasvuruTarihi = DateTime.Now;
                    model.BasvuruDurumu = "Beklemede";

                    _context.Basvurular.Add(model);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Başvurunuz başarıyla alınmıştır. Değerlendirme süreci hakkında bilgilendirileceksiniz.";
                    return RedirectToAction("Basarili");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Başvuru kaydedilirken bir hata oluştu. Lütfen tekrar deneyiniz.");
                }
            }

            return View(model);
        }

        // GET: Basvuru/Basarili
        public IActionResult Basarili()
        {
            return View();
        }

        // POST: Basvuru/CheckTCKimlik
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CheckTCKimlik([FromBody] string tcKimlik)
        {
            try
            {
                if (string.IsNullOrEmpty(tcKimlik) || tcKimlik.Length != 11)
                {
                    return Json(new { exists = false, error = "Geçerli bir TC Kimlik No giriniz." });
                }

                var existingApplication = await _context.Basvurular
                    .FirstOrDefaultAsync(b => b.TCKimlik == tcKimlik);

                if (existingApplication != null)
                {
                    return Json(new { 
                        exists = true, 
                        publicId = existingApplication.PublicId,
                        message = "Bu TC Kimlik No ile daha önce başvuru yapılmış. Mevcut başvurunuzu düzenlemek ister misiniz?"
                    });
                }

                return Json(new { exists = false });
            }
            catch (Exception)
            {
                return Json(new { exists = false, error = "Kontrol sırasında bir hata oluştu." });
            }
        }

        // GET: Basvuru/Duzenle/{guid}
        public async Task<IActionResult> Duzenle(Guid? publicId)
        {
            if (publicId == null)
            {
                return NotFound();
            }

            var basvuru = await _context.Basvurular.FirstOrDefaultAsync(m => m.PublicId == publicId);
            if (basvuru == null)
            {
                return NotFound();
            }

            ViewBag.IsEdit = true;
            return View("Index", basvuru);
        }

        // POST: Basvuru/Duzenle/{guid}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(Guid publicId, Basvurular model)
        {
            if (publicId != model.PublicId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // TC Kimlik kontrol (kendi kaydı hariç)
                    var existingApplication = await _context.Basvurular
                        .FirstOrDefaultAsync(b => b.TCKimlik == model.TCKimlik && b.Id != model.Id);
                    
                    if (existingApplication != null)
                    {
                        ModelState.AddModelError("TCKimlik", "Bu TC Kimlik No ile başka bir başvuru zaten mevcut.");
                        ViewBag.IsEdit = true;
                        return View("Index", model);
                    }

                    // Dosyaları işle
                    await ProcessFileUploadsAsync(model);
                    
                    // Eğer dosya yükleme hatası varsa
                    if (!ModelState.IsValid)
                    {
                        ViewBag.IsEdit = true;
                        return View("Index", model);
                    }

                    _context.Update(model);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Başvurunuz başarıyla güncellendi.";
                    return RedirectToAction("Basarili");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BasvuruExists(model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Başvuru güncellenirken bir hata oluştu. Lütfen tekrar deneyiniz.");
                }
            }

            ViewBag.IsEdit = true;
            return View("Index", model);
        }

        private bool BasvuruExists(int id)
        {
            return _context.Basvurular.Any(e => e.Id == id);
        }

        // GET: Basvuru/ViewFile/{publicId}/{fileName}
        public async Task<IActionResult> ViewFile(Guid publicId, string fileName)
        {
            // Güvenlik kontrolü - başvuru sahibi kontrolü
            var basvuru = await _context.Basvurular.FirstOrDefaultAsync(b => b.PublicId == publicId);
            if (basvuru == null)
            {
                return NotFound();
            }

            // Dosya yolu oluştur
            var tcKimlik = basvuru.TCKimlik;
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ogrencibelgeler", tcKimlik, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Dosya bulunamadı.");
            }

            // Dosya türünü belirle
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            // Dosyayı döndür
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, contentType, fileName);
        }

        private async Task<string?> SaveFileAsync(IFormFile file, string tcKimlik, string fileType, Guid publicId)
        {
            if (file == null || file.Length == 0)
                return null;

            // Dosya boyutu kontrolü (5MB)
            if (file.Length > 5 * 1024 * 1024)
                throw new InvalidOperationException($"{fileType} dosyası 5MB'dan büyük olamaz.");

            // Dosya türü kontrolü
            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(fileExtension))
                throw new InvalidOperationException($"{fileType} için sadece PDF, JPG, JPEG ve PNG dosyaları kabul edilir.");

            // TC klasörü oluştur
            var tcFolder = Path.Combine("wwwroot", "ogrencibelgeler", tcKimlik);
            var fullTcPath = Path.Combine(Directory.GetCurrentDirectory(), tcFolder);
            
            if (!Directory.Exists(fullTcPath))
                Directory.CreateDirectory(fullTcPath);

            // Dosya adını oluştur
            var fileName = $"{fileType}_{DateTime.Now:yyyyMMdd_HHmmss}{fileExtension}";
            var filePath = Path.Combine(tcFolder, fileName);
            var fullFilePath = Path.Combine(Directory.GetCurrentDirectory(), filePath);

            // Dosyayı kaydet
            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Web path döndür - controller action URL'i
            return $"/Basvuru/ViewFile/{publicId}/{fileName}";
        }

        private async Task ProcessFileUploadsAsync(Basvurular model)
        {
            var files = Request.Form.Files;

            // Her dosya türü için kontrol et ve kaydet
            foreach (var file in files)
            {
                try
                {
                    switch (file.Name)
                    {
                        case "OgrenciBelgesiFile":
                            if (file.Length > 0)
                                model.OgrenciBelgesiPath = await SaveFileAsync(file, model.TCKimlik, "OgrenciBelgesi", model.PublicId);
                            break;
                        case "NufusKayitOrnegiFile":
                            if (file.Length > 0)
                                model.NufusKayitOrnegiPath = await SaveFileAsync(file, model.TCKimlik, "NufusKayitOrnegi", model.PublicId);
                            break;
                        case "TranskriptFile":
                            if (file.Length > 0)
                                model.TranskriptPath = await SaveFileAsync(file, model.TCKimlik, "Transkript", model.PublicId);
                            break;
                        case "GelirBelgesiFile":
                            if (file.Length > 0)
                                model.GelirBelgesiPath = await SaveFileAsync(file, model.TCKimlik, "GelirBelgesi", model.PublicId);
                            break;
                        case "IkametgahBelgesiFile":
                            if (file.Length > 0)
                                model.IkametgahBelgesiPath = await SaveFileAsync(file, model.TCKimlik, "IkametgahBelgesi", model.PublicId);
                            break;
                        case "OzelDurumBelgesiFile":
                            if (file.Length > 0)
                                model.OzelDurumBelgesiPath = await SaveFileAsync(file, model.TCKimlik, "OzelDurumBelgesi", model.PublicId);
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
        }
    }
}