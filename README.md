# Eczane Otomasyonu

**C# Windows Forms** ve **Microsoft SQL Server** tabanlı, masaüstü eczane yönetim uygulamasıdır. İlaç, hasta, kategori, tedarikçi, reçete, reçete detayı ve satış kayıtlarının CRUD (Ekle / Güncelle / Sil / Listele) işlemlerini ve ana sayfa özet verilerini tek bir arayüz üzerinden yönetmek için geliştirilmiştir.

---

## Kullanılan Teknolojiler

- **Programlama Dili:** C#
- **Platform:** .NET Framework 4.7.2
- **Arayüz:** Windows Forms (WinForms) + GDI+ özel çizim (`UiTema.cs`)
- **Veritabanı:** Microsoft SQL Server
- **Veri Erişimi:** ADO.NET (`System.Data.SqlClient`)
- **Geliştirme Ortamı:** Visual Studio

---

## Proje Yapısı

```text
EczaneOtomasyonu_1/
├── EczaneOtomasyonu_1.slnx
├── README.md
└── EczaneOtomasyonu_1/
    ├── App.config
    ├── Program.cs                  # Uygulama giriş noktası (FrmAnaSayfa)
    ├── Baglanti.cs                 # Merkezi SQL Server bağlantı sınıfı
    ├── UiTema.cs                   # Ortak renk paleti, ikon, kart ve DataGridView teması
    ├── Form1.cs / .Designer.cs     # Ana Sayfa (FrmAnaSayfa) ve sol menü
    ├── FrmIlaclar.cs / .Designer.cs
    ├── FrmHastalar.cs / .Designer.cs
    ├── FrmKategoriler.cs / .Designer.cs
    ├── FrmTedarikciler.cs / .Designer.cs
    ├── FrmReceteler.cs / .Designer.cs
    ├── FrmReceteDetaylari.cs / .Designer.cs
    └── FrmSatislar.cs / .Designer.cs
```

---

## Özellikler ve Modüller

| Modül | Form / Dosya | İşlevler | Menü Bağlantısı |
| --- | --- | --- | --- |
| **Ana Sayfa (Dashboard)** | `Form1.cs` (`FrmAnaSayfa`) | Toplam ilaç sayısı, toplam hasta sayısı ve bugünkü satış tutarını SQL Server'dan canlı gösterir. Güncel Türkçe tarih, "Sistem Aktif" rozeti, *Kritik Stoktaki İlaçlar* (`Stok <= 20`) ve *Son Satışlar* tablolarını içerir. | `btnAnaSayfa_Click` ile açık alt formu kapatıp dashboard kartlarını yenileyerek geri döner |
| **İlaçlar** | `FrmIlaclar.cs` | İlaç listeleme, ekleme, güncelleme, silme ve form temizleme | `btnIlaclar_Click` |
| **Hastalar** | `FrmHastalar.cs` | Hasta listeleme, ekleme, güncelleme, silme ve form temizleme (`Ad`, `Soyad`, `TCNo`, `SigortaTuru`) | `btnHastalar_Click` |
| **Reçeteler** | `FrmReceteler.cs` | Reçete listeleme, ekleme, güncelleme, silme, tarih ve aktiflik yönetimi | `btnReceteler_Click` |
| **Tedarikçiler** | `FrmTedarikciler.cs` | Tedarikçi firma listeleme, ekleme, güncelleme, silme ve aktiflik yönetimi | `button2_Click` |
| **Satışlar** | `FrmSatislar.cs` | Satış listeleme, ekleme, güncelleme, silme, ödeme türü seçimi (`Nakit`, `Kredi Kartı`, `SGK`, `Havale/EFT`) ve tarih yönetimi | `button4_Click` |
| **Kategoriler** | `FrmKategoriler.cs` | Kategori listeleme, ekleme, güncelleme, silme ve aktiflik yönetimi | `btnkategori_Click` |
| **Reçete Detayları** | `FrmReceteDetaylari.cs` | Reçetelere bağlı ilaç kalemi, adet ve birim fiyat CRUD işlemleri | `btnReceteDetaylari_Click` |

---

## Veritabanı Yapısı

Aşağıdaki tablolar ve sütun adları proje kodlarındaki SQL sorgularından alınmıştır:

### `Hastalar` (`FrmHastalar.cs`, `Form1.cs`)
- `HastaID` *(birincil anahtar)*
- `Ad`
- `Soyad`
- `TCNo`
- `SigortaTuru`

### `Ilaclar` (`FrmIlaclar.cs`, `Form1.cs`)
- `IlacID` *(birincil anahtar)*
- `IlacAdi`
- `Fiyat`
- `Stok`

> Not: `FrmIlaclar.cs` içinde listeleme sorgusu `SELECT * FROM Ilaclar ORDER BY 1 DESC` olarak yazılmıştır; hücre seçimi (`Dgv_CellClick`) sütun adlarıyla (`IlacID`, `IlacAdi`, `Fiyat`, `Stok`) yapılır.

### `Kategoriler` (`FrmKategoriler.cs`)
- `KategoriID` *(birincil anahtar)*
- `KategoriAdi`
- `AktifMi`

### `Tedarikciler` (`FrmTedarikciler.cs`)
- `TedarikciID` *(birincil anahtar)*
- `FirmaAdi`
- `Telefon`
- `Adres`
- `AktifMi`

### `Receteler` (`FrmReceteler.cs`)
- `ReceteID` *(birincil anahtar)*
- `HastaID`
- `ReceteNo`
- `DoktorAdi`
- `Tarih`
- `AktifMi`

### `ReceteDetaylari` (`FrmReceteDetaylari.cs`)
- `DetayID` *(birincil anahtar)*
- `ReceteID`
- `IlacID`
- `Adet`
- `BirimFiyat`

### `Satislar` (`FrmSatislar.cs`, `Form1.cs`)
- `SatisID` *(birincil anahtar)*
- `ReceteID` *(opsiyonel)*
- `HastaID` *(opsiyonel)*
- `ToplamTutar`
- `OdemeTuru` (`Nakit`, `Kredi Kartı`, `SGK`, `Havale/EFT`)
- `SatisTarihi`

---

## Kurulum ve Çalıştırma Adımları

1. **Projeyi Açın**
   - `EczaneOtomasyonu_1.slnx` dosyasını Visual Studio ile açın.
   - `.NET Framework 4.7.2` geliştirici paketinin yüklü olduğundan emin olun.

2. **SQL Server Veritabanını Hazırlayın**
   - Microsoft SQL Server üzerinde **`EczaneOtomasyonu`** adlı veritabanının ve yukarıda listelenen tabloların oluşturulduğundan emin olun.

3. **Bağlantı Ayarını Kontrol Edin (`Baglanti.cs`)**
   - `EczaneOtomasyonu_1/Baglanti.cs` dosyasındaki bağlantı dizesi varsayılan olarak şu şekildedir:
     ```csharp
     @"Server=localhost;Database=EczaneOtomasyonu;Trusted_Connection=True;TrustServerCertificate=True;"
     ```
   - SQL Server örnek adınız farklıysa (ör. `.\SQLEXPRESS` veya `DESKTOP-XXXX\SQLEXPRESS`), `Server=...` kısmını kendi bilgisayarınıza göre güncelleyin.

4. **Projeyi Çalıştırın**
   - Visual Studio'da **`F5`** tuşuna basarak uygulamayı başlatın (veya **Başlat / Start** butonuna tıklayın).
   - Uygulama `Program.cs` üzerinden doğrudan `FrmAnaSayfa` ekranıyla açılır.

---

## Arayüz ve Mimari Notlar

- **Merkezi Bağlantı Katmanı (`Baglanti.cs`):**
  SQL Server bağlantı dizesi tek bir `static` sınıfta tutulur. Tüm formlar `using (SqlConnection conn = Baglanti.BaglantiGetir())` yapısıyla bağlantı açıp işlem bitince otomatik kapatır.

- **Parametreli SQL Sorguları:**
  Tüm `INSERT`, `UPDATE` ve `DELETE` işlemleri `SqlCommand.Parameters.AddWithValue(...)` ile parametreli olarak yazılmıştır. `DataGridView` satır tıklamalarında (`Dgv_CellClick`) sütun indeksi yerine sütun adları ve `Columns.Contains` / `DBNull` kontrolleri kullanılır.

- **Ortak Tema Sistemi (`UiTema.cs`):**
  Renk paleti, yuvarlatılmış kart çizimleri, vektörel ikonlar, hover efektli CRUD butonları ve yüksek kontrastlı `DataGridView` stilleri `UiTema.cs` içinde toplanmıştır. `DoubleBuffered` ayarı ile ekran titremesi azaltılmıştır.

- **Tek Pencerede Alt Form Yönlendirme (`FormAc`):**
  `Form1.cs` içindeki `FormAc(Form altForm)` metodu açık alt formu temizleyip dashboard kontrollerini gizleyerek yeni alt formu `pnlIcerik` panelinin içine gömer (`TopLevel = false`, `FormBorderStyle = FormBorderStyle.None`, `Dock = DockStyle.Fill`). `btnAnaSayfa_Click` ise açık alt formu kapatıp ana sayfa kartlarını görünür kılar ve `AnaSayfaVerileriniYukle()` ile verileri yeniden yükler.
