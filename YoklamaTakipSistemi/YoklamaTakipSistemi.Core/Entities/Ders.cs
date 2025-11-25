using System.Collections.Generic;
using YoklamaTakipSistemi.Core.Enums;

namespace YoklamaTakipSistemi.Core.Entities
{
    public class Ders : BaseEntity
    {
        public string DersKodu { get; set; } = string.Empty;
        public string DersAdi { get; set; } = string.Empty;
        public int Kredi { get; set; }
        public Donem Donem { get; set; }
        public string AkademikYil { get; set; } = string.Empty; // Örn: "2024-2025"
        public string? Aciklama { get; set; }

        // İlişkiler - Bölüm
        public int BolumId { get; set; }
        public Bolum Bolum { get; set; } = null!;

        // İlişkiler - Öğretmen
        public int? OgretmenId { get; set; }
        public ApplicationUser? Ogretmen { get; set; }

        // İlişkiler - Ders kayıtları
        public ICollection<DersKayit> DersKayitlari { get; set; } = new List<DersKayit>();

        // İlişkiler - Yoklamalar
        public ICollection<Yoklama> Yoklamalar { get; set; } = new List<Yoklama>();
    }
}