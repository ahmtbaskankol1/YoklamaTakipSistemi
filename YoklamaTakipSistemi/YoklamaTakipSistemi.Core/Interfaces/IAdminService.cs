using YoklamaTakipSistemi.Core.DTOs;
using YoklamaTakipSistemi.Core.Entities;
using YoklamaTakipSistemi.Core.Enums;

namespace YoklamaTakipSistemi.Core.Interfaces
{
    public interface IAdminService
    {
        // Öğrenci Ders İşlemleri
        Task<bool> OgrenciyeDersAtaAsync(int ogrenciId, int dersId);
        Task<bool> OgrencidenDersCikarAsync(int ogrenciId, int dersId);
        Task<List<Ders>> OgrencininDersleriniGetirAsync(int ogrenciId);
        Task<List<Ders>> OgrencininAlabilecegiDersleriGetirAsync(int ogrenciId);

        // Öğretmen Ders İşlemleri
        Task<bool> OgretmeneDersAtaAsync(int ogretmenId, int dersId);
        Task<bool> OgretmendenDersCikarAsync(int ogretmenId, int dersId);
        Task<List<Ders>> OgretmeninDersleriniGetirAsync(int ogretmenId);
        Task<List<Ders>> OgretmeninAlabilecegiDersleriGetirAsync(int ogretmenId);

        // Yoklama İşlemleri
        Task<bool> YoklamaDetayGuncelleAsync(int yoklamaDetayId, YoklamaDurum durum, string? not, int adminId);
        Task<List<YoklamaDetay>> YoklamaDetaylariniGetirAsync(int yoklamaId);
    }
}

