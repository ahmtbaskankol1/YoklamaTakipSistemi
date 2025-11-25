# SQL Server Veritabanı Kurulumu

## 1. SQL Server LocalDB Kurulumu

Eğer SQL Server LocalDB yüklü değilse:
- Visual Studio Installer'dan "SQL Server Express LocalDB" bileşenini yükleyin
- Veya SQL Server Express'i indirip yükleyin

## 2. Connection String

Proje `appsettings.json` dosyasında şu connection string kullanılıyor:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=YoklamaTakipSistemi;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Bu connection string:
- **Server**: `(localdb)\mssqllocaldb` - LocalDB instance'ı kullanır
- **Database**: `YoklamaTakipSistemi` - Veritabanı adı
- **Trusted_Connection**: Windows Authentication kullanır
- **MultipleActiveResultSets**: Birden fazla aktif result set'e izin verir
- **TrustServerCertificate**: SSL sertifika doğrulamasını atlar (geliştirme için)

## 3. Farklı SQL Server Kullanımı

Eğer farklı bir SQL Server instance'ı kullanmak isterseniz:

### SQL Server Express (Named Instance):
```
Server=localhost\\SQLEXPRESS;Database=YoklamaTakipSistemi;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

### SQL Server (Default Instance):
```
Server=localhost;Database=YoklamaTakipSistemi;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

### SQL Server Authentication ile:
```
Server=localhost;Database=YoklamaTakipSistemi;User Id=sa;Password=YourPassword;MultipleActiveResultSets=true;TrustServerCertificate=True
```

## 4. Veritabanı Oluşturma

Uygulama ilk çalıştırıldığında:
1. Entity Framework Core otomatik olarak veritabanını oluşturur
2. Tüm tabloları oluşturur (migration'lar çalışır)
3. Seed data otomatik olarak eklenir

## 5. Manuel Veritabanı Oluşturma (Opsiyonel)

Eğer manuel olarak oluşturmak isterseniz:

```sql
CREATE DATABASE YoklamaTakipSistemi;
GO

USE YoklamaTakipSistemi;
GO
```

Sonra uygulamayı çalıştırın, migration'lar otomatik uygulanacaktır.

## 6. Migration Komutları

Eğer manuel migration yapmak isterseniz:

```bash
# Migration oluştur
dotnet ef migrations add InitialCreate --project YoklamaTakipSistemi.Infrastructure --startup-project YoklamaTakipSistemi.Web

# Veritabanını oluştur/güncelle
dotnet ef database update --project YoklamaTakipSistemi.Infrastructure --startup-project YoklamaTakipSistemi.Web
```

## 7. Veritabanını Sıfırlama

Veritabanını sıfırlamak için:
1. SQL Server Management Studio (SSMS) ile veritabanını silin
2. Veya şu komutu çalıştırın:
```bash
dotnet ef database drop --project YoklamaTakipSistemi.Infrastructure --startup-project YoklamaTakipSistemi.Web
```

Sonra uygulamayı tekrar çalıştırın, veritabanı otomatik oluşturulacaktır.

## 8. Kontrol

Veritabanının oluşturulduğunu kontrol etmek için:
- SQL Server Management Studio (SSMS) ile bağlanın
- `(localdb)\mssqllocaldb` instance'ına bağlanın
- `YoklamaTakipSistemi` veritabanını görmelisiniz




