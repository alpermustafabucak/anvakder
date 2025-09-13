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
                catch (Exception ex)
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
    }
}