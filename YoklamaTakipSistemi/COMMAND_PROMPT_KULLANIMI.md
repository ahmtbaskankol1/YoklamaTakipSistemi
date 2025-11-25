# Windows Command Prompt ile SQL Server'a Bağlanma

## Adım 1: Command Prompt'u Açma

### Yöntem 1: Başlat Menüsünden
1. **Windows tuşu**na basın (klavyede Windows logosu)
2. **"cmd"** yazın
3. **Command Prompt** uygulamasına tıklayın
   - Veya **Enter** tuşuna basın

### Yöntem 2: Run Penceresinden
1. **Windows + R** tuşlarına basın
2. Açılan pencerede **"cmd"** yazın
3. **Enter** tuşuna basın

### Yöntem 3: Dosya Gezgini'nden
1. Herhangi bir klasörde **Shift + Sağ Tık** yapın
2. **"Open PowerShell window here"** veya **"Open command window here"** seçin
   - (Windows 11'de PowerShell açılır, ama cmd de çalışır)

### Yöntem 4: Visual Studio'dan
1. Visual Studio'da **Tools** → **Command Line** → **Developer Command Prompt** seçin

---

## Adım 2: sqlcmd Komutunu Çalıştırma

Command Prompt açıldıktan sonra şu komutu yazın:

```cmd
sqlcmd -S (localdb)\mssqllocaldb -E -d YoklamaTakipSistemi
```

### Komut Açıklaması:
- `sqlcmd` - SQL Server komut satırı aracı
- `-S (localdb)\mssqllocaldb` - Server adresi (LocalDB)
- `-E` - Windows Authentication kullan (Trusted Connection)
- `-d YoklamaTakipSistemi` - Veritabanı adı

### Başarılı Bağlantı:
Eğer bağlantı başarılı olursa, şu şekilde bir satır göreceksiniz:
```
1>
```
Bu, SQL komutlarını yazabileceğiniz anlamına gelir.

---

## Adım 3: SQL Sorguları Çalıştırma

### Örnek 1: Tüm Kullanıcıları Görmek
```sql
SELECT Id, UserName, Email, FullName, UserType FROM Users;
GO
```

### Örnek 2: Tüm Dersleri Görmek
```sql
SELECT DersKodu, DersAdi, Kredi FROM Dersler;
GO
```

### Örnek 3: Bilgisayar Mühendisliği Derslerini Görmek
```sql
SELECT d.DersKodu, d.DersAdi, d.Kredi, b.BolumAdi
FROM Dersler d
INNER JOIN Bolumler b ON d.BolumId = b.Id
WHERE b.BolumAdi = 'Bilgisayar Mühendisliği';
GO
```

### Örnek 4: Öğrenci Ders Kayıtlarını Görmek
```sql
SELECT u.FullName, u.OgrenciNo, d.DersAdi
FROM DersKayitlari dk
INNER JOIN Users u ON dk.OgrenciId = u.Id
INNER JOIN Dersler d ON dk.DersId = d.Id
WHERE u.UserType = 1;
GO
```

**ÖNEMLİ:** Her SQL sorgusundan sonra **GO** yazmanız gerekir!

---

## Adım 4: Çıkış

Komut satırından çıkmak için:
```sql
EXIT
```
veya
```sql
QUIT
```

---

## Sorun Giderme

### "sqlcmd is not recognized" Hatası

Bu hata, SQL Server komut satırı araçlarının yüklü olmadığı anlamına gelir.

**Çözüm 1: SQL Server Management Studio (SSMS) Yükleyin**
- SSMS yüklerken komut satırı araçları da yüklenir
- [SSMS İndir](https://aka.ms/ssmsfullsetup)

**Çözüm 2: SQL Server Command Line Utilities Yükleyin**
- [Microsoft SQL Server Command Line Utilities](https://docs.microsoft.com/en-us/sql/tools/sqlcmd-utility) indirin

**Çözüm 3: Visual Studio Installer'dan Yükleyin**
1. Visual Studio Installer'ı açın
2. **Modify** butonuna tıklayın
3. **Individual components** sekmesine gidin
4. **SQL Server Command Line Utilities** arayın ve işaretleyin
5. **Modify** butonuna tıklayın

### "Cannot connect to (localdb)\mssqllocaldb" Hatası

LocalDB'nin çalışmadığı anlamına gelir. Şu komutları çalıştırın:

```cmd
sqllocaldb info
sqllocaldb start mssqllocaldb
```

Sonra tekrar bağlanmayı deneyin:
```cmd
sqlcmd -S (localdb)\mssqllocaldb -E -d YoklamaTakipSistemi
```

### "Database YoklamaTakipSistemi does not exist" Hatası

Veritabanı henüz oluşturulmamış. Önce uygulamayı çalıştırın, veritabanı otomatik oluşturulacaktır.

---

## Alternatif: PowerShell Kullanma

Windows PowerShell'de de aynı komutlar çalışır:

1. **Windows + X** tuşlarına basın
2. **Windows PowerShell** veya **Terminal** seçin
3. Aynı komutları yazın:
```powershell
sqlcmd -S (localdb)\mssqllocaldb -E -d YoklamaTakipSistemi
```

---

## Daha Kolay Yöntem: SSMS Kullanın

Command Prompt yerine **SQL Server Management Studio (SSMS)** kullanmak çok daha kolaydır:
- Grafik arayüz
- Tabloları görsel olarak görebilirsiniz
- Sorgu editörü daha kullanışlı
- Verileri düzenleyebilirsiniz

[SSMS İndir ve Yükle](https://aka.ms/ssmsfullsetup)




