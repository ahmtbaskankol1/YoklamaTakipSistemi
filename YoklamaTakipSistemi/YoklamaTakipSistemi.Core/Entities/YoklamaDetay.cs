using System;
using YoklamaTakipSistemi.Core.Enums;

namespace YoklamaTakipSistemi.Core.Entities
{
    public class YoklamaDetay : BaseEntity
    {
        // İlişkiler - Yoklama
        public int YoklamaId { get; set; }
        public Yoklama Yoklama { get; set; } = null!;

        // İlişkiler - Öğrenci
        public int OgrenciId { get; set; }
        public ApplicationUser Ogrenci { get; set; } = null!;

        // Durum Bilgileri
        public YoklamaDurum Durum { get; set; } = YoklamaDurum.Belirsiz;
        public DateTime? IsaretlenmeTarihi { get; set; }
        public int? IsaretleyenKullaniciId { get; set; }
        public ApplicationUser? IsaretleyenKullanici { get; set; }
        public string? Not { get; set; }
    }
}