using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YoklamaTakipSistemi.Core.Entities;

namespace YoklamaTakipSistemi.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet'ler
        public DbSet<Fakulte> Fakulteler { get; set; }
        public DbSet<Bolum> Bolumler { get; set; }
        public DbSet<Ders> Dersler { get; set; }
        public DbSet<DersKayit> DersKayitlari { get; set; }
        public DbSet<Yoklama> Yoklamalar { get; set; }
        public DbSet<YoklamaDetay> YoklamaDetaylari { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Identity tablolarının isimlerini özelleştir
            modelBuilder.Entity<ApplicationUser>().ToTable("Users");
            modelBuilder.Entity<IdentityRole<int>>().ToTable("Roles");
            modelBuilder.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
            modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
            modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("UserLogins");
            modelBuilder.Entity<IdentityUserToken<int>>().ToTable("UserTokens");
            modelBuilder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");

            // Fakulte
            modelBuilder.Entity<Fakulte>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FakulteAdi).IsRequired().HasMaxLength(200);

                entity.HasOne(e => e.Dekan)
                    .WithMany(u => u.DekanlikYaptiklariFakulteler)
                    .HasForeignKey(e => e.DekanId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Bolum
            modelBuilder.Entity<Bolum>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BolumAdi).IsRequired().HasMaxLength(200);
                entity.Property(e => e.BolumKodu).HasMaxLength(20);

                entity.HasOne(e => e.Fakulte)
                    .WithMany(f => f.Bolumler)
                    .HasForeignKey(e => e.FakulteId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.BolumBaskani)
                    .WithMany(u => u.BolumBaskanlikYaptiklari)
                    .HasForeignKey(e => e.BolumBaskaniId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Ders
            modelBuilder.Entity<Ders>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DersKodu).IsRequired().HasMaxLength(20);
                entity.Property(e => e.DersAdi).IsRequired().HasMaxLength(200);
                entity.Property(e => e.AkademikYil).IsRequired().HasMaxLength(20);

                entity.HasOne(e => e.Bolum)
                    .WithMany(b => b.Dersler)
                    .HasForeignKey(e => e.BolumId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Ogretmen)
                    .WithMany(u => u.VerdikleriDersler)
                    .HasForeignKey(e => e.OgretmenId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // DersKayit
            modelBuilder.Entity<DersKayit>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Ogrenci)
                    .WithMany(u => u.DersKayitlari)
                    .HasForeignKey(e => e.OgrenciId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Ders)
                    .WithMany(d => d.DersKayitlari)
                    .HasForeignKey(e => e.DersId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.OgrenciId, e.DersId }).IsUnique();
            });

            // Yoklama
            modelBuilder.Entity<Yoklama>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Ders)
                    .WithMany(d => d.Yoklamalar)
                    .HasForeignKey(e => e.DersId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.OlusturanKullanici)
                    .WithMany(u => u.OlusturduguYoklamalar)
                    .HasForeignKey(e => e.OlusturanKullaniciId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // YoklamaDetay
            modelBuilder.Entity<YoklamaDetay>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.Yoklama)
                    .WithMany(y => y.YoklamaDetaylari)
                    .HasForeignKey(e => e.YoklamaId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Ogrenci)
                    .WithMany(u => u.YoklamaDetaylari)
                    .HasForeignKey(e => e.OgrenciId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.IsaretleyenKullanici)
                    .WithMany()
                    .HasForeignKey(e => e.IsaretleyenKullaniciId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(e => new { e.YoklamaId, e.OgrenciId }).IsUnique();
            });

            // ActivityLog
            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Action).IsRequired().HasMaxLength(100);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.ActivityLogs)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}