using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoklamaTakipSistemi.Core.Entities;
using YoklamaTakipSistemi.Core.Enums;
using YoklamaTakipSistemi.Infrastructure.Data;
using YoklamaTakipSistemi.Web.ViewModels;

namespace YoklamaTakipSistemi.Web.Controllers
{
    [Authorize(Roles = "BolumBaskani")]
    public class BolumBaskaniController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<BolumBaskaniController> _logger;

        public BolumBaskaniController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<BolumBaskaniController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Bölüm başkanının bölümünü getir
        private async Task<Bolum?> GetBolumBaskaniBolumuAsync(int baskanId)
        {
            return await _context.Bolumler
                .FirstOrDefaultAsync(b => b.BolumBaskaniId == baskanId);
        }

        // GET: BolumBaskani/Index
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var bolum = await GetBolumBaskaniBolumuAsync(currentUser.Id);
            if (bolum == null)
            {
                TempData["ErrorMessage"] = "Size atanmış bir bölüm bulunamadı.";
                return View();
            }

            // Bölüm istatistikleri
            var ogrenciSayisi = await _context.Users
                .Where(u => u.UserType == UserType.Ogrenci && u.IsActive)
                .Join(_context.DersKayitlari,
                    ogrenci => ogrenci.Id,
                    dersKayit => dersKayit.OgrenciId,
                    (ogrenci, dersKayit) => new { ogrenci, dersKayit })
                .Join(_context.Dersler,
                    x => x.dersKayit.DersId,
                    ders => ders.Id,
                    (x, ders) => new { x.ogrenci, ders })
                .Where(x => x.ders.BolumId == bolum.Id)
                .Select(x => x.ogrenci.Id)
                .Distinct()
                .CountAsync();

            var ogretmenSayisi = await _context.Dersler
                .Where(d => d.BolumId == bolum.Id)
                .Select(d => d.OgretmenId)
                .Distinct()
                .CountAsync();

            var dersSayisi = await _context.Dersler
                .Where(d => d.BolumId == bolum.Id)
                .CountAsync();

            var yoklamaSayisi = await _context.Yoklamalar
                .Where(y => y.Ders.BolumId == bolum.Id)
                .CountAsync();

            // Toplam yoklama detayları
            var toplamYoklamaDetay = await _context.YoklamaDetaylari
                .Where(yd => yd.Yoklama.Ders.BolumId == bolum.Id)
                .CountAsync();

            var varSayisi = await _context.YoklamaDetaylari
                .Where(yd => yd.Yoklama.Ders.BolumId == bolum.Id && yd.Durum == YoklamaDurum.Var)
                .CountAsync();

            var yokSayisi = await _context.YoklamaDetaylari
                .Where(yd => yd.Yoklama.Ders.BolumId == bolum.Id && yd.Durum == YoklamaDurum.Yok)
                .CountAsync();

            var devamOrani = toplamYoklamaDetay > 0
                ? Math.Round((double)varSayisi / toplamYoklamaDetay * 100, 2)
                : 0;

            ViewBag.Bolum = bolum;
            ViewBag.OgrenciSayisi = ogrenciSayisi;
            ViewBag.OgretmenSayisi = ogretmenSayisi;
            ViewBag.DersSayisi = dersSayisi;
            ViewBag.YoklamaSayisi = yoklamaSayisi;
            ViewBag.ToplamYoklamaDetay = toplamYoklamaDetay;
            ViewBag.VarSayisi = varSayisi;
            ViewBag.YokSayisi = yokSayisi;
            ViewBag.DevamOrani = devamOrani;
            ViewBag.Baskan = currentUser;

            return View();
        }

        // GET: BolumBaskani/Ogrenciler
        public async Task<IActionResult> Ogrenciler()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var bolum = await GetBolumBaskaniBolumuAsync(currentUser.Id);
            if (bolum == null)
            {
                return NotFound();
            }

            // Bölümün derslerine kayıtlı öğrenciler
            var ogrenciler = await _context.Users
                .Where(u => u.UserType == UserType.Ogrenci && u.IsActive)
                .Join(_context.DersKayitlari,
                    ogrenci => ogrenci.Id,
                    dersKayit => dersKayit.OgrenciId,
                    (ogrenci, dersKayit) => new { ogrenci, dersKayit })
                .Join(_context.Dersler,
                    x => x.dersKayit.DersId,
                    ders => ders.Id,
                    (x, ders) => new { x.ogrenci, ders })
                .Where(x => x.ders.BolumId == bolum.Id)
                .Select(x => x.ogrenci)
                .Distinct()
                .OrderBy(o => o.OgrenciNo)
                .ToListAsync();

            ViewBag.Bolum = bolum;
            ViewBag.Baskan = currentUser;
            return View(ogrenciler);
        }

        // GET: BolumBaskani/OgrenciDetay/{id}
        public async Task<IActionResult> OgrenciDetay(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var bolum = await GetBolumBaskaniBolumuAsync(currentUser.Id);
            if (bolum == null)
            {
                return NotFound();
            }

            // Öğrenciyi getir
            var ogrenci = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.UserType == UserType.Ogrenci && u.IsActive);

            if (ogrenci == null)
            {
                return NotFound();
            }

            // Öğrencinin bu bölüme kayıtlı olup olmadığını kontrol et
            var ogrencininBolumu = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == ogrenci.Id)
                .Join(_context.Dersler,
                    dk => dk.DersId,
                    d => d.Id,
                    (dk, d) => d.BolumId)
                .FirstOrDefaultAsync();

            if (ogrencininBolumu != bolum.Id)
            {
                return Forbid();
            }

            // Öğrencinin bölümündeki dersleri getir
            var dersler = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == ogrenci.Id)
                .Join(_context.Dersler,
                    dk => dk.DersId,
                    d => d.Id,
                    (dk, d) => d)
                .Where(d => d.BolumId == bolum.Id)
                .Include(d => d.Ogretmen)
                .OrderBy(d => d.DersKodu)
                .ToListAsync();

            // Her ders için devam durumu hesapla
            var dersDevamDurumlari = new List<DersIstatistikViewModel>();

            foreach (var ders in dersler)
            {
                var yoklamaDetaylari = await _context.YoklamaDetaylari
                    .Where(yd => yd.OgrenciId == ogrenci.Id && yd.Yoklama.DersId == ders.Id)
                    .ToListAsync();

                var toplam = yoklamaDetaylari.Count;
                var varSayisi = yoklamaDetaylari.Count(yd => yd.Durum == YoklamaDurum.Var);
                var yokSayisi = yoklamaDetaylari.Count(yd => yd.Durum == YoklamaDurum.Yok);
                var devamOrani = toplam > 0
                    ? Math.Round((double)varSayisi / toplam * 100, 2)
                    : 0;

                dersDevamDurumlari.Add(new DersIstatistikViewModel
                {
                    Ders = ders,
                    Toplam = toplam,
                    Var = varSayisi,
                    Yok = yokSayisi,
                    DevamOrani = devamOrani
                });
            }

            // Genel istatistikler
            var genelToplam = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == ogrenci.Id && yd.Yoklama.Ders.BolumId == bolum.Id)
                .CountAsync();

            var genelVar = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == ogrenci.Id && yd.Yoklama.Ders.BolumId == bolum.Id && yd.Durum == YoklamaDurum.Var)
                .CountAsync();

            var genelYok = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == ogrenci.Id && yd.Yoklama.Ders.BolumId == bolum.Id && yd.Durum == YoklamaDurum.Yok)
                .CountAsync();

            var genelDevamOrani = genelToplam > 0
                ? Math.Round((double)genelVar / genelToplam * 100, 2)
                : 0;

            ViewBag.Bolum = bolum;
            ViewBag.Baskan = currentUser;
            ViewBag.Ogrenci = ogrenci;
            ViewBag.DersDevamDurumlari = dersDevamDurumlari;
            ViewBag.GenelToplam = genelToplam;
            ViewBag.GenelVar = genelVar;
            ViewBag.GenelYok = genelYok;
            ViewBag.GenelDevamOrani = genelDevamOrani;

            return View();
        }

        // GET: BolumBaskani/Ogretmenler
        public async Task<IActionResult> Ogretmenler()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var bolum = await GetBolumBaskaniBolumuAsync(currentUser.Id);
            if (bolum == null)
            {
                return NotFound();
            }

            // Bölümün derslerini veren öğretmenler
            var ogretmenler = await _context.Dersler
                .Where(d => d.BolumId == bolum.Id && d.OgretmenId != null)
                .Include(d => d.Ogretmen)
                .Select(d => d.Ogretmen!)
                .Distinct()
                .OrderBy(o => o.FullName)
                .ToListAsync();

            // Her öğretmen için ders sayısı
            foreach (var ogretmen in ogretmenler)
            {
                ogretmen.VerdikleriDersler = await _context.Dersler
                    .Where(d => d.OgretmenId == ogretmen.Id && d.BolumId == bolum.Id)
                    .ToListAsync();
            }

            ViewBag.Bolum = bolum;
            ViewBag.Baskan = currentUser;
            return View(ogretmenler);
        }

        // GET: BolumBaskani/Dersler
        public async Task<IActionResult> Dersler()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var bolum = await GetBolumBaskaniBolumuAsync(currentUser.Id);
            if (bolum == null)
            {
                return NotFound();
            }

            var dersler = await _context.Dersler
                .Where(d => d.BolumId == bolum.Id)
                .Include(d => d.Ogretmen)
                .Include(d => d.Bolum)
                .OrderBy(d => d.DersKodu)
                .ToListAsync();

            // Her ders için öğrenci sayısı
            foreach (var ders in dersler)
            {
                ders.DersKayitlari = await _context.DersKayitlari
                    .Where(dk => dk.DersId == ders.Id)
                    .ToListAsync();
            }

            ViewBag.Bolum = bolum;
            ViewBag.Baskan = currentUser;
            return View(dersler);
        }

        // GET: BolumBaskani/Istatistikler
        public async Task<IActionResult> Istatistikler()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var bolum = await GetBolumBaskaniBolumuAsync(currentUser.Id);
            if (bolum == null)
            {
                return NotFound();
            }

            // Genel istatistikler
            var toplamYoklamaDetay = await _context.YoklamaDetaylari
                .Where(yd => yd.Yoklama.Ders.BolumId == bolum.Id)
                .CountAsync();

            var varSayisi = await _context.YoklamaDetaylari
                .Where(yd => yd.Yoklama.Ders.BolumId == bolum.Id && yd.Durum == YoklamaDurum.Var)
                .CountAsync();

            var yokSayisi = await _context.YoklamaDetaylari
                .Where(yd => yd.Yoklama.Ders.BolumId == bolum.Id && yd.Durum == YoklamaDurum.Yok)
                .CountAsync();

            var devamOrani = toplamYoklamaDetay > 0
                ? Math.Round((double)varSayisi / toplamYoklamaDetay * 100, 2)
                : 0;

            // Ders bazında istatistikler
            var dersler = await _context.Dersler
                .Where(d => d.BolumId == bolum.Id)
                .OrderBy(d => d.DersAdi)
                .ToListAsync();

            var dersIstatistikleri = new List<DersIstatistikViewModel>();

            foreach (var ders in dersler)
            {
                var dersYoklamaDetay = await _context.YoklamaDetaylari
                    .Where(yd => yd.Yoklama.DersId == ders.Id)
                    .ToListAsync();

                var dersVarSayisi = dersYoklamaDetay.Count(yd => yd.Durum == YoklamaDurum.Var);
                var dersYokSayisi = dersYoklamaDetay.Count(yd => yd.Durum == YoklamaDurum.Yok);
                var dersToplam = dersYoklamaDetay.Count;
                var dersDevamOrani = dersToplam > 0
                    ? Math.Round((double)dersVarSayisi / dersToplam * 100, 2)
                    : 0;

                dersIstatistikleri.Add(new DersIstatistikViewModel
                {
                    Ders = ders,
                    Toplam = dersToplam,
                    Var = dersVarSayisi,
                    Yok = dersYokSayisi,
                    DevamOrani = dersDevamOrani
                });
            }

            ViewBag.Bolum = bolum;
            ViewBag.Baskan = currentUser;
            ViewBag.ToplamYoklamaDetay = toplamYoklamaDetay;
            ViewBag.VarSayisi = varSayisi;
            ViewBag.YokSayisi = yokSayisi;
            ViewBag.DevamOrani = devamOrani;
            ViewBag.DersIstatistikleri = dersIstatistikleri;

            return View();
        }
    }
}

