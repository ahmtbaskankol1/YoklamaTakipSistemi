# SQL Server "Users" Tablosu Bulunamıyor Hatası - Çözüm

## Sorun
`Invalid object name 'Users'` hatası alıyorsunuz.

## Olası Nedenler
1. Veritabanı henüz oluşturulmamış
2. Yanlış veritabanına bağlanmışsınız
3. Tablolar henüz oluşturulmamış

## Çözüm Adımları

### Adım 1: Hangi Veritabanına Bağlı Olduğunuzu Kontrol Edin

SQL komut satırında şunu yazın:
```sql
SELECT DB_NAME() AS CurrentDatabase;
GO
```

Bu, şu anda hangi veritabanında olduğunuzu gösterir.

### Adım 2: Tüm Veritabanlarını Listeleyin

```sql
SELECT name FROM sys.databases;
GO
```

Bu komut tüm veritabanlarını listeler. `YoklamaTakipSistemi` veritabanını görmelisiniz.

### Adım 3: Doğru Veritabanına Geçin

Eğer `YoklamaTakipSistemi` veritabanı varsa:
```sql
USE YoklamaTakipSistemi;
GO
```

Eğer veritabanı yoksa, önce uygulamayı çalıştırmanız gerekir!

### Adım 4: Tabloları Listeleyin

```sql
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';
GO
```

Bu komut veritabanındaki tüm tabloları gösterir.

### Adım 5: Identity Tablolarını Kontrol Edin

ASP.NET Core Identity kullandığımız için tablo isimleri şöyle olabilir:
- `AspNetUsers` (Identity'nin varsayılan tablo adı)
- Veya `Users` (eğer ApplicationDbContext'te özelleştirildiyse)

Kontrol edin:
```sql
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME LIKE '%User%' OR TABLE_NAME LIKE '%AspNet%';
GO
```

---

## EN ÖNEMLİ ÇÖZÜM: Uygulamayı Çalıştırın!

Eğer veritabanı henüz oluşturulmadıysa:

1. **Visual Studio'da projeyi çalıştırın** (F5)
2. Uygulama başladığında:
   - Entity Framework Core otomatik olarak veritabanını oluşturur
   - Tüm tabloları oluşturur
   - Seed data'yı ekler

3. Uygulama başladıktan sonra SQL'e tekrar bağlanın

---

## Doğru Bağlantı Komutu

Veritabanı oluşturulduktan sonra, şu komutla bağlanın:

```cmd
sqlcmd -S (localdb)\mssqllocaldb -E -d YoklamaTakipSistemi
```

---

## Tablo İsimlerini Kontrol Etme

ApplicationDbContext'te tablo isimleri özelleştirilmiş olabilir. Kontrol edin:

```sql
-- Tüm tabloları gör
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';
GO

-- Identity tablolarını gör
SELECT name FROM sys.tables WHERE name LIKE '%User%' OR name LIKE '%Role%';
GO
```

---

## Hızlı Test

Veritabanının var olup olmadığını test edin:

```sql
-- Veritabanı var mı?
IF DB_ID('YoklamaTakipSistemi') IS NOT NULL
    PRINT 'Veritabanı mevcut!'
ELSE
    PRINT 'Veritabanı bulunamadı! Uygulamayı çalıştırın!'
GO
```




