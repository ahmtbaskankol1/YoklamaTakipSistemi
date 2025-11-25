using Microsoft.EntityFrameworkCore;
using YoklamaTakipSistemi.Core.DTOs;
using YoklamaTakipSistemi.Core.Entities;
using YoklamaTakipSistemi.Core.Enums;
using YoklamaTakipSistemi.Core.Interfaces;
using YoklamaTakipSistemi.Infrastructure.Data;

namespace YoklamaTakipSistemi.Infrastructure.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;

        public AdminService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Öğrenci Ders İşlemleri
        public async Task<bool> OgrenciyeDersAtaAsync(int ogrenciId, int dersId)
        {
            // Öğrenci ve ders var mı kontrol et
            var ogrenci = await _context.Users.FindAsync(ogrenciId);
            var ders = await _context.Dersler.FindAsync(dersId);

            if (ogrenci == null || ders == null || ogrenci.UserType != UserType.Ogrenci)
            {
                return false;
            }

            // Zaten kayıtlı mı kontrol et
            var mevcutKayit = await _context.DersKayitlari
                .FirstOrDefaultAsync(dk => dk.OgrenciId == ogrenciId && dk.DersId == dersId);

            if (mevcutKayit != null)
            {
                return false; // Zaten kayıtlı
            }

            // Yeni kayıt oluştur
            var dersKayit = new DersKayit
            {
                OgrenciId = ogrenciId,
                DersId = dersId,
                KayitTarihi = DateTime.Now,
                OnaylandiMi = true
            };

            _context.DersKayitlari.Add(dersKayit);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> OgrencidenDersCikarAsync(int ogrenciId, int dersId)
        {
            var dersKayit = await _context.DersKayitlari
                .FirstOrDefaultAsync(dk => dk.OgrenciId == ogrenciId && dk.DersId == dersId);

            if (dersKayit == null)
            {
                return false;
            }

            _context.DersKayitlari.Remove(dersKayit);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Ders>> OgrencininDersleriniGetirAsync(int ogrenciId)
        {
            return await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == ogrenciId)
                .Include(dk => dk.Ders)
                    .ThenInclude(d => d.Bolum)
                .Include(dk => dk.Ders)
                    .ThenInclude(d => d.Ogretmen)
                .Select(dk => dk.Ders)
                .ToListAsync();
        }

        public async Task<List<Ders>> OgrencininAlabilecegiDersleriGetirAsync(int ogrenciId)
        {
            // Öğrencinin aldığı derslerin ID'lerini al
            var alinanDersler = await _context.DersKayitlari
                .Where(dk => dk.OgrenciId == ogrenciId)
                .Select(dk => dk.DersId)
                .ToListAsync();

            // Öğrencinin almadığı tüm dersleri getir
            return await _context.Dersler
                .Where(d => !alinanDersler.Contains(d.Id))
                .Include(d => d.Bolum)
                .Include(d => d.Ogretmen)
                .ToListAsync();
        }

        // Öğretmen Ders İşlemleri
        public async Task<bool> OgretmeneDersAtaAsync(int ogretmenId, int dersId)
        {
            var ogretmen = await _context.Users.FindAsync(ogretmenId);
            var ders = await _context.Dersler.FindAsync(dersId);

            if (ogretmen == null || ders == null || ogretmen.UserType != UserType.Ogretmen)
            {
                return false;
            }

            // Dersin öğretmenini güncelle
            ders.OgretmenId = ogretmenId;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> OgretmendenDersCikarAsync(int ogretmenId, int dersId)
        {
            var ders = await _context.Dersler.FindAsync(dersId);

            if (ders == null || ders.OgretmenId != ogretmenId)
            {
                return false;
            }

            // Öğretmeni null yap veya başka bir öğretmen ataması yapılabilir
            // Şimdilik sadece kontrol ediyoruz, gerçek uygulamada alternatif öğretmen atanmalı
            // Bu durumda false döndürüyoruz çünkü dersin mutlaka bir öğretmeni olmalı
            return false;
        }

        public async Task<List<Ders>> OgretmeninDersleriniGetirAsync(int ogretmenId)
        {
            return await _context.Dersler
                .Where(d => d.OgretmenId == ogretmenId)
                .Include(d => d.Bolum)
                .Include(d => d.Ogretmen)
                .ToListAsync();
        }

        public async Task<List<Ders>> OgretmeninAlabilecegiDersleriGetirAsync(int ogretmenId)
        {
            // Öğretmenin verdiği derslerin ID'lerini al
            var verilenDersler = await _context.Dersler
                .Where(d => d.OgretmenId == ogretmenId)
                .Select(d => d.Id)
                .ToListAsync();

            // Öğretmenin vermediği tüm dersleri getir
            return await _context.Dersler
                .Where(d => !verilenDersler.Contains(d.Id))
                .Include(d => d.Bolum)
                .Include(d => d.Ogretmen)
                .ToListAsync();
        }

        // Yoklama İşlemleri
        public async Task<bool> YoklamaDetayGuncelleAsync(int yoklamaDetayId, YoklamaDurum durum, string? not, int adminId)
        {
            var yoklamaDetay = await _context.YoklamaDetaylari.FindAsync(yoklamaDetayId);

            if (yoklamaDetay == null)
            {
                return false;
            }

            yoklamaDetay.Durum = durum;
            yoklamaDetay.Not = not;
            yoklamaDetay.IsaretlenmeTarihi = DateTime.Now;
            yoklamaDetay.IsaretleyenKullaniciId = adminId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<YoklamaDetay>> YoklamaDetaylariniGetirAsync(int yoklamaId)
        {
            return await _context.YoklamaDetaylari
                .Where(yd => yd.YoklamaId == yoklamaId)
                .Include(yd => yd.Ogrenci)
                .Include(yd => yd.Yoklama)
                    .ThenInclude(y => y.Ders)
                .ToListAsync();
        }
    }
}




