using System.Collections.Generic;

namespace YoklamaTakipSistemi.Core.Entities
{
    public class Bolum : BaseEntity
    {
        public string BolumAdi { get; set; } = string.Empty;
        public string? BolumKodu { get; set; }
        public string? Aciklama { get; set; }

        // İlişkiler - Fakülte
        public int FakulteId { get; set; }
        public Fakulte Fakulte { get; set; } = null!;

        // İlişkiler - Bölüm Başkanı
        public int? BolumBaskaniId { get; set; }
        public ApplicationUser? BolumBaskani { get; set; }

        // İlişkiler - Bölümün dersleri
        public ICollection<Ders> Dersler { get; set; } = new List<Ders>();
    }
}