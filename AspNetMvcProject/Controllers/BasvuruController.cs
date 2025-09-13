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
                        applicationId = existingApplication.Id,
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

        // GET: Basvuru/Duzenle/5
        public async Task<IActionResult> Duzenle(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var basvuru = await _context.Basvurular.FirstOrDefaultAsync(m => m.Id == id);
            if (basvuru == null)
            {
                return NotFound();
            }

            ViewBag.IsEdit = true;
            return View("Index", basvuru);
        }

        // POST: Basvuru/Duzenle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, Basvurular model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // TC Kimlik kontrol (kendi kaydı hariç)
                    var existingApplication = await _context.Basvurular
                        .FirstOrDefaultAsync(b => b.TCKimlik == model.TCKimlik && b.Id != id);
                    
                    if (existingApplication != null)
                    {
                        ModelState.AddModelError("TCKimlik", "Bu TC Kimlik No ile başka bir başvuru zaten mevcut.");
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
    }
}