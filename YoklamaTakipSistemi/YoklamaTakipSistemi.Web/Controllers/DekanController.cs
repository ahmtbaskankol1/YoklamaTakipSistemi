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
    [Authorize(Roles = "Dekan")]
    public class DekanController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DekanController> _logger;

        public DekanController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<DekanController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Dekanın fakültesini getir
        private async Task<Fakulte?> GetDekanFakultesiAsync(int dekanId)
        {
            return await _context.Fakulteler
                .FirstOrDefaultAsync(f => f.DekanId == dekanId);
        }

        // GET: Dekan/Index
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var fakulte = await GetDekanFakultesiAsync(currentUser.Id);
            if (fakulte == null)
            {
                TempData["ErrorMessage"] = "Size atanmış bir fakülte bulunamadı.";
                return View();
            }

            // Fakülte istatistikleri
            var bolumSayisi = await _context.Bolumler
                .Where(b => b.FakulteId == fakulte.Id)
                .CountAsync();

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
                .Join(_context.Bolumler,
                    x => x.ders.BolumId,
                    bolum => bolum.Id,
                    (x, bolum) => new { x.ogrenci, bolum })
                .Where(x => x.bolum.FakulteId == fakulte.Id)
                .Select(x => x.ogrenci.Id)
                .Distinct()
                .CountAsync();

            var ogretmenSayisi = await _context.Dersler
                .Join(_context.Bolumler,
                    ders => ders.BolumId,
                    bolum => bolum.Id,
                    (ders, bolum) => new { ders, bolum })
                .Where(x => x.bolum.FakulteId == fakulte.Id && x.ders.OgretmenId != null)
                .Select(x => x.ders.OgretmenId)
                .Distinct()
                .CountAsync();

            var dersSayisi = await _context.Dersler
                .Join(_context.Bolumler,
                    ders => ders.BolumId,
                    bolum => bolum.Id,
                    (ders, bolum) => new { ders, bolum })
                .Where(x => x.bolum.FakulteId == fakulte.Id)
                .CountAsync();

            var yoklamaSayisi = await _context.Yoklamalar
                .Join(_context.Dersler,
                    yoklama => yoklama.DersId,
                    ders => ders.Id,
                    (yoklama, ders) => new { yoklama, ders })
                .Join(_context.Bolumler,
                    x => x.ders.BolumId,
                    bolum => bolum.Id,
                    (x, bolum) => new { x.yoklama, bolum })
                .Where(x => x.bolum.FakulteId == fakulte.Id)
                .CountAsync();

            // Toplam yoklama detayları
            var toplamYoklamaDetay = await _context.YoklamaDetaylari
                .Join(_context.Yoklamalar,
                    yd => yd.YoklamaId,
                    y => y.Id,
                    (yd, y) => new { yd, y })
                .Join(_context.Dersler,
                    x => x.y.DersId,
                    d => d.Id,
                    (x, d) => new { x.yd, d })
                .Join(_context.Bolumler,
                    x => x.d.BolumId,
                    b => b.Id,
                    (x, b) => new { x.yd, b })
                .Where(x => x.b.FakulteId == fakulte.Id)
                .CountAsync();

            var varSayisi = await _context.YoklamaDetaylari
                .Join(_context.Yoklamalar,
                    yd => yd.YoklamaId,
                    y => y.Id,
                    (yd, y) => new { yd, y })
                .Join(_context.Dersler,
                    x => x.y.DersId,
                    d => d.Id,
                    (x, d) => new { x.yd, d })
                .Join(_context.Bolumler,
                    x => x.d.BolumId,
                    b => b.Id,
                    (x, b) => new { x.yd, b })
                .Where(x => x.b.FakulteId == fakulte.Id && x.yd.Durum == YoklamaDurum.Var)
                .CountAsync();

            var yokSayisi = await _context.YoklamaDetaylari
                .Join(_context.Yoklamalar,
                    yd => yd.YoklamaId,
                    y => y.Id,
                    (yd, y) => new { yd, y })
                .Join(_context.Dersler,
                    x => x.y.DersId,
                    d => d.Id,
                    (x, d) => new { x.yd, d })
                .Join(_context.Bolumler,
                    x => x.d.BolumId,
                    b => b.Id,
                    (x, b) => new { x.yd, b })
                .Where(x => x.b.FakulteId == fakulte.Id && x.yd.Durum == YoklamaDurum.Yok)
                .CountAsync();

            var devamOrani = toplamYoklamaDetay > 0
                ? Math.Round((double)varSayisi / toplamYoklamaDetay * 100, 2)
                : 0;

            ViewBag.Fakulte = fakulte;
            ViewBag.BolumSayisi = bolumSayisi;
            ViewBag.OgrenciSayisi = ogrenciSayisi;
            ViewBag.OgretmenSayisi = ogretmenSayisi;
            ViewBag.DersSayisi = dersSayisi;
            ViewBag.YoklamaSayisi = yoklamaSayisi;
            ViewBag.ToplamYoklamaDetay = toplamYoklamaDetay;
            ViewBag.VarSayisi = varSayisi;
            ViewBag.YokSayisi = yokSayisi;
            ViewBag.DevamOrani = devamOrani;
            ViewBag.Dekan = currentUser;

            return View();
        }

        // GET: Dekan/Bolumler
        public async Task<IActionResult> Bolumler()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var fakulte = await GetDekanFakultesiAsync(currentUser.Id);
            if (fakulte == null)
            {
                return NotFound();
            }

            var bolumler = await _context.Bolumler
                .Where(b => b.FakulteId == fakulte.Id)
                .Include(b => b.BolumBaskani)
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();

            // Her bölüm için öğrenci sayısı
            foreach (var bolum in bolumler)
            {
                bolum.Dersler = await _context.Dersler
                    .Where(d => d.BolumId == bolum.Id)
                    .ToListAsync();
            }

            ViewBag.Fakulte = fakulte;
            ViewBag.Dekan = currentUser;
            return View(bolumler);
        }

        // GET: Dekan/Ogrenciler
        public async Task<IActionResult> Ogrenciler(int? bolumId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var fakulte = await GetDekanFakultesiAsync(currentUser.Id);
            if (fakulte == null)
            {
                return NotFound();
            }

            // Bölümler listesi (filtre için)
            var bolumler = await _context.Bolumler
                .Where(b => b.FakulteId == fakulte.Id)
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();

            ViewBag.Bolumler = bolumler;
            ViewBag.SecilenBolumId = bolumId;

            // Fakülteye bağlı öğrenciler
            var ogrencilerQuery = _context.Users
                .Where(u => u.UserType == UserType.Ogrenci && u.IsActive)
                .Join(_context.DersKayitlari,
                    ogrenci => ogrenci.Id,
                    dersKayit => dersKayit.OgrenciId,
                    (ogrenci, dersKayit) => new { ogrenci, dersKayit })
                .Join(_context.Dersler,
                    x => x.dersKayit.DersId,
                    ders => ders.Id,
                    (x, ders) => new { x.ogrenci, ders })
                .Join(_context.Bolumler,
                    x => x.ders.BolumId,
                    bolum => bolum.Id,
                    (x, bolum) => new { x.ogrenci, bolum })
                .Where(x => x.bolum.FakulteId == fakulte.Id)
                .Select(x => x.ogrenci)
                .Distinct()
                .AsQueryable();

            // Bölüm filtresi
            if (bolumId.HasValue && bolumId.Value > 0)
            {
                ogrencilerQuery = _context.Users
                    .Where(u => u.UserType == UserType.Ogrenci && u.IsActive)
                    .Join(_context.DersKayitlari,
                        ogrenci => ogrenci.Id,
                        dersKayit => dersKayit.OgrenciId,
                        (ogrenci, dersKayit) => new { ogrenci, dersKayit })
                    .Join(_context.Dersler,
                        x => x.dersKayit.DersId,
                        ders => ders.Id,
                        (x, ders) => new { x.ogrenci, ders })
                    .Where(x => x.ders.BolumId == bolumId.Value)
                    .Select(x => x.ogrenci)
                    .Distinct()
                    .AsQueryable();
            }

            var ogrenciler = await ogrencilerQuery
                .OrderBy(o => o.OgrenciNo)
                .ToListAsync();

            ViewBag.Fakulte = fakulte;
            ViewBag.Dekan = currentUser;
            return View(ogrenciler);
        }

        // GET: Dekan/Ogretmenler
        public async Task<IActionResult> Ogretmenler(int? bolumId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var fakulte = await GetDekanFakultesiAsync(currentUser.Id);
            if (fakulte == null)
            {
                return NotFound();
            }

            // Bölümler listesi (filtre için)
            var bolumler = await _context.Bolumler
                .Where(b => b.FakulteId == fakulte.Id)
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();

            ViewBag.Bolumler = bolumler;
            ViewBag.SecilenBolumId = bolumId;

            // Fakülteye bağlı öğretmenler
            var ogretmenlerQuery = _context.Dersler
                .Join(_context.Bolumler,
                    ders => ders.BolumId,
                    bolum => bolum.Id,
                    (ders, bolum) => new { ders, bolum })
                .Where(x => x.bolum.FakulteId == fakulte.Id && x.ders.OgretmenId != null)
                .Select(x => x.ders.Ogretmen!)
                .Distinct()
                .AsQueryable();

            // Bölüm filtresi
            if (bolumId.HasValue && bolumId.Value > 0)
            {
                ogretmenlerQuery = _context.Dersler
                    .Where(d => d.BolumId == bolumId.Value && d.OgretmenId != null)
                    .Select(d => d.Ogretmen!)
                    .Distinct()
                    .AsQueryable();
            }

            var ogretmenler = await ogretmenlerQuery
                .OrderBy(o => o.FullName)
                .ToListAsync();

            // Her öğretmen için ders sayısı
            foreach (var ogretmen in ogretmenler)
            {
                var dersQuery = _context.Dersler
                    .Where(d => d.OgretmenId == ogretmen.Id)
                    .Join(_context.Bolumler,
                        d => d.BolumId,
                        b => b.Id,
                        (d, b) => new { d, b })
                    .Where(x => x.b.FakulteId == fakulte.Id);

                if (bolumId.HasValue && bolumId.Value > 0)
                {
                    dersQuery = dersQuery.Where(x => x.d.BolumId == bolumId.Value);
                }

                ogretmen.VerdikleriDersler = await dersQuery
                    .Select(x => x.d)
                    .ToListAsync();
            }

            ViewBag.Fakulte = fakulte;
            ViewBag.Dekan = currentUser;
            return View(ogretmenler);
        }

        // GET: Dekan/Dersler
        public async Task<IActionResult> Dersler(int? bolumId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var fakulte = await GetDekanFakultesiAsync(currentUser.Id);
            if (fakulte == null)
            {
                return NotFound();
            }

            // Bölümler listesi (filtre için)
            var bolumler = await _context.Bolumler
                .Where(b => b.FakulteId == fakulte.Id)
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();

            ViewBag.Bolumler = bolumler;
            ViewBag.SecilenBolumId = bolumId;

            // Fakülteye bağlı dersler
            var derslerQuery = _context.Dersler
                .Join(_context.Bolumler,
                    ders => ders.BolumId,
                    bolum => bolum.Id,
                    (ders, bolum) => new { ders, bolum })
                .Where(x => x.bolum.FakulteId == fakulte.Id)
                .Select(x => x.ders)
                .Include(d => d.Ogretmen)
                .Include(d => d.Bolum)
                .AsQueryable();

            // Bölüm filtresi
            if (bolumId.HasValue && bolumId.Value > 0)
            {
                derslerQuery = derslerQuery.Where(d => d.BolumId == bolumId.Value);
            }

            var dersler = await derslerQuery
                .OrderBy(d => d.DersKodu)
                .ToListAsync();

            // Her ders için öğrenci sayısı
            foreach (var ders in dersler)
            {
                ders.DersKayitlari = await _context.DersKayitlari
                    .Where(dk => dk.DersId == ders.Id)
                    .ToListAsync();
            }

            ViewBag.Fakulte = fakulte;
            ViewBag.Dekan = currentUser;
            return View(dersler);
        }

        // GET: Dekan/Istatistikler
        public async Task<IActionResult> Istatistikler(int? bolumId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var fakulte = await GetDekanFakultesiAsync(currentUser.Id);
            if (fakulte == null)
            {
                return NotFound();
            }

            // Bölümler listesi (filtre için)
            var bolumler = await _context.Bolumler
                .Where(b => b.FakulteId == fakulte.Id)
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();

            ViewBag.Bolumler = bolumler;
            ViewBag.SecilenBolumId = bolumId;

            // Genel istatistikler (fakülte veya bölüm bazında)
            var toplamYoklamaDetayQuery = _context.YoklamaDetaylari
                .Join(_context.Yoklamalar,
                    yd => yd.YoklamaId,
                    y => y.Id,
                    (yd, y) => new { yd, y })
                .Join(_context.Dersler,
                    x => x.y.DersId,
                    d => d.Id,
                    (x, d) => new { x.yd, d })
                .Join(_context.Bolumler,
                    x => x.d.BolumId,
                    b => b.Id,
                    (x, b) => new { x.yd, b })
                .Where(x => x.b.FakulteId == fakulte.Id)
                .AsQueryable();

            if (bolumId.HasValue && bolumId.Value > 0)
            {
                toplamYoklamaDetayQuery = toplamYoklamaDetayQuery.Where(x => x.b.Id == bolumId.Value);
            }

            var toplamYoklamaDetay = await toplamYoklamaDetayQuery.CountAsync();

            var varSayisi = await toplamYoklamaDetayQuery
                .Where(x => x.yd.Durum == YoklamaDurum.Var)
                .CountAsync();

            var yokSayisi = await toplamYoklamaDetayQuery
                .Where(x => x.yd.Durum == YoklamaDurum.Yok)
                .CountAsync();

            var devamOrani = toplamYoklamaDetay > 0
                ? Math.Round((double)varSayisi / toplamYoklamaDetay * 100, 2)
                : 0;

            // Ders bazında istatistikler
            var derslerQuery = _context.Dersler
                .Join(_context.Bolumler,
                    ders => ders.BolumId,
                    bolum => bolum.Id,
                    (ders, bolum) => new { ders, bolum })
                .Where(x => x.bolum.FakulteId == fakulte.Id)
                .Select(x => x.ders)
                .AsQueryable();

            if (bolumId.HasValue && bolumId.Value > 0)
            {
                derslerQuery = derslerQuery.Where(d => d.BolumId == bolumId.Value);
            }

            var dersler = await derslerQuery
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

            ViewBag.Fakulte = fakulte;
            ViewBag.Dekan = currentUser;
            ViewBag.ToplamYoklamaDetay = toplamYoklamaDetay;
            ViewBag.VarSayisi = varSayisi;
            ViewBag.YokSayisi = yokSayisi;
            ViewBag.DevamOrani = devamOrani;
            ViewBag.DersIstatistikleri = dersIstatistikleri;

            return View();
        }

        // GET: Dekan/OgrenciDetay/{id}
        public async Task<IActionResult> OgrenciDetay(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var fakulte = await GetDekanFakultesiAsync(currentUser.Id);
            if (fakulte == null)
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

            // Öğrencinin bu fakülteye kayıtlı olup olmadığını kontrol et
            var ogrencininFakultesi = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == ogrenci.Id)
                .Join(_context.Dersler,
                    dk => dk.DersId,
                    d => d.Id,
                    (dk, d) => d)
                .Join(_context.Bolumler,
                    d => d.BolumId,
                    b => b.Id,
                    (d, b) => b.FakulteId)
                .FirstOrDefaultAsync();

            if (ogrencininFakultesi != fakulte.Id)
            {
                return Forbid();
            }

            // Öğrencinin fakültedeki derslerini getir
            var dersler = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == ogrenci.Id)
                .Join(_context.Dersler,
                    dk => dk.DersId,
                    d => d.Id,
                    (dk, d) => d)
                .Join(_context.Bolumler,
                    d => d.BolumId,
                    b => b.Id,
                    (d, b) => new { d, b })
                .Where(x => x.b.FakulteId == fakulte.Id)
                .Select(x => x.d)
                .Include(d => d.Ogretmen)
                .Include(d => d.Bolum)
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

            // Genel istatistikler (fakülte genelinde)
            var genelToplam = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == ogrenci.Id && yd.Yoklama.Ders.Bolum.FakulteId == fakulte.Id)
                .CountAsync();

            var genelVar = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == ogrenci.Id && 
                             yd.Yoklama.Ders.Bolum.FakulteId == fakulte.Id && 
                             yd.Durum == YoklamaDurum.Var)
                .CountAsync();

            var genelYok = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == ogrenci.Id && 
                             yd.Yoklama.Ders.Bolum.FakulteId == fakulte.Id && 
                             yd.Durum == YoklamaDurum.Yok)
                .CountAsync();

            var genelDevamOrani = genelToplam > 0
                ? Math.Round((double)genelVar / genelToplam * 100, 2)
                : 0;

            ViewBag.Fakulte = fakulte;
            ViewBag.Dekan = currentUser;
            ViewBag.Ogrenci = ogrenci;
            ViewBag.DersDevamDurumlari = dersDevamDurumlari;
            ViewBag.GenelToplam = genelToplam;
            ViewBag.GenelVar = genelVar;
            ViewBag.GenelYok = genelYok;
            ViewBag.GenelDevamOrani = genelDevamOrani;

            return View();
        }
    }
}

