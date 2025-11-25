using System;

namespace YoklamaTakipSistemi.Core.Entities
{
    public class DersKayit : BaseEntity
    {
        // İlişkiler - Öğrenci
        public int OgrenciId { get; set; }
        public ApplicationUser Ogrenci { get; set; } = null!;

        // İlişkiler - Ders
        public int DersId { get; set; }
        public Ders Ders { get; set; } = null!;

        // Kayıt Bilgileri
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public bool OnaylandiMi { get; set; } = true;
    }
}