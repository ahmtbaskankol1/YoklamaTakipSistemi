using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoklamaTakipSistemi.Core.DTOs;
using YoklamaTakipSistemi.Core.Entities;
using YoklamaTakipSistemi.Core.Enums;
using YoklamaTakipSistemi.Core.Interfaces;
using YoklamaTakipSistemi.Infrastructure.Data;

namespace YoklamaTakipSistemi.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IAdminService adminService,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Admin/Index
        public IActionResult Index()
        {
            return View();
        }

        // GET: Admin/OgrenciDersYonetimi
        public async Task<IActionResult> OgrenciDersYonetimi()
        {
            var ogrenciler = await _context.Users
                .Where(u => u.UserType == UserType.Ogrenci && u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            ViewBag.Ogrenciler = ogrenciler;
            return View();
        }

        // GET: Admin/OgrenciDersleri/{id}
        public async Task<IActionResult> OgrenciDersleri(int id)
        {
            var ogrenci = await _context.Users.FindAsync(id);
            if (ogrenci == null || ogrenci.UserType != UserType.Ogrenci)
            {
                return NotFound();
            }

            var alinanDersler = await _adminService.OgrencininDersleriniGetirAsync(id);
            var alinabilirDersler = await _adminService.OgrencininAlabilecegiDersleriGetirAsync(id);

            ViewBag.Ogrenci = ogrenci;
            ViewBag.AlinanDersler = alinanDersler;
            ViewBag.AlinabilirDersler = alinabilirDersler;

            return View();
        }

        // POST: Admin/OgrenciyeDersAta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgrenciyeDersAta(int ogrenciId, int dersId)
        {
            var result = await _adminService.OgrenciyeDersAtaAsync(ogrenciId, dersId);
            
            if (result)
            {
                TempData["SuccessMessage"] = "Ders başarıyla öğrenciye atandı.";
            }
            else
            {
                TempData["ErrorMessage"] = "Ders atama işlemi başarısız oldu. Öğrenci zaten bu derse kayıtlı olabilir.";
            }

            return RedirectToAction(nameof(OgrenciDersleri), new { id = ogrenciId });
        }

        // POST: Admin/OgrenciSil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgrenciSil(int id)
        {
            var ogrenci = await _context.Users
                .Include(u => u.DersKayitlari)
                .Include(u => u.YoklamaDetaylari)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (ogrenci == null || ogrenci.UserType != UserType.Ogrenci)
            {
                TempData["ErrorMessage"] = "Öğrenci bulunamadı.";
                return RedirectToAction(nameof(OgrenciDersYonetimi));
            }

            // Soft delete
            ogrenci.IsActive = false;

            // İsteğe bağlı: Ders kayıtlarını da pasifleştir
            if (ogrenci.DersKayitlari.Any())
            {
                _context.DersKayitlari.RemoveRange(ogrenci.DersKayitlari);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Öğrenci başarıyla silindi.";
            return RedirectToAction(nameof(OgrenciDersYonetimi));
        }

        // POST: Admin/OgrencidenDersCikar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgrencidenDersCikar(int ogrenciId, int dersId)
        {
            var result = await _adminService.OgrencidenDersCikarAsync(ogrenciId, dersId);
            
            if (result)
            {
                TempData["SuccessMessage"] = "Ders başarıyla öğrenciden çıkarıldı.";
            }
            else
            {
                TempData["ErrorMessage"] = "Ders çıkarma işlemi başarısız oldu.";
            }

            return RedirectToAction(nameof(OgrenciDersleri), new { id = ogrenciId });
        }

        // GET: Admin/OgretmenDersYonetimi
        public async Task<IActionResult> OgretmenDersYonetimi()
        {
            var ogretmenler = await _context.Users
                .Where(u => u.UserType == UserType.Ogretmen && u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            ViewBag.Ogretmenler = ogretmenler;
            return View();
        }

        // GET: Admin/OgretmenDersleri/{id}
        public async Task<IActionResult> OgretmenDersleri(int id)
        {
            var ogretmen = await _context.Users.FindAsync(id);
            if (ogretmen == null || ogretmen.UserType != UserType.Ogretmen)
            {
                return NotFound();
            }

            var verilenDersler = await _adminService.OgretmeninDersleriniGetirAsync(id);
            var verilebilirDersler = await _adminService.OgretmeninAlabilecegiDersleriGetirAsync(id);

            ViewBag.Ogretmen = ogretmen;
            ViewBag.VerilenDersler = verilenDersler;
            ViewBag.VerilebilirDersler = verilebilirDersler;

            return View();
        }

        // POST: Admin/OgretmeneDersAta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgretmeneDersAta(int ogretmenId, int dersId)
        {
            var result = await _adminService.OgretmeneDersAtaAsync(ogretmenId, dersId);
            
            if (result)
            {
                TempData["SuccessMessage"] = "Ders başarıyla öğretmene atandı.";
            }
            else
            {
                TempData["ErrorMessage"] = "Ders atama işlemi başarısız oldu.";
            }

            return RedirectToAction(nameof(OgretmenDersleri), new { id = ogretmenId });
        }

        // GET: Admin/YoklamaYonetimi
        public async Task<IActionResult> YoklamaYonetimi(int? bolumId, int? dersId)
        {
            // Bölümler listesi (filtre için)
            var bolumler = await _context.Bolumler
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();
            ViewBag.Bolumler = bolumler;

            // Dersler listesi (filtre için)
            var dersler = await _context.Dersler
                .Include(d => d.Bolum)
                .OrderBy(d => d.DersAdi)
                .ToListAsync();
            ViewBag.Dersler = dersler;

            // Seçili bölüm ve ders
            ViewBag.SecilenBolumId = bolumId;
            ViewBag.SecilenDersId = dersId;

            // Yoklamaları filtrele
            var yoklamalarQuery = _context.Yoklamalar
                .Include(y => y.Ders)
                    .ThenInclude(d => d.Bolum)
                .Include(y => y.OlusturanKullanici)
                .AsQueryable();

            // Bölüm filtresi
            if (bolumId.HasValue && bolumId.Value > 0)
            {
                yoklamalarQuery = yoklamalarQuery.Where(y => y.Ders.BolumId == bolumId.Value);
            }

            // Ders filtresi
            if (dersId.HasValue && dersId.Value > 0)
            {
                yoklamalarQuery = yoklamalarQuery.Where(y => y.DersId == dersId.Value);
            }

            var yoklamalar = await yoklamalarQuery
                .OrderByDescending(y => y.YoklamaTarihi)
                .ToListAsync();

            return View(yoklamalar);
        }

        // GET: Admin/YoklamaDetaylari/{id}
        public async Task<IActionResult> YoklamaDetaylari(int id)
        {
            var yoklama = await _context.Yoklamalar
                .Include(y => y.Ders)
                    .ThenInclude(d => d.Bolum)
                .FirstOrDefaultAsync(y => y.Id == id);

            if (yoklama == null)
            {
                return NotFound();
            }

            var detaylar = await _adminService.YoklamaDetaylariniGetirAsync(id);

            ViewBag.Yoklama = yoklama;
            // Sadece Var ve Yok durumlarını göster
            ViewBag.YoklamaDurumlari = new List<YoklamaDurum> { YoklamaDurum.Var, YoklamaDurum.Yok };

            return View(detaylar);
        }

        // POST: Admin/YoklamaDetayGuncelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YoklamaDetayGuncelle(int yoklamaDetayId, YoklamaDurum durum, string? not)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var result = await _adminService.YoklamaDetayGuncelleAsync(yoklamaDetayId, durum, not, currentUser.Id);
            
            if (result)
            {
                TempData["SuccessMessage"] = "Yoklama durumu başarıyla güncellendi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Yoklama durumu güncellenemedi.";
            }

            // Yoklama ID'yi bul
            var yoklamaDetay = await _context.YoklamaDetaylari.FindAsync(yoklamaDetayId);
            if (yoklamaDetay != null)
            {
                return RedirectToAction(nameof(YoklamaDetaylari), new { id = yoklamaDetay.YoklamaId });
            }

            return RedirectToAction(nameof(YoklamaYonetimi));
        }

        // GET: Admin/OgretmenEkle
        public IActionResult OgretmenEkle()
        {
            return View();
        }

        // POST: Admin/OgretmenEkle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgretmenEkle(string email, string fullName, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(password))
            {
                TempData["ErrorMessage"] = "Tüm alanlar doldurulmalıdır.";
                return View();
            }

            // E-posta kontrolü
            if (await _userManager.FindByEmailAsync(email) != null)
            {
                TempData["ErrorMessage"] = "Bu e-posta adresi zaten kullanılıyor.";
                return View();
            }

            var ogretmen = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(ogretmen, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(ogretmen, "Ogretmen");
                TempData["SuccessMessage"] = "Öğretmen başarıyla oluşturuldu.";
                return RedirectToAction(nameof(OgretmenDersYonetimi));
            }
            else
            {
                TempData["ErrorMessage"] = "Öğretmen oluşturulurken hata oluştu: " + string.Join(", ", result.Errors.Select(e => e.Description));
                return View();
            }
        }

        // GET: Admin/OgrenciEkle
        public async Task<IActionResult> OgrenciEkle()
        {
            await LoadBolumlerAsync();
            return View();
        }

        // POST: Admin/OgrenciEkle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgrenciEkle(string fullName, string email, string password, string ogrenciNo, int bolumId)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(ogrenciNo) ||
                bolumId <= 0)
            {
                TempData["ErrorMessage"] = "Lütfen tüm alanları doldurun.";
                await LoadBolumlerAsync();
                return View();
            }

            // E-posta kontrolü
            if (await _userManager.FindByEmailAsync(email) != null)
            {
                TempData["ErrorMessage"] = "Bu e-posta adresi zaten kullanılıyor.";
                await LoadBolumlerAsync();
                return View();
            }

            // Öğrenci no kontrolü
            if (await _context.Users.AnyAsync(u => u.OgrenciNo == ogrenciNo))
            {
                TempData["ErrorMessage"] = "Bu öğrenci numarası sistemde mevcut.";
                await LoadBolumlerAsync();
                return View();
            }

            var bolum = await _context.Bolumler.FindAsync(bolumId);
            if (bolum == null)
            {
                TempData["ErrorMessage"] = "Geçersiz bölüm seçildi.";
                await LoadBolumlerAsync();
                return View();
            }

            var ogrenci = new ApplicationUser
            {
                FullName = fullName,
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                UserType = UserType.Ogrenci,
                OgrenciNo = ogrenciNo,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(ogrenci, password);
            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] = "Öğrenci oluşturulurken hata oluştu: " +
                    string.Join(", ", result.Errors.Select(e => e.Description));
                await LoadBolumlerAsync();
                return View();
            }

            await _userManager.AddToRoleAsync(ogrenci, "Ogrenci");

            // Bölümdeki tüm derslere otomatik kayıt
            var dersler = await _context.Dersler
                .Where(d => d.BolumId == bolumId)
                .Select(d => d.Id)
                .ToListAsync();

            foreach (var dersId in dersler)
            {
                _context.DersKayitlari.Add(new DersKayit
                {
                    DersId = dersId,
                    OgrenciId = ogrenci.Id,
                    KayitTarihi = DateTime.Now,
                    OnaylandiMi = true
                });
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Öğrenci başarıyla oluşturuldu ve bölüm derslerine kaydedildi.";
            return RedirectToAction(nameof(OgrenciDersYonetimi));
        }

        private async Task LoadBolumlerAsync()
        {
            ViewBag.Bolumler = await _context.Bolumler
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();
        }

        // GET: Admin/DersEkle
        public async Task<IActionResult> DersEkle()
        {
            var bolumler = await _context.Bolumler
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();

            var ogretmenler = await _context.Users
                .Where(u => u.UserType == UserType.Ogretmen && u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            ViewBag.Bolumler = bolumler;
            ViewBag.Ogretmenler = ogretmenler;
            ViewBag.Donemler = Enum.GetValues(typeof(Donem)).Cast<Donem>().ToList();

            return View();
        }

        // POST: Admin/DersEkle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DersEkle(
            string dersKodu,
            string dersAdi,
            int bolumId,
            int? ogretmenId,
            int kredi,
            Donem donem,
            string akademikYil)
        {
            if (string.IsNullOrWhiteSpace(dersKodu) || string.IsNullOrWhiteSpace(dersAdi))
            {
                TempData["ErrorMessage"] = "Ders kodu ve ders adı zorunludur.";
                return RedirectToAction(nameof(DersEkle));
            }

            // Ders kodu kontrolü
            if (await _context.Dersler.AnyAsync(d => d.DersKodu == dersKodu))
            {
                TempData["ErrorMessage"] = "Bu ders kodu zaten kullanılıyor.";
                return RedirectToAction(nameof(DersEkle));
            }

            // Bölüm kontrolü
            var bolum = await _context.Bolumler.FindAsync(bolumId);
            if (bolum == null)
            {
                TempData["ErrorMessage"] = "Geçersiz bölüm seçildi.";
                return RedirectToAction(nameof(DersEkle));
            }

            // Öğretmen kontrolü (opsiyonel)
            if (ogretmenId.HasValue && ogretmenId.Value > 0)
            {
                var ogretmen = await _context.Users.FindAsync(ogretmenId.Value);
                if (ogretmen == null || ogretmen.UserType != UserType.Ogretmen)
                {
                    TempData["ErrorMessage"] = "Geçersiz öğretmen seçildi.";
                    return RedirectToAction(nameof(DersEkle));
                }
            }
            else
            {
                ogretmenId = null; // Boş string'i null'a çevir
            }

            var ders = new Ders
            {
                DersKodu = dersKodu,
                DersAdi = dersAdi,
                BolumId = bolumId,
                OgretmenId = ogretmenId,
                Kredi = kredi,
                Donem = donem,
                AkademikYil = akademikYil
            };

            _context.Dersler.Add(ders);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ders başarıyla oluşturuldu.";
            return RedirectToAction(nameof(DersEkle));
        }

        // GET: Admin/DerseOgrenciTanimla
        public async Task<IActionResult> DerseOgrenciTanimla(int? dersId, int? bolumId)
        {
            var bolumler = await _context.Bolumler
                .OrderBy(b => b.BolumAdi)
                .ToListAsync();

            var derslerQuery = _context.Dersler
                .Include(d => d.Bolum)
                .AsQueryable();

            // Bölüm filtresi
            if (bolumId.HasValue && bolumId.Value > 0)
            {
                derslerQuery = derslerQuery.Where(d => d.BolumId == bolumId.Value);
            }

            var dersler = await derslerQuery
                .OrderBy(d => d.DersAdi)
                .ToListAsync();

            ViewBag.Bolumler = bolumler;
            ViewBag.Dersler = dersler;
            ViewBag.SecilenDersId = dersId;
            ViewBag.SecilenBolumId = bolumId;

            if (dersId.HasValue && dersId.Value > 0)
            {
                var ders = await _context.Dersler
                    .Include(d => d.Bolum)
                    .FirstOrDefaultAsync(d => d.Id == dersId.Value);

                if (ders == null)
                {
                    return NotFound();
                }

                // Bu derse kayıtlı öğrenciler
                var kayitliOgrenciler = await _context.DersKayitlari
                    .Where(dk => dk.DersId == dersId.Value)
                    .Include(dk => dk.Ogrenci)
                    .Select(dk => dk.Ogrenci)
                    .OrderBy(o => o.OgrenciNo)
                    .ToListAsync();

                // Bu derse kayıtlı olmayan öğrenciler (bölüm filtresine göre)
                var kayitliOgrenciIds = kayitliOgrenciler.Select(o => o.Id).ToList();
                
                // Bölüm filtresi varsa, o bölümdeki öğrencileri getir
                // Yoksa, dersin bölümündeki öğrencileri göster
                var hedefBolumId = bolumId.HasValue && bolumId.Value > 0 ? bolumId.Value : ders.BolumId;
                
                var kayitliOlmayanOgrenciler = await _context.Users
                    .Where(u => u.UserType == UserType.Ogrenci && 
                                u.IsActive && 
                                !kayitliOgrenciIds.Contains(u.Id))
                    .Join(_context.DersKayitlari,
                        ogrenci => ogrenci.Id,
                        dersKayit => dersKayit.OgrenciId,
                        (ogrenci, dersKayit) => new { ogrenci, dersKayit })
                    .Join(_context.Dersler,
                        x => x.dersKayit.DersId,
                        d => d.Id,
                        (x, d) => new { x.ogrenci, d })
                    .Where(x => x.d.BolumId == hedefBolumId)
                    .Select(x => x.ogrenci)
                    .Distinct()
                    .OrderBy(o => o.OgrenciNo)
                    .ToListAsync();

                // Eğer hiç öğrenci yoksa, tüm aktif öğrencileri göster
                if (!kayitliOlmayanOgrenciler.Any())
                {
                    kayitliOlmayanOgrenciler = await _context.Users
                        .Where(u => u.UserType == UserType.Ogrenci && u.IsActive && !kayitliOgrenciIds.Contains(u.Id))
                        .OrderBy(o => o.OgrenciNo)
                        .ToListAsync();
                }

                ViewBag.Ders = ders;
                ViewBag.KayitliOgrenciler = kayitliOgrenciler;
                ViewBag.KayitliOlmayanOgrenciler = kayitliOlmayanOgrenciler;
            }

            return View();
        }

        // POST: Admin/DerseOgrenciEkle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DerseOgrenciEkle(int dersId, int ogrenciId)
        {
            var result = await _adminService.OgrenciyeDersAtaAsync(ogrenciId, dersId);

            if (result)
            {
                TempData["SuccessMessage"] = "Öğrenci başarıyla derse eklendi.";
            }
            else
            {
                TempData["ErrorMessage"] = "Öğrenci derse eklenemedi. Öğrenci zaten bu derse kayıtlı olabilir.";
            }

            return RedirectToAction(nameof(DerseOgrenciTanimla), new { dersId = dersId });
        }

        // POST: Admin/DersOgrenciCikar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DersOgrenciCikar(int dersId, int ogrenciId)
        {
            var result = await _adminService.OgrencidenDersCikarAsync(ogrenciId, dersId);

            if (result)
            {
                TempData["SuccessMessage"] = "Öğrenci başarıyla dersten çıkarıldı.";
            }
            else
            {
                TempData["ErrorMessage"] = "Öğrenci dersten çıkarılamadı.";
            }

            return RedirectToAction(nameof(DerseOgrenciTanimla), new { dersId = dersId });
        }

        // POST: Admin/OgretmenSil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgretmenSil(int id)
        {
            var ogretmen = await _context.Users.FindAsync(id);
            if (ogretmen == null || ogretmen.UserType != UserType.Ogretmen)
            {
                TempData["ErrorMessage"] = "Öğretmen bulunamadı.";
                return RedirectToAction(nameof(OgretmenDersYonetimi));
            }

            // Öğretmenin dersleri var mı kontrol et
            var dersSayisi = await _context.Dersler
                .Where(d => d.OgretmenId == id)
                .CountAsync();

            if (dersSayisi > 0)
            {
                TempData["ErrorMessage"] = "Bu öğretmenin atandığı dersler bulunmaktadır. Önce derslerden öğretmeni çıkarmanız gerekmektedir.";
                return RedirectToAction(nameof(OgretmenDersYonetimi));
            }

            // Öğretmenin oluşturduğu yoklamalar var mı kontrol et
            var yoklamaSayisi = await _context.Yoklamalar
                .Where(y => y.OlusturanKullaniciId == id)
                .CountAsync();

            if (yoklamaSayisi > 0)
            {
                TempData["ErrorMessage"] = "Bu öğretmenin oluşturduğu yoklamalar bulunmaktadır. Öğretmen silinemez.";
                return RedirectToAction(nameof(OgretmenDersYonetimi));
            }

            // Soft delete (IsActive = false)
            ogretmen.IsActive = false;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Öğretmen başarıyla silindi.";
            return RedirectToAction(nameof(OgretmenDersYonetimi));
        }

        // GET: Admin/DersListesi
        public async Task<IActionResult> DersListesi()
        {
            var dersler = await _context.Dersler
                .Include(d => d.Bolum)
                .Include(d => d.Ogretmen)
                .OrderBy(d => d.DersAdi)
                .ToListAsync();

            return View(dersler);
        }

        // POST: Admin/DersSil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DersSil(int id)
        {
            var ders = await _context.Dersler
                .Include(d => d.DersKayitlari)
                .Include(d => d.Yoklamalar)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (ders == null)
            {
                TempData["ErrorMessage"] = "Ders bulunamadı.";
                return RedirectToAction(nameof(DersListesi));
            }

            // Derse kayıtlı öğrenciler var mı kontrol et
            if (ders.DersKayitlari.Any())
            {
                TempData["ErrorMessage"] = "Bu derse kayıtlı öğrenciler bulunmaktadır. Önce öğrencileri dersten çıkarmanız gerekmektedir.";
                return RedirectToAction(nameof(DersListesi));
            }

            // Dersin yoklamaları var mı kontrol et
            if (ders.Yoklamalar.Any())
            {
                TempData["ErrorMessage"] = "Bu ders için oluşturulmuş yoklamalar bulunmaktadır. Ders silinemez.";
                return RedirectToAction(nameof(DersListesi));
            }

            // Dersi sil
            _context.Dersler.Remove(ders);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ders başarıyla silindi.";
            return RedirectToAction(nameof(DersListesi));
        }
    }
}

