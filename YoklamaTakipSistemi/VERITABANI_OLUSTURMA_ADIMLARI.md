# Veritabanı Oluşturma Adımları

## Sorun
"Invalid object name 'Users'" hatası alıyorsunuz. Bu, veritabanının henüz oluşturulmadığı anlamına gelir.

## Çözüm: Manuel Migration Çalıştırma

### Adım 1: Package Manager Console'u Açın

Visual Studio'da:
1. **Tools** → **NuGet Package Manager** → **Package Manager Console**
2. Veya **View** → **Other Windows** → **Package Manager Console**

### Adım 2: Migration Komutunu Çalıştırın

Package Manager Console'da şu komutu yazın:

```powershell
Update-Database -Project YoklamaTakipSistemi.Infrastructure -StartupProject YoklamaTakipSistemi.Web
```

Bu komut:
- Veritabanını oluşturur
- Tüm tabloları oluşturur
- Migration'ları uygular

### Adım 3: Seed Data'yı Çalıştırın

Migration başarılı olduktan sonra, uygulamayı çalıştırın (F5). SeedData otomatik olarak çalışacak ve:
- Rolleri oluşturacak
- Admin kullanıcısını oluşturacak
- Tüm test verilerini ekleyecek

---

## Alternatif: Command Line (Terminal) ile

Eğer Package Manager Console çalışmıyorsa:

### Adım 1: Terminal/Command Prompt Açın

Visual Studio'da:
- **View** → **Terminal**
- Veya proje klasöründe Command Prompt açın

### Adım 2: Migration Komutunu Çalıştırın

```bash
dotnet ef database update --project YoklamaTakipSistemi.Infrastructure --startup-project YoklamaTakipSistemi.Web
```

---

## Migration'ları Yeniden Oluşturma (Gerekirse)

Eğer migration'lar SQLite için oluşturulmuşsa ve SQL Server için yeniden oluşturmak isterseniz:

### 1. Mevcut Migration'ları Silin

**DİKKAT:** Bu işlem migration dosyalarını siler, veritabanını silmez!

1. `YoklamaTakipSistemi.Infrastructure\Migrations` klasöründeki tüm dosyaları silin
2. Sadece klasörü boş bırakın

### 2. Yeni Migration Oluşturun

Package Manager Console'da:
```powershell
Add-Migration InitialCreate -Project YoklamaTakipSistemi.Infrastructure -StartupProject YoklamaTakipSistemi.Web
```

Veya Command Line'da:
```bash
dotnet ef migrations add InitialCreate --project YoklamaTakipSistemi.Infrastructure --startup-project YoklamaTakipSistemi.Web
```

### 3. Veritabanını Oluşturun

```powershell
Update-Database -Project YoklamaTakipSistemi.Infrastructure -StartupProject YoklamaTakipSistemi.Web
```

---

## Kontrol

Migration başarılı olduktan sonra:

### SQL Server Management Studio ile:
1. SSMS'i açın
2. `(localdb)\mssqllocaldb` instance'ına bağlanın
3. `YoklamaTakipSistemi` veritabanını görmelisiniz
4. Tabloları kontrol edin:
   - Users
   - Roles
   - Dersler
   - Bolumler
   - vb.

### Command Line ile:
```cmd
sqlcmd -S (localdb)\mssqllocaldb -E -d YoklamaTakipSistemi
```

Sonra:
```sql
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';
GO
```

---

## Hata Alırsanız

### "No migrations found" Hatası
- Migration klasöründe dosyalar olduğundan emin olun
- Veya yeni migration oluşturun (yukarıdaki adımlar)

### "Cannot connect to server" Hatası
- LocalDB'nin çalıştığından emin olun:
  ```cmd
  sqllocaldb start mssqllocaldb
  ```

### "Database already exists" Hatası
- Veritabanı zaten var, migration'ları uygulayın:
  ```powershell
  Update-Database
  ```




