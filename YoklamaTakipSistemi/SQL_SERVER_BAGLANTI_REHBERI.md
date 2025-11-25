# SQL Server Veritabanına Bağlanma Rehberi

## Yöntem 1: SQL Server Management Studio (SSMS) ile Bağlanma

### Adım 1: SSMS'i İndirin ve Yükleyin
1. [SQL Server Management Studio (SSMS)](https://aka.ms/ssmsfullsetup) linkinden indirin
2. Kurulumu tamamlayın

### Adım 2: SSMS'de Bağlanma
1. SSMS'i açın
2. **Server name** alanına şunu yazın:
   ```
   (localdb)\mssqllocaldb
   ```
   veya
   ```
   localhost\mssqllocaldb
   ```
3. **Authentication** olarak **Windows Authentication** seçin
4. **Connect** butonuna tıklayın

### Adım 3: Veritabanını Bulma
1. Sol panelde **Databases** klasörünü genişletin
2. **YoklamaTakipSistemi** veritabanını göreceksiniz
3. Veritabanını genişleterek tabloları görebilirsiniz

---

## Yöntem 2: Visual Studio'dan Bağlanma

### Adım 1: Server Explorer'ı Açın
1. Visual Studio'da **View** → **Server Explorer** menüsünü açın
2. Veya **Ctrl+Alt+S** tuşlarına basın

### Adım 2: Veri Bağlantısı Ekleme
1. **Server Explorer**'da **Data Connections** üzerine sağ tıklayın
2. **Add Connection** seçin

### Adım 3: Bağlantı Bilgilerini Girin
1. **Data source**: **Microsoft SQL Server (SqlClient)** seçin
2. **Server name**: `(localdb)\mssqllocaldb` yazın
3. **Authentication**: **Use Windows Authentication** seçin
4. **Select or enter a database name**: **YoklamaTakipSistemi** seçin
5. **Test Connection** butonuna tıklayarak bağlantıyı test edin
6. **OK** butonuna tıklayın

### Adım 4: Veritabanını İnceleme
1. **Server Explorer**'da **Data Connections** altında bağlantınızı göreceksiniz
2. Genişleterek tabloları, view'ları ve stored procedure'ları görebilirsiniz
3. Tablolara çift tıklayarak verileri görebilirsiniz

---

## Yöntem 3: Visual Studio Code ile (SQL Server Extension)

### Adım 1: Extension Yükleyin
1. VS Code'da **Extensions** (Ctrl+Shift+X) açın
2. **SQL Server (mssql)** extension'ını arayın ve yükleyin

### Adım 2: Bağlanma
1. **Ctrl+Shift+P** tuşlarına basın
2. **MS SQL: Connect** yazın ve seçin
3. Connection string girin:
   ```
   Server=(localdb)\mssqllocaldb;Database=YoklamaTakipSistemi;Trusted_Connection=True;
   ```

---

## Yöntem 4: Azure Data Studio ile

1. [Azure Data Studio](https://aka.ms/azuredatastudio) indirin
2. Yeni bağlantı oluşturun:
   - Server: `(localdb)\mssqllocaldb`
   - Authentication: Windows Authentication
   - Database: `YoklamaTakipSistemi`

---

## Yöntem 5: Command Line (sqlcmd) ile

### Windows Command Prompt:
```cmd
sqlcmd -S (localdb)\mssqllocaldb -E -d YoklamaTakipSistemi
```

### Komutlar:
```sql
-- Tüm tabloları listele
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';

-- Kullanıcıları listele
SELECT * FROM Users;

-- Dersleri listele
SELECT * FROM Dersler;

-- Çıkış
EXIT
```

---

## Yöntem 6: .NET CLI ile (Entity Framework Tools)

### Veritabanını görmek için:
```bash
# Migration'ları listele
dotnet ef migrations list --project YoklamaTakipSistemi.Infrastructure --startup-project YoklamaTakipSistemi.Web

# Veritabanı durumunu kontrol et
dotnet ef database info --project YoklamaTakipSistemi.Infrastructure --startup-project YoklamaTakipSistemi.Web
```

---

## Önemli Notlar

### LocalDB Instance'ını Kontrol Etme
Eğer bağlanamıyorsanız, LocalDB'nin çalışıp çalışmadığını kontrol edin:

**Command Prompt'ta:**
```cmd
sqllocaldb info
sqllocaldb info mssqllocaldb
sqllocaldb start mssqllocaldb
```

### Farklı SQL Server Instance'ı Kullanıyorsanız

Eğer connection string'inizde farklı bir server varsa (örneğin `localhost\SQLEXPRESS`), o zaman:

**SSMS'de:**
- Server name: `localhost\SQLEXPRESS` veya sadece `localhost`

**Visual Studio'da:**
- Server name: `localhost\SQLEXPRESS` veya sadece `localhost`

### Connection String'i Kontrol Etme

`appsettings.json` dosyasındaki connection string'i kontrol edin:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=YoklamaTakipSistemi;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

---

## Hızlı SQL Sorguları

### Tüm Kullanıcıları Görmek:
```sql
SELECT Id, UserName, Email, FullName, UserType, IsActive 
FROM Users;
```

### Tüm Dersleri Görmek:
```sql
SELECT d.Id, d.DersKodu, d.DersAdi, d.Kredi, b.BolumAdi, u.FullName as Ogretmen
FROM Dersler d
INNER JOIN Bolumler b ON d.BolumId = b.Id
INNER JOIN Users u ON d.OgretmenId = u.Id;
```

### Öğrenci Ders Kayıtlarını Görmek:
```sql
SELECT u.FullName as Ogrenci, d.DersAdi, dk.KayitTarihi
FROM DersKayitlari dk
INNER JOIN Users u ON dk.OgrenciId = u.Id
INNER JOIN Dersler d ON dk.DersId = d.Id
ORDER BY u.FullName;
```

### Bilgisayar Mühendisliği Öğrencilerinin Derslerini Görmek:
```sql
SELECT u.FullName as Ogrenci, u.OgrenciNo, d.DersAdi, d.DersKodu
FROM DersKayitlari dk
INNER JOIN Users u ON dk.OgrenciId = u.Id
INNER JOIN Dersler d ON dk.DersId = d.Id
INNER JOIN Bolumler b ON d.BolumId = b.Id
WHERE b.BolumAdi = 'Bilgisayar Mühendisliği'
ORDER BY u.FullName, d.DersKodu;
```

---

## Sorun Giderme

### "Cannot connect to (localdb)\mssqllocaldb" Hatası
1. LocalDB'nin çalıştığından emin olun:
   ```cmd
   sqllocaldb start mssqllocaldb
   ```

2. Visual Studio Installer'dan "SQL Server Express LocalDB" bileşeninin yüklü olduğundan emin olun

### "Database YoklamaTakipSistemi does not exist" Hatası
1. Uygulamayı bir kez çalıştırın - veritabanı otomatik oluşturulacaktır
2. Veya manuel olarak oluşturun:
   ```sql
   CREATE DATABASE YoklamaTakipSistemi;
   ```

### "Login failed for user" Hatası
- Windows Authentication kullandığınızdan emin olun
- SQL Server Authentication kullanmak istiyorsanız connection string'i değiştirin




