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
    [Authorize(Roles = "Ogrenci")]
    public class OgrenciController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<OgrenciController> _logger;

        public OgrenciController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<OgrenciController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Ogrenci/Index
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            // Öğrencinin ders sayısı
            var dersSayisi = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == currentUser.Id)
                .CountAsync();

            // Toplam yoklama sayısı
            var yoklamaSayisi = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == currentUser.Id)
                .CountAsync();

            // Var olan yoklama sayısı
            var varSayisi = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == currentUser.Id && yd.Durum == YoklamaDurum.Var)
                .CountAsync();

            // Yok olan yoklama sayısı
            var yokSayisi = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == currentUser.Id && yd.Durum == YoklamaDurum.Yok)
                .CountAsync();

            ViewBag.DersSayisi = dersSayisi;
            ViewBag.YoklamaSayisi = yoklamaSayisi;
            ViewBag.VarSayisi = varSayisi;
            ViewBag.YokSayisi = yokSayisi;
            ViewBag.Ogrenci = currentUser;

            return View();
        }

        // GET: Ogrenci/Derslerim
        public async Task<IActionResult> Derslerim()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var dersler = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == currentUser.Id)
                .Include(dk => dk.Ders)
                    .ThenInclude(d => d.Bolum)
                .Include(dk => dk.Ders)
                    .ThenInclude(d => d.Ogretmen)
                .Select(dk => dk.Ders)
                .OrderBy(d => d.DersKodu)
                .ToListAsync();

            ViewBag.Ogrenci = currentUser;
            return View(dersler);
        }

        // GET: Ogrenci/Yoklamalarim
        public async Task<IActionResult> Yoklamalarim(int? dersId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            // Öğrencinin dersleri (filtre için)
            var dersler = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == currentUser.Id)
                .Include(dk => dk.Ders)
                .Select(dk => dk.Ders)
                .OrderBy(d => d.DersAdi)
                .ToListAsync();

            ViewBag.Dersler = dersler;
            ViewBag.SecilenDersId = dersId;

            // Yoklama detaylarını getir
            var yoklamaDetaylariQuery = _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == currentUser.Id)
                .Include(yd => yd.Yoklama)
                    .ThenInclude(y => y.Ders)
                        .ThenInclude(d => d.Bolum)
                .Include(yd => yd.Yoklama)
                    .ThenInclude(y => y.Ders)
                        .ThenInclude(d => d.Ogretmen)
                .AsQueryable();

            // Ders filtresi
            if (dersId.HasValue && dersId.Value > 0)
            {
                yoklamaDetaylariQuery = yoklamaDetaylariQuery
                    .Where(yd => yd.Yoklama.DersId == dersId.Value);
            }

            var yoklamaDetaylari = await yoklamaDetaylariQuery
                .OrderByDescending(yd => yd.Yoklama.YoklamaTarihi)
                .ThenByDescending(yd => yd.Yoklama.BaslangicSaati)
                .ToListAsync();

            ViewBag.Ogrenci = currentUser;
            return View(yoklamaDetaylari);
        }

        // GET: Ogrenci/Istatistiklerim
        public async Task<IActionResult> Istatistiklerim()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            // Tüm yoklama detayları
            var yoklamaDetaylari = await _context.YoklamaDetaylari
                .Where(yd => yd.OgrenciId == currentUser.Id)
                .Include(yd => yd.Yoklama)
                    .ThenInclude(y => y.Ders)
                .ToListAsync();

            // Genel istatistikler (sadece Var ve Yok)
            var toplamYoklama = yoklamaDetaylari.Count;
            var varSayisi = yoklamaDetaylari.Count(yd => yd.Durum == YoklamaDurum.Var);
            var yokSayisi = yoklamaDetaylari.Count(yd => yd.Durum == YoklamaDurum.Yok);

            var devamOrani = toplamYoklama > 0 
                ? Math.Round((double)varSayisi / toplamYoklama * 100, 2) 
                : 0;

            // Ders bazında istatistikler
            var dersKayitlari = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == currentUser.Id)
                .Include(dk => dk.Ders)
                .ToListAsync();

            var dersIstatistikListesi = new List<DersIstatistikViewModel>();
            
            foreach (var dk in dersKayitlari)
            {
                var dersYoklamaDetaylari = await _context.YoklamaDetaylari
                    .Where(yd => yd.OgrenciId == currentUser.Id && 
                                 yd.Yoklama.DersId == dk.DersId)
                    .ToListAsync();

                var dersVarSayisi = dersYoklamaDetaylari.Count(yd => yd.Durum == YoklamaDurum.Var);
                var dersYokSayisi = dersYoklamaDetaylari.Count(yd => yd.Durum == YoklamaDurum.Yok);
                var dersToplam = dersYoklamaDetaylari.Count;
                var dersDevamOrani = dersToplam > 0 
                    ? Math.Round((double)dersVarSayisi / dersToplam * 100, 2) 
                    : 0;

                dersIstatistikListesi.Add(new DersIstatistikViewModel
                {
                    Ders = dk.Ders,
                    Toplam = dersToplam,
                    Var = dersVarSayisi,
                    Yok = dersYokSayisi,
                    DevamOrani = dersDevamOrani
                });
            }

            ViewBag.Ogrenci = currentUser;
            ViewBag.ToplamYoklama = toplamYoklama;
            ViewBag.VarSayisi = varSayisi;
            ViewBag.YokSayisi = yokSayisi;
            ViewBag.DevamOrani = devamOrani;

            return View(dersIstatistikListesi);
        }

        // GET: Ogrenci/KodaKatil
        public IActionResult KodaKatil()
        {
            return View();
        }

        // POST: Ogrenci/KodaKatil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KodaKatil(string kod)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(kod))
            {
                TempData["ErrorMessage"] = "Lütfen bir kod giriniz.";
                return View();
            }

            // Koda göre aktif yoklama bul
            var yoklama = await _context.Yoklamalar
                .Include(y => y.Ders)
                .FirstOrDefaultAsync(y => y.KatilimKodu == kod && y.AktifMi);

            if (yoklama == null)
            {
                TempData["ErrorMessage"] = "Geçersiz veya süresi dolmuş kod.";
                return View();
            }

            // Öğrencinin bu derse kayıtlı olup olmadığını kontrol et
            var dersKayit = await _context.DersKayitlari
                .FirstOrDefaultAsync(dk => dk.OgrenciId == currentUser.Id && dk.DersId == yoklama.DersId);

            if (dersKayit == null)
            {
                TempData["ErrorMessage"] = "Bu derse kayıtlı değilsiniz.";
                return View();
            }

            // Zaman kontrolü - yoklama saatleri içinde mi?
            var simdi = DateTime.Now;
            if (simdi < yoklama.BaslangicSaati || simdi > yoklama.BitisSaati)
            {
                TempData["ErrorMessage"] = "Yoklama saatleri dışındasınız. Yoklama saatleri: " + 
                    yoklama.BaslangicSaati.ToString("HH:mm") + " - " + yoklama.BitisSaati.ToString("HH:mm");
                return View();
            }

            // Yoklama detayını kontrol et - zaten katılmış mı?
            var yoklamaDetay = await _context.YoklamaDetaylari
                .FirstOrDefaultAsync(yd => yd.YoklamaId == yoklama.Id && yd.OgrenciId == currentUser.Id);

            if (yoklamaDetay == null)
            {
                TempData["ErrorMessage"] = "Yoklama detayı bulunamadı.";
                return View();
            }

            // Öğrenci zaten katılmış mı?
            if (yoklamaDetay.Durum == YoklamaDurum.Var)
            {
                TempData["InfoMessage"] = "Bu yoklamaya zaten katıldınız.";
                return View();
            }

            // Yoklamaya katıl (Var olarak işaretle)
            yoklamaDetay.Durum = YoklamaDurum.Var;
            yoklamaDetay.IsaretlenmeTarihi = DateTime.Now;
            yoklamaDetay.IsaretleyenKullaniciId = currentUser.Id;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Yoklamaya başarıyla katıldınız! Ders: {yoklama.Ders.DersAdi}";
            return View();
        }
    }
}

