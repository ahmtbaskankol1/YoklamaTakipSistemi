using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoklamaTakipSistemi.Core.Entities;
using YoklamaTakipSistemi.Core.Enums;
using YoklamaTakipSistemi.Infrastructure.Data;

namespace YoklamaTakipSistemi.Web.Controllers
{
    [Authorize(Roles = "Ogretmen")]
    public class OgretmenController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<OgretmenController> _logger;

        public OgretmenController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<OgretmenController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Ogretmen/Index
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            // Öğretmenin verdiği ders sayısı
            var dersSayisi = await _context.Dersler
                .Where(d => d.OgretmenId == currentUser.Id)
                .CountAsync();

            // Toplam yoklama sayısı
            var yoklamaSayisi = await _context.Yoklamalar
                .Where(y => y.OlusturanKullaniciId == currentUser.Id)
                .CountAsync();

            // Aktif yoklama sayısı
            var aktifYoklamaSayisi = await _context.Yoklamalar
                .Where(y => y.OlusturanKullaniciId == currentUser.Id && y.AktifMi)
                .CountAsync();

            // Toplam öğrenci sayısı (tüm derslerindeki öğrenciler)
            var ogrenciSayisi = await _context.DersKayitlari
                .Where(dk => dk.Ders.OgretmenId == currentUser.Id)
                .Select(dk => dk.OgrenciId)
                .Distinct()
                .CountAsync();

            ViewBag.DersSayisi = dersSayisi;
            ViewBag.YoklamaSayisi = yoklamaSayisi;
            ViewBag.AktifYoklamaSayisi = aktifYoklamaSayisi;
            ViewBag.OgrenciSayisi = ogrenciSayisi;
            ViewBag.Ogretmen = currentUser;

            return View();
        }

        // GET: Ogretmen/Derslerim
        public async Task<IActionResult> Derslerim()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var dersler = await _context.Dersler
                .Where(d => d.OgretmenId == currentUser.Id)
                .Include(d => d.Bolum)
                .Include(d => d.Ogretmen)
                .OrderBy(d => d.DersKodu)
                .ToListAsync();

            // Her ders için öğrenci sayısı
            foreach (var ders in dersler)
            {
                ders.DersKayitlari = await _context.DersKayitlari
                    .Where(dk => dk.DersId == ders.Id)
                    .ToListAsync();
            }

            ViewBag.Ogretmen = currentUser;
            return View(dersler);
        }

        // GET: Ogretmen/YoklamaOlustur
        public async Task<IActionResult> YoklamaOlustur()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var dersler = await _context.Dersler
                .Where(d => d.OgretmenId == currentUser.Id)
                .Include(d => d.Bolum)
                .OrderBy(d => d.DersAdi)
                .ToListAsync();

            ViewBag.Dersler = dersler;
            ViewBag.Ogretmen = currentUser;

            return View();
        }

        // POST: Ogretmen/YoklamaOlustur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YoklamaOlustur(
            int dersId,
            DateTime yoklamaTarihi,
            string baslangicSaati,
            string bitisSaati,
            string? aciklama)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            // Dersin bu öğretmene ait olduğunu kontrol et
            var ders = await _context.Dersler
                .FirstOrDefaultAsync(d => d.Id == dersId && d.OgretmenId == currentUser.Id);

            if (ders == null)
            {
                TempData["ErrorMessage"] = "Seçilen ders bulunamadı veya size ait değil.";
                return RedirectToAction(nameof(YoklamaOlustur));
            }

            // Saatleri parse et
            if (!TimeSpan.TryParse(baslangicSaati, out var baslangicTimeSpan) || 
                !TimeSpan.TryParse(bitisSaati, out var bitisTimeSpan))
            {
                TempData["ErrorMessage"] = "Geçersiz saat formatı.";
                return RedirectToAction(nameof(YoklamaOlustur));
            }

            // Saat kontrolü
            if (bitisTimeSpan <= baslangicTimeSpan)
            {
                TempData["ErrorMessage"] = "Bitiş saati başlangıç saatinden sonra olmalıdır.";
                return RedirectToAction(nameof(YoklamaOlustur));
            }

            // Tarih ve saatleri birleştir
            var baslangicDateTime = yoklamaTarihi.Date.Add(baslangicTimeSpan);
            var bitisDateTime = yoklamaTarihi.Date.Add(bitisTimeSpan);

            // Katılım kodu oluştur (6 haneli rastgele sayı)
            var random = new Random();
            string katilimKodu;
            bool kodBenzersiz = false;
            
            do
            {
                katilimKodu = random.Next(100000, 999999).ToString();
                // Kodun benzersiz olduğunu kontrol et (aktif yoklamalarda)
                kodBenzersiz = !await _context.Yoklamalar
                    .AnyAsync(y => y.KatilimKodu == katilimKodu && y.AktifMi);
            } while (!kodBenzersiz);

            // Yoklama oluştur
            var yoklama = new Yoklama
            {
                DersId = dersId,
                YoklamaTarihi = yoklamaTarihi.Date,
                BaslangicSaati = baslangicDateTime,
                BitisSaati = bitisDateTime,
                AktifMi = true,
                Tip = YoklamaTipi.OgretmenManuel, // Default değer
                Aciklama = aciklama,
                KatilimKodu = katilimKodu,
                OlusturanKullaniciId = currentUser.Id
            };

            _context.Yoklamalar.Add(yoklama);
            await _context.SaveChangesAsync();

            // Bu derse kayıtlı öğrenciler için yoklama detayları oluştur
            var kayitliOgrenciler = await _context.DersKayitlari
                .Where(dk => dk.DersId == dersId)
                .Select(dk => dk.OgrenciId)
                .ToListAsync();

            foreach (var ogrenciId in kayitliOgrenciler)
            {
                _context.YoklamaDetaylari.Add(new YoklamaDetay
                {
                    YoklamaId = yoklama.Id,
                    OgrenciId = ogrenciId,
                    Durum = YoklamaDurum.Yok, // Varsayılan olarak Yok
                    IsaretlenmeTarihi = null,
                    IsaretleyenKullaniciId = null
                });
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Yoklama başarıyla oluşturuldu. Katılım Kodu: <strong>{katilimKodu}</strong>";
            return RedirectToAction(nameof(Yoklamalarim), new { dersId = dersId });
        }

        // GET: Ogretmen/Yoklamalarim
        public async Task<IActionResult> Yoklamalarim(int? dersId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            // Öğretmenin dersleri (filtre için)
            var dersler = await _context.Dersler
                .Where(d => d.OgretmenId == currentUser.Id)
                .Include(d => d.Bolum)
                .OrderBy(d => d.DersAdi)
                .ToListAsync();

            ViewBag.Dersler = dersler;
            ViewBag.SecilenDersId = dersId;

            // Yoklamaları getir
            var yoklamalarQuery = _context.Yoklamalar
                .Where(y => y.OlusturanKullaniciId == currentUser.Id)
                .Include(y => y.Ders)
                    .ThenInclude(d => d.Bolum)
                .AsQueryable();

            // Ders filtresi
            if (dersId.HasValue && dersId.Value > 0)
            {
                yoklamalarQuery = yoklamalarQuery.Where(y => y.DersId == dersId.Value);
            }

            var yoklamalar = await yoklamalarQuery
                .OrderByDescending(y => y.YoklamaTarihi)
                .ThenByDescending(y => y.BaslangicSaati)
                .ToListAsync();

            ViewBag.Ogretmen = currentUser;
            return View(yoklamalar);
        }

        // GET: Ogretmen/YoklamaDetaylari/{id}
        public async Task<IActionResult> YoklamaDetaylari(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var yoklama = await _context.Yoklamalar
                .Include(y => y.Ders)
                    .ThenInclude(d => d.Bolum)
                .FirstOrDefaultAsync(y => y.Id == id);

            if (yoklama == null)
            {
                return NotFound();
            }

            // Yoklamanın bu öğretmene ait olduğunu kontrol et
            if (yoklama.OlusturanKullaniciId != currentUser.Id)
            {
                return Forbid();
            }

            var detaylar = await _context.YoklamaDetaylari
                .Where(yd => yd.YoklamaId == id)
                .Include(yd => yd.Ogrenci)
                .OrderBy(yd => yd.Ogrenci.OgrenciNo)
                .ToListAsync();

            ViewBag.Yoklama = yoklama;
            ViewBag.YoklamaDurumlari = new List<YoklamaDurum> { YoklamaDurum.Var, YoklamaDurum.Yok };
            ViewBag.Ogretmen = currentUser;

            return View(detaylar);
        }

        // POST: Ogretmen/YoklamaDetayGuncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YoklamaDetayGuncelle(int yoklamaDetayId, YoklamaDurum durum, string? not)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var yoklamaDetay = await _context.YoklamaDetaylari
                .Include(yd => yd.Yoklama)
                .FirstOrDefaultAsync(yd => yd.Id == yoklamaDetayId);

            if (yoklamaDetay == null)
            {
                return NotFound();
            }

            // Yoklamanın bu öğretmene ait olduğunu kontrol et
            if (yoklamaDetay.Yoklama.OlusturanKullaniciId != currentUser.Id)
            {
                return Forbid();
            }

            // Sadece Var ve Yok durumlarına izin ver
            if (durum != YoklamaDurum.Var && durum != YoklamaDurum.Yok)
            {
                TempData["ErrorMessage"] = "Sadece Var ve Yok durumları kullanılabilir.";
                return RedirectToAction(nameof(YoklamaDetaylari), new { id = yoklamaDetay.YoklamaId });
            }

            yoklamaDetay.Durum = durum;
            yoklamaDetay.Not = not;
            yoklamaDetay.IsaretlenmeTarihi = DateTime.Now;
            yoklamaDetay.IsaretleyenKullaniciId = currentUser.Id;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Yoklama durumu başarıyla güncellendi.";
            return RedirectToAction(nameof(YoklamaDetaylari), new { id = yoklamaDetay.YoklamaId });
        }

        // POST: Ogretmen/YoklamaKapat
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YoklamaKapat(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var yoklama = await _context.Yoklamalar
                .FirstOrDefaultAsync(y => y.Id == id);

            if (yoklama == null)
            {
                return NotFound();
            }

            // Yoklamanın bu öğretmene ait olduğunu kontrol et
            if (yoklama.OlusturanKullaniciId != currentUser.Id)
            {
                return Forbid();
            }

            yoklama.AktifMi = false;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Yoklama başarıyla kapatıldı.";
            return RedirectToAction(nameof(Yoklamalarim));
        }
    }
}

