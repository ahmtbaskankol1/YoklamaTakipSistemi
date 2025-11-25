using System;

namespace YoklamaTakipSistemi.Core.Entities
{
    public class ActivityLog : BaseEntity
    {
        // İlişkiler - Kullanıcı
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        // Log Bilgileri
        public string Action { get; set; } = string.Empty;  // Örn: "YoklamaOlusturma"
        public string Details { get; set; } = string.Empty; // JSON formatında detaylar
        public string? IpAddress { get; set; }
        public DateTime ActionDate { get; set; } = DateTime.Now;
    }
}