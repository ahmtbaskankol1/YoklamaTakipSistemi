using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System;
using YoklamaTakipSistemi.Core.Enums;

namespace YoklamaTakipSistemi.Core.Entities
{
    public class ApplicationUser : IdentityUser<int>
    {
        // Kişisel Bilgiler
        public string FullName { get; set; } = string.Empty;
        public string? OgrenciNo { get; set; }  // Sadece öğrenciler için
        public UserType UserType { get; set; }

        // Tarihler
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;

        // İlişkiler - Öğretmen olarak verdiği dersler
        public ICollection<Ders> VerdikleriDersler { get; set; } = new List<Ders>();

        // İlişkiler - Öğrenci olarak aldığı dersler
        public ICollection<DersKayit> DersKayitlari { get; set; } = new List<DersKayit>();

        // İlişkiler - Yoklama detayları (öğrenci olarak)
        public ICollection<YoklamaDetay> YoklamaDetaylari { get; set; } = new List<YoklamaDetay>();

        // İlişkiler - Oluşturduğu yoklamalar (öğretmen/admin olarak)
        public ICollection<Yoklama> OlusturduguYoklamalar { get; set; } = new List<Yoklama>();

        // İlişkiler - Dekan olduğu fakülteler
        public ICollection<Fakulte> DekanlikYaptiklariFakulteler { get; set; } = new List<Fakulte>();

        // İlişkiler - Bölüm başkanı olduğu bölümler
        public ICollection<Bolum> BolumBaskanlikYaptiklari { get; set; } = new List<Bolum>();

        // İlişkiler - Activity Log
        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
    }
}