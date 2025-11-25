using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using YoklamaTakipSistemi.Core.Entities;
using YoklamaTakipSistemi.Core.Enums;

namespace YoklamaTakipSistemi.Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

            // Veritabanını oluştur (eğer yoksa)
            await context.Database.MigrateAsync();

            // Rolleri oluştur
            await SeedRoles(roleManager);

            // Admin kullanıcı oluştur
            await SeedAdminUser(userManager);

            // Test verileri oluştur
            await SeedTestData(context, userManager);
        }

        private static async Task SeedRoles(RoleManager<IdentityRole<int>> roleManager)
        {
            string[] roles = { "Admin", "Dekan", "BolumBaskani", "Ogretmen", "Ogrenci" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<int> { Name = role });
                }
            }
        }

        private static async Task SeedAdminUser(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@selcuk.edu.tr";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Sistem Yöneticisi",
                    EmailConfirmed = true,
                    UserType = UserType.Admin,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(admin, "Admin123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }

        private static async Task SeedTestData(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            // Eğer zaten veri varsa, seed etme
            if (await context.Fakulteler.AnyAsync())
            {
                return;
            }

            // =====================
            // 1. DEKAN OLUŞTUR
            // =====================
            var dekan = new ApplicationUser
            {
                UserName = "dekan@selcuk.edu.tr",
                Email = "dekan@selcuk.edu.tr",
                FullName = "Prof. Dr. Ahmet Yılmaz",
                EmailConfirmed = true,
                UserType = UserType.Dekan,
                IsActive = true
            };
            await userManager.CreateAsync(dekan, "Dekan123!");
            await userManager.AddToRoleAsync(dekan, "Dekan");

            // =====================
            // 2. FAKÜLTE OLUŞTUR
            // =====================
            var fakulte = new Fakulte
            {
                FakulteAdi = "Teknoloji Fakültesi",
                Aciklama = "Selçuk Üniversitesi Teknoloji Fakültesi",
                DekanId = dekan.Id
            };
            context.Fakulteler.Add(fakulte);
            await context.SaveChangesAsync();

            // =====================
            // 3. BÖLÜM BAŞKANLARI OLUŞTUR
            // =====================
            var blmBaskani = new ApplicationUser
            {
                UserName = "blmbaskan@selcuk.edu.tr",
                Email = "blmbaskan@selcuk.edu.tr",
                FullName = "Doç. Dr. Mehmet Kaya",
                EmailConfirmed = true,
                UserType = UserType.BolumBaskani,
                IsActive = true
            };
            await userManager.CreateAsync(blmBaskani, "Baskan123!");
            await userManager.AddToRoleAsync(blmBaskani, "BolumBaskani");

            var eemBaskani = new ApplicationUser
            {
                UserName = "eembaskan@selcuk.edu.tr",
                Email = "eembaskan@selcuk.edu.tr",
                FullName = "Prof. Dr. Ali Çelik",
                EmailConfirmed = true,
                UserType = UserType.BolumBaskani,
                IsActive = true
            };
            await userManager.CreateAsync(eemBaskani, "Baskan123!");
            await userManager.AddToRoleAsync(eemBaskani, "BolumBaskani");

            var makBaskani = new ApplicationUser
            {
                UserName = "makbaskan@selcuk.edu.tr",
                Email = "makbaskan@selcuk.edu.tr",
                FullName = "Doç. Dr. Fatma Şahin",
                EmailConfirmed = true,
                UserType = UserType.BolumBaskani,
                IsActive = true
            };
            await userManager.CreateAsync(makBaskani, "Baskan123!");
            await userManager.AddToRoleAsync(makBaskani, "BolumBaskani");

            // =====================
            // 4. BÖLÜMLER OLUŞTUR
            // =====================
            var blmBolum = new Bolum
            {
                BolumAdi = "Bilgisayar Mühendisliği",
                BolumKodu = "BLM",
                FakulteId = fakulte.Id,
                BolumBaskaniId = blmBaskani.Id
            };

            var eemBolum = new Bolum
            {
                BolumAdi = "Elektrik-Elektronik Mühendisliği",
                BolumKodu = "EEM",
                FakulteId = fakulte.Id,
                BolumBaskaniId = eemBaskani.Id
            };

            var makBolum = new Bolum
            {
                BolumAdi = "Makine Mühendisliği",
                BolumKodu = "MAK",
                FakulteId = fakulte.Id,
                BolumBaskaniId = makBaskani.Id
            };

            context.Bolumler.AddRange(blmBolum, eemBolum, makBolum);
            await context.SaveChangesAsync();

            // =====================
            // 5. ÖĞRETMENLER OLUŞTUR (Her bölüm için)
            // =====================
            // Bilgisayar Mühendisliği Öğretmenleri
            // Bulut Bilişim - Onur İnan
            var blmOgretmen1 = new ApplicationUser
            {
                UserName = "onur.inan@selcuk.edu.tr",
                Email = "onur.inan@selcuk.edu.tr",
                FullName = "Onur İnan",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(blmOgretmen1, "Ogretmen123!");
            await userManager.AddToRoleAsync(blmOgretmen1, "Ogretmen");

            // MVC Tabanlı Web Mimarisi - İlkay Çınar
            var blmOgretmen2 = new ApplicationUser
            {
                UserName = "ilkay.cinar@selcuk.edu.tr",
                Email = "ilkay.cinar@selcuk.edu.tr",
                FullName = "İlkay Çınar",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(blmOgretmen2, "Ogretmen123!");
            await userManager.AddToRoleAsync(blmOgretmen2, "Ogretmen");

            // Paralel Programlama ve Kablosuz Ağlar - Mustafa Gökmen
            var blmOgretmen3 = new ApplicationUser
            {
                UserName = "mustafa.gokmen@selcuk.edu.tr",
                Email = "mustafa.gokmen@selcuk.edu.tr",
                FullName = "Mustafa Gökmen",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(blmOgretmen3, "Ogretmen123!");
            await userManager.AddToRoleAsync(blmOgretmen3, "Ogretmen");

            // Veri İletişim Teknikleri - Ali Çetinkaya
            var blmOgretmen4 = new ApplicationUser
            {
                UserName = "ali.cetinkaya@selcuk.edu.tr",
                Email = "ali.cetinkaya@selcuk.edu.tr",
                FullName = "Ali Çetinkaya",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(blmOgretmen4, "Ogretmen123!");
            await userManager.AddToRoleAsync(blmOgretmen4, "Ogretmen");

            // Veri Bilimi - Züleyha Yılmaz Acar
            var blmOgretmen5 = new ApplicationUser
            {
                UserName = "zuleyha.yilmaz.acar@selcuk.edu.tr",
                Email = "zuleyha.yilmaz.acar@selcuk.edu.tr",
                FullName = "Züleyha Yılmaz Acar",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(blmOgretmen5, "Ogretmen123!");
            await userManager.AddToRoleAsync(blmOgretmen5, "Ogretmen");

            // Topluma Hizmet Uygulamaları - Fatih Başçiftçi
            var blmOgretmen6 = new ApplicationUser
            {
                UserName = "fatih.basciftci@selcuk.edu.tr",
                Email = "fatih.basciftci@selcuk.edu.tr",
                FullName = "Fatih Başçiftçi",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(blmOgretmen6, "Ogretmen123!");
            await userManager.AddToRoleAsync(blmOgretmen6, "Ogretmen");

            // Elektrik-Elektronik Mühendisliği Öğretmenleri
            var eemOgretmen1 = new ApplicationUser
            {
                UserName = "eem.ogretmen1@selcuk.edu.tr",
                Email = "eem.ogretmen1@selcuk.edu.tr",
                FullName = "Dr. Öğr. Üyesi Zeynep Arslan",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(eemOgretmen1, "Ogretmen123!");
            await userManager.AddToRoleAsync(eemOgretmen1, "Ogretmen");

            var eemOgretmen2 = new ApplicationUser
            {
                UserName = "eem.ogretmen2@selcuk.edu.tr",
                Email = "eem.ogretmen2@selcuk.edu.tr",
                FullName = "Dr. Öğr. Üyesi Burak Özdemir",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(eemOgretmen2, "Ogretmen123!");
            await userManager.AddToRoleAsync(eemOgretmen2, "Ogretmen");

            // Makine Mühendisliği Öğretmenleri
            var makOgretmen1 = new ApplicationUser
            {
                UserName = "mak.ogretmen1@selcuk.edu.tr",
                Email = "mak.ogretmen1@selcuk.edu.tr",
                FullName = "Dr. Öğr. Üyesi Emre Kılıç",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(makOgretmen1, "Ogretmen123!");
            await userManager.AddToRoleAsync(makOgretmen1, "Ogretmen");

            var makOgretmen2 = new ApplicationUser
            {
                UserName = "mak.ogretmen2@selcuk.edu.tr",
                Email = "mak.ogretmen2@selcuk.edu.tr",
                FullName = "Dr. Öğr. Üyesi Seda Aydın",
                EmailConfirmed = true,
                UserType = UserType.Ogretmen,
                IsActive = true
            };
            await userManager.CreateAsync(makOgretmen2, "Ogretmen123!");
            await userManager.AddToRoleAsync(makOgretmen2, "Ogretmen");

            // =====================
            // 6. DERSLER OLUŞTUR - BİLGİSAYAR MÜHENDİSLİĞİ (7 Ders)
            // =====================
            var blmDersler = new List<Ders>
            {
                new Ders
                {
                    DersKodu = "BLM301",
                    DersAdi = "Bulut Bilişim",
                    Kredi = 3,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = blmBolum.Id,
                    OgretmenId = blmOgretmen1.Id  // Onur İnan
                },
                new Ders
                {
                    DersKodu = "BLM302",
                    DersAdi = "MVC Tabanlı Web Mimarisi",
                    Kredi = 3,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = blmBolum.Id,
                    OgretmenId = blmOgretmen2.Id  // İlkay Çınar
                },
                new Ders
                {
                    DersKodu = "BLM303",
                    DersAdi = "Paralel Programlama",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = blmBolum.Id,
                    OgretmenId = blmOgretmen3.Id  // Mustafa Gökmen
                },
                new Ders
                {
                    DersKodu = "BLM304",
                    DersAdi = "Veri İletişim Teknikleri",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = blmBolum.Id,
                    OgretmenId = blmOgretmen4.Id  // Ali Çetinkaya
                },
                new Ders
                {
                    DersKodu = "BLM305",
                    DersAdi = "Veri Bilimi",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = blmBolum.Id,
                    OgretmenId = blmOgretmen5.Id  // Züleyha Yılmaz Acar
                },
                new Ders
                {
                    DersKodu = "BLM306",
                    DersAdi = "Topluma Hizmet Uygulamaları",
                    Kredi = 2,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = blmBolum.Id,
                    OgretmenId = blmOgretmen6.Id  // Fatih Başçiftçi
                },
                new Ders
                {
                    DersKodu = "BLM307",
                    DersAdi = "Kablosuz Ağlar",
                    Kredi = 3,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = blmBolum.Id,
                    OgretmenId = blmOgretmen3.Id  // Mustafa Gökmen
                }
            };

            // =====================
            // 7. DERSLER OLUŞTUR - ELEKTRİK-ELEKTRONİK MÜHENDİSLİĞİ (5 Ders)
            // =====================
            var eemDersler = new List<Ders>
            {
                new Ders
                {
                    DersKodu = "EEM301",
                    DersAdi = "Devre Analizi",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = eemBolum.Id,
                    OgretmenId = eemOgretmen1.Id
                },
                new Ders
                {
                    DersKodu = "EEM302",
                    DersAdi = "Elektromanyetik Alan Teorisi",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = eemBolum.Id,
                    OgretmenId = eemOgretmen1.Id
                },
                new Ders
                {
                    DersKodu = "EEM303",
                    DersAdi = "Sayısal Elektronik",
                    Kredi = 3,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = eemBolum.Id,
                    OgretmenId = eemOgretmen2.Id
                },
                new Ders
                {
                    DersKodu = "EEM304",
                    DersAdi = "Güç Elektroniği",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = eemBolum.Id,
                    OgretmenId = eemOgretmen2.Id
                },
                new Ders
                {
                    DersKodu = "EEM305",
                    DersAdi = "Kontrol Sistemleri",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = eemBolum.Id,
                    OgretmenId = eemOgretmen1.Id
                }
            };

            // =====================
            // 8. DERSLER OLUŞTUR - MAKİNE MÜHENDİSLİĞİ (5 Ders)
            // =====================
            var makDersler = new List<Ders>
            {
                new Ders
                {
                    DersKodu = "MAK301",
                    DersAdi = "Termodinamik",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = makBolum.Id,
                    OgretmenId = makOgretmen1.Id
                },
                new Ders
                {
                    DersKodu = "MAK302",
                    DersAdi = "Makine Elemanları",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = makBolum.Id,
                    OgretmenId = makOgretmen1.Id
                },
                new Ders
                {
                    DersKodu = "MAK303",
                    DersAdi = "Akışkanlar Mekaniği",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = makBolum.Id,
                    OgretmenId = makOgretmen2.Id
                },
                new Ders
                {
                    DersKodu = "MAK304",
                    DersAdi = "Isı Transferi",
                    Kredi = 4,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = makBolum.Id,
                    OgretmenId = makOgretmen2.Id
                },
                new Ders
                {
                    DersKodu = "MAK305",
                    DersAdi = "Üretim Teknikleri",
                    Kredi = 3,
                    Donem = Donem.Guz,
                    AkademikYil = "2024-2025",
                    BolumId = makBolum.Id,
                    OgretmenId = makOgretmen1.Id
                }
            };

            context.Dersler.AddRange(blmDersler);
            context.Dersler.AddRange(eemDersler);
            context.Dersler.AddRange(makDersler);
            await context.SaveChangesAsync();

            // =====================
            // 9. ÖĞRENCİLER OLUŞTUR (Her bölümden 5'er öğrenci)
            // =====================
            var blmOgrenciler = new List<ApplicationUser>();
            var eemOgrenciler = new List<ApplicationUser>();
            var makOgrenciler = new List<ApplicationUser>();

            // Bilgisayar Mühendisliği Öğrencileri
            for (int i = 1; i <= 5; i++)
            {
                var ogrenci = new ApplicationUser
                {
                    UserName = $"blm.ogrenci{i}@selcuk.edu.tr",
                    Email = $"blm.ogrenci{i}@selcuk.edu.tr",
                    FullName = $"Bilgisayar Mühendisliği Öğrencisi {i}",
                    OgrenciNo = $"BLM2024{i:00}",
                    EmailConfirmed = true,
                    UserType = UserType.Ogrenci,
                    IsActive = true
                };
                await userManager.CreateAsync(ogrenci, "Ogrenci123!");
                await userManager.AddToRoleAsync(ogrenci, "Ogrenci");
                blmOgrenciler.Add(ogrenci);
            }

            // Elektrik-Elektronik Mühendisliği Öğrencileri
            for (int i = 1; i <= 5; i++)
            {
                var ogrenci = new ApplicationUser
                {
                    UserName = $"eem.ogrenci{i}@selcuk.edu.tr",
                    Email = $"eem.ogrenci{i}@selcuk.edu.tr",
                    FullName = $"Elektrik-Elektronik Mühendisliği Öğrencisi {i}",
                    OgrenciNo = $"EEM2024{i:00}",
                    EmailConfirmed = true,
                    UserType = UserType.Ogrenci,
                    IsActive = true
                };
                await userManager.CreateAsync(ogrenci, "Ogrenci123!");
                await userManager.AddToRoleAsync(ogrenci, "Ogrenci");
                eemOgrenciler.Add(ogrenci);
            }

            // Makine Mühendisliği Öğrencileri
            for (int i = 1; i <= 5; i++)
            {
                var ogrenci = new ApplicationUser
                {
                    UserName = $"mak.ogrenci{i}@selcuk.edu.tr",
                    Email = $"mak.ogrenci{i}@selcuk.edu.tr",
                    FullName = $"Makine Mühendisliği Öğrencisi {i}",
                    OgrenciNo = $"MAK2024{i:00}",
                    EmailConfirmed = true,
                    UserType = UserType.Ogrenci,
                    IsActive = true
                };
                await userManager.CreateAsync(ogrenci, "Ogrenci123!");
                await userManager.AddToRoleAsync(ogrenci, "Ogrenci");
                makOgrenciler.Add(ogrenci);
            }

            // =====================
            // 10. DERS KAYITLARI - Her öğrenciye kendi bölümünün derslerini kaydet
            // Bilgisayar Mühendisliği öğrencilerine 7 ders, diğer bölümlere 5 ders
            // =====================
            // Bilgisayar Mühendisliği öğrencilerine BLM derslerini kaydet
            foreach (var ogrenci in blmOgrenciler)
            {
                foreach (var ders in blmDersler)
                {
                    context.DersKayitlari.Add(new DersKayit
                    {
                        OgrenciId = ogrenci.Id,
                        DersId = ders.Id,
                        KayitTarihi = DateTime.Now.AddDays(-30),
                        OnaylandiMi = true
                    });
                }
            }

            // Elektrik-Elektronik Mühendisliği öğrencilerine EEM derslerini kaydet
            foreach (var ogrenci in eemOgrenciler)
            {
                foreach (var ders in eemDersler)
                {
                    context.DersKayitlari.Add(new DersKayit
                    {
                        OgrenciId = ogrenci.Id,
                        DersId = ders.Id,
                        KayitTarihi = DateTime.Now.AddDays(-30),
                        OnaylandiMi = true
                    });
                }
            }

            // Makine Mühendisliği öğrencilerine MAK derslerini kaydet
            foreach (var ogrenci in makOgrenciler)
            {
                foreach (var ders in makDersler)
                {
                    context.DersKayitlari.Add(new DersKayit
                    {
                        OgrenciId = ogrenci.Id,
                        DersId = ders.Id,
                        KayitTarihi = DateTime.Now.AddDays(-30),
                        OnaylandiMi = true
                    });
                }
            }

            await context.SaveChangesAsync();

            // =====================
            // 11. SON 8 HAFTA İÇİN YOKLAMALAR OLUŞTUR
            // =====================
            await SeedYoklamalar(context, blmDersler, eemDersler, makDersler);
        }

        private static async Task SeedYoklamalar(
            ApplicationDbContext context,
            List<Ders> blmDersler,
            List<Ders> eemDersler,
            List<Ders> makDersler)
        {
            var random = new Random();

            // Türkçe gün isimleri
            var gunIsimleri = new Dictionary<DayOfWeek, string>
            {
                { DayOfWeek.Monday, "Pazartesi" },
                { DayOfWeek.Tuesday, "Salı" },
                { DayOfWeek.Wednesday, "Çarşamba" },
                { DayOfWeek.Thursday, "Perşembe" },
                { DayOfWeek.Friday, "Cuma" }
            };

            // Son 8 hafta için (bugünden geriye doğru)
            var bugun = DateTime.Today;
            var haftaGunleri = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };
            var dersSaatleri = new[] { 8, 9, 10, 11, 13, 14, 15, 16 }; // 08:00-16:00 arası saatler

            // TÜM DERSLER İÇİN AYNI SAYIDA YOKLAMA (Her hafta 1 yoklama = 8 hafta = 8 yoklama)
            const int haftaSayisi = 8;

            // BİLGİSAYAR MÜHENDİSLİĞİ DERSLERİ İÇİN YOKLAMALAR
            foreach (var ders in blmDersler)
            {
                // Her ders için aynı gün ve saat belirle (rastgele ama ders bazında sabit)
                var dersGunu = haftaGunleri[random.Next(haftaGunleri.Length)];
                var dersSaati = dersSaatleri[random.Next(dersSaatleri.Length)];

                // İlk haftanın Pazartesi gününü bul (8 hafta öncesinden başla)
                int gunFarki = ((int)bugun.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                var ilkHaftaPazartesi = bugun.AddDays(-((haftaSayisi - 1) * 7 + gunFarki));
                
                // İlk yoklama tarihini hesapla (dersin gününe göre)
                var ilkYoklamaTarihi = ilkHaftaPazartesi.AddDays((int)dersGunu - (int)DayOfWeek.Monday);

                // Her hafta için 1 yoklama (toplam 8 yoklama, her biri 7 gün arayla)
                for (int hafta = 0; hafta < haftaSayisi; hafta++)
                {
                    // Her hafta 7 gün ekle (12.11.2025 -> 19.11.2025 -> 26.11.2025)
                    var yoklamaTarihi = ilkYoklamaTarihi.AddDays(hafta * 7);

                    // Aynı saat (ders bazında sabit)
                    var baslangicSaati = yoklamaTarihi.AddHours(dersSaati);
                    var bitisSaati = baslangicSaati.AddHours(1.5);

                    // Öğretmen kontrolü
                    if (!ders.OgretmenId.HasValue)
                    {
                        continue; // Öğretmen yoksa yoklama oluşturma
                    }

                    var yoklama = new Yoklama
                    {
                        DersId = ders.Id,
                        YoklamaTarihi = yoklamaTarihi,
                        BaslangicSaati = baslangicSaati,
                        BitisSaati = bitisSaati,
                        AktifMi = false,
                        Tip = YoklamaTipi.OgretmenManuel, // Default değer
                        OlusturanKullaniciId = ders.OgretmenId.Value, // Dersin öğretmeni
                        Aciklama = $"{hafta + 1}. Hafta - {gunIsimleri[dersGunu]}"
                    };
                    context.Yoklamalar.Add(yoklama);
                    await context.SaveChangesAsync();

                    // Bu derse kayıtlı öğrenciler için yoklama detayları
                    var kayitliOgrenciler = await context.DersKayitlari
                        .Where(dk => dk.DersId == ders.Id)
                        .Select(dk => dk.OgrenciId)
                        .ToListAsync();

                    foreach (var ogrenciId in kayitliOgrenciler)
                    {
                        // Sadece Var veya Yok (80% Var, 20% Yok)
                        var durum = random.Next(100) < 80 
                            ? YoklamaDurum.Var 
                            : YoklamaDurum.Yok;

                        context.YoklamaDetaylari.Add(new YoklamaDetay
                        {
                            YoklamaId = yoklama.Id,
                            OgrenciId = ogrenciId,
                            Durum = durum,
                            IsaretlenmeTarihi = yoklamaTarihi.AddHours(dersSaati + 1),
                            IsaretleyenKullaniciId = ders.OgretmenId // Dersin öğretmeni
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }

            // ELEKTRİK-ELEKTRONİK MÜHENDİSLİĞİ DERSLERİ İÇİN YOKLAMALAR
            foreach (var ders in eemDersler)
            {
                // Her ders için aynı gün ve saat belirle (rastgele ama ders bazında sabit)
                var dersGunu = haftaGunleri[random.Next(haftaGunleri.Length)];
                var dersSaati = dersSaatleri[random.Next(dersSaatleri.Length)];

                // İlk haftanın Pazartesi gününü bul (8 hafta öncesinden başla)
                int gunFarki = ((int)bugun.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                var ilkHaftaPazartesi = bugun.AddDays(-((haftaSayisi - 1) * 7 + gunFarki));
                
                // İlk yoklama tarihini hesapla (dersin gününe göre)
                var ilkYoklamaTarihi = ilkHaftaPazartesi.AddDays((int)dersGunu - (int)DayOfWeek.Monday);

                for (int hafta = 0; hafta < haftaSayisi; hafta++)
                {
                    // Her hafta 7 gün ekle (12.11.2025 -> 19.11.2025 -> 26.11.2025)
                    var yoklamaTarihi = ilkYoklamaTarihi.AddDays(hafta * 7);

                    // Aynı saat (ders bazında sabit)
                    var baslangicSaati = yoklamaTarihi.AddHours(dersSaati);
                    var bitisSaati = baslangicSaati.AddHours(1.5);

                    // Öğretmen kontrolü
                    if (!ders.OgretmenId.HasValue)
                    {
                        continue; // Öğretmen yoksa yoklama oluşturma
                    }

                    var yoklama = new Yoklama
                    {
                        DersId = ders.Id,
                        YoklamaTarihi = yoklamaTarihi,
                        BaslangicSaati = baslangicSaati,
                        BitisSaati = bitisSaati,
                        AktifMi = false,
                        Tip = YoklamaTipi.OgretmenManuel, // Default değer
                        OlusturanKullaniciId = ders.OgretmenId.Value, // Dersin öğretmeni
                        Aciklama = $"{hafta + 1}. Hafta - {gunIsimleri[dersGunu]}"
                    };
                    context.Yoklamalar.Add(yoklama);
                    await context.SaveChangesAsync();

                    var kayitliOgrenciler = await context.DersKayitlari
                        .Where(dk => dk.DersId == ders.Id)
                        .Select(dk => dk.OgrenciId)
                        .ToListAsync();

                    foreach (var ogrenciId in kayitliOgrenciler)
                    {
                        var durum = random.Next(100) < 80 
                            ? YoklamaDurum.Var 
                            : YoklamaDurum.Yok;

                        context.YoklamaDetaylari.Add(new YoklamaDetay
                        {
                            YoklamaId = yoklama.Id,
                            OgrenciId = ogrenciId,
                            Durum = durum,
                            IsaretlenmeTarihi = yoklamaTarihi.AddHours(dersSaati + 1),
                            IsaretleyenKullaniciId = ders.OgretmenId // Dersin öğretmeni
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }

            // MAKİNE MÜHENDİSLİĞİ DERSLERİ İÇİN YOKLAMALAR
            foreach (var ders in makDersler)
            {
                // Her ders için aynı gün ve saat belirle (rastgele ama ders bazında sabit)
                var dersGunu = haftaGunleri[random.Next(haftaGunleri.Length)];
                var dersSaati = dersSaatleri[random.Next(dersSaatleri.Length)];

                // İlk haftanın Pazartesi gününü bul (8 hafta öncesinden başla)
                int gunFarki = ((int)bugun.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                var ilkHaftaPazartesi = bugun.AddDays(-((haftaSayisi - 1) * 7 + gunFarki));
                
                // İlk yoklama tarihini hesapla (dersin gününe göre)
                var ilkYoklamaTarihi = ilkHaftaPazartesi.AddDays((int)dersGunu - (int)DayOfWeek.Monday);

                for (int hafta = 0; hafta < haftaSayisi; hafta++)
                {
                    // Her hafta 7 gün ekle (12.11.2025 -> 19.11.2025 -> 26.11.2025)
                    var yoklamaTarihi = ilkYoklamaTarihi.AddDays(hafta * 7);

                    // Aynı saat (ders bazında sabit)
                    var baslangicSaati = yoklamaTarihi.AddHours(dersSaati);
                    var bitisSaati = baslangicSaati.AddHours(1.5);

                    // Öğretmen kontrolü
                    if (!ders.OgretmenId.HasValue)
                    {
                        continue; // Öğretmen yoksa yoklama oluşturma
                    }

                    var yoklama = new Yoklama
                    {
                        DersId = ders.Id,
                        YoklamaTarihi = yoklamaTarihi,
                        BaslangicSaati = baslangicSaati,
                        BitisSaati = bitisSaati,
                        AktifMi = false,
                        Tip = YoklamaTipi.OgretmenManuel, // Default değer
                        OlusturanKullaniciId = ders.OgretmenId.Value, // Dersin öğretmeni
                        Aciklama = $"{hafta + 1}. Hafta - {gunIsimleri[dersGunu]}"
                    };
                    context.Yoklamalar.Add(yoklama);
                    await context.SaveChangesAsync();

                    var kayitliOgrenciler = await context.DersKayitlari
                        .Where(dk => dk.DersId == ders.Id)
                        .Select(dk => dk.OgrenciId)
                        .ToListAsync();

                    foreach (var ogrenciId in kayitliOgrenciler)
                    {
                        var durum = random.Next(100) < 80 
                            ? YoklamaDurum.Var 
                            : YoklamaDurum.Yok;

                        context.YoklamaDetaylari.Add(new YoklamaDetay
                        {
                            YoklamaId = yoklama.Id,
                            OgrenciId = ogrenciId,
                            Durum = durum,
                            IsaretlenmeTarihi = yoklamaTarihi.AddHours(dersSaati + 1),
                            IsaretleyenKullaniciId = ders.OgretmenId // Dersin öğretmeni
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}