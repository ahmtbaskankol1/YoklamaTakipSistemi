using System.Collections.Generic;
using System;
using YoklamaTakipSistemi.Core.Enums;

namespace YoklamaTakipSistemi.Core.Entities
{
    public class Yoklama : BaseEntity
    {
        // İlişkiler - Ders
        public int DersId { get; set; }
        public Ders Ders { get; set; } = null!;

        // Yoklama Bilgileri
        public DateTime YoklamaTarihi { get; set; }
        public DateTime BaslangicSaati { get; set; }
        public DateTime BitisSaati { get; set; }
        public bool AktifMi { get; set; } = true;
        public YoklamaTipi Tip { get; set; } = YoklamaTipi.OgretmenManuel;
        public string? Aciklama { get; set; }
        public string? KatilimKodu { get; set; } // Öğrencilerin yoklamaya katılmak için kullanacağı kod

        // İlişkiler - Oluşturan (Öğretmen/Admin)
        public int OlusturanKullaniciId { get; set; }
        public ApplicationUser OlusturanKullanici { get; set; } = null!;

        // İlişkiler - Yoklama detayları
        public ICollection<YoklamaDetay> YoklamaDetaylari { get; set; } = new List<YoklamaDetay>();
    }
}