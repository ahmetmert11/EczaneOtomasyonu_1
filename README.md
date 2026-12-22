Eczane Otomasyonu

C# Windows Forms ve Microsoft SQL Server kullanarak gelistirdigim masaustu eczane yonetim uygulamasidir. Ilac, hasta, kategori, tedarikci, recete, recete detayi ve satis kayitlarinin ekleme, guncelleme, silme ve listeleme islemlerini tek bir arayuz uzerinden yonetmek icin hazirlanmistir.

Kullanilan Teknolojiler

- Programlama dili C# 
- Veritabani olarak Microsoft SQL Server 
- Gelistirme ortami olarak Visual Studio.

Veritabani ve SQL Server Kismi

- Projenin veritabani Microsoft SQL Server uzerinde EczaneOtomasyonu adiyla olusturuldu.
- Tum tablolari, iliskileri, sakli yordamlari, indeksleri ve ornek verileri iceren betik veritabani.sql dosyasindadir.
- Diyagramları  gosteren sema diyagram.png dosyasindadir.
- Hastalar tablosunda HastaID, Ad, Soyad, TCNo ve SigortaTuru sutunlari yer alir.
- Ilaclar tablosunda IlacID, IlacAdi, Fiyat ve Stok sutunlari bulunur.
- Kategoriler tablosunda KategoriID, KategoriAdi ve AktifMi sutunlari tutulur.
- Tedarikciler tablosunda TedarikciID, FirmaAdi, Telefon, Adres ve AktifMi alanlari vardir.
- Receteler tablosunda ReceteID, HastaID, ReceteNo, DoktorAdi, Tarih ve AktifMi bilgileri saklanir.
- ReceteDetaylari tablosunda DetayID, ReceteID, IlacID, Adet ve BirimFiyat sutunlari yer alir.
- Satislar tablosunda SatisID, ReceteID, HastaID, ToplamTutar, OdemeTuru ve SatisTarihi bilgileri tutulur.

Veritabanini C# Tarafina Baglama

- SQL Server baglantisini her formda ayri ayri yazmak yerine Baglanti.cs adinda merkezi bir sinif olusturuldu.
- Tum formlarda veritabanina erisirken Baglanti.BaglantiGetir metodu using blogu icinde cagrilarak SqlConnection nesnesi acilir.
- Islem bittiginde baglantinin otomatik kapanmasi saglanir.

Tuslara CRUD Islemlerini Baglama

- Her modul formunda bulunan Ekle, Guncelle, Sil, Listele ve Temizle butonlarinin Click olaylarina dogrudan SQL Server islemleri baglanmistir.
- Listeleme islemi icin Listele metodu yazildi. Form acildiginda ve her degisiklikten sonra SqlDataAdapter ile DataTable doldurulur ve DataGridView tablosunun DataSource ozelligine atanir.
- Ekleme butonuna basildiginda giris kutularindaki veriler okunur, SqlCommand ile INSERT sorgusu hazirlanir ve Parameters.AddWithValue ile parametreli sekilde veritabanina gonderilir.
- ExecuteNonQuery ile kayit tamamlandiktan sonra liste yenilenir ve kullaniciya bilgi mesaji gosterilir.
- Tabloda bir satira tiklandiginda calisan CellClick olayinda sutun numarasi yerine sutun adlari kullanilarak secilen kaydin bilgileri ustteki giris kutularina aktarilir.
- Bos deger ihtimaline karsi DBNull kontrolleri eklenmistir ve secilen kaydin birincil anahtar ID degeri bir degiskende tutulur.
- Guncelleme butonuna basildiginda secili ID degeri ve yeni bilgiler SqlCommand ile UPDATE sorgusuna parametre olarak verilir, degisiklik kaydedildikten sonra tablo yenilenir.
- Silme butonuna basildiginda secili ID degeri DELETE sorgusuna parametre olarak gonderilir ve kayit silindikten sonra liste guncellenir.
- Temizle butonuna basildiginda tum metin kutulari ve secili ID degiskeni sifirlanarak form yeni kayit girisine hazir hale getirilir.

Arayuz ve Form Yapisi

- Uygulama Program.cs uzerinden dogrudan ana sayfa olan Form1.cs ile acilir.
- Her islem icin yeni pencere acmak yerine sol menuden secilen alt form ana sayfadaki pnlIcerik panelinin icine yerlestirilir.
- Form1.cs icindeki FormAc metodu onceki acik formu temizleyip yeni formu TopLevel false, FormBorderStyle None ve Dock Fill ayarlariyla panelde gosterir.
- Ana Sayfa butonuna basildiginda alt form kapatilir ve ozet kartlar SQL Server uzerinden yeniden yuklenir.
- Renk paleti, kart cizimleri, buton stilleri ve DataGridView tablo gorunumleri ortak UiTema.cs sinifi icinde toplanmistir.
- Ekran titremesini azaltmak icin DoubleBuffered ayari uygulanmistir.
- Form1.cs toplam ilac sayisini, toplam hasta sayisini, bugunku satis tutarini, kritik stoktaki ilaclari ve son satislari gosterir.
- FrmIlaclar.cs, FrmHastalar.cs, FrmKategoriler.cs, FrmTedarikciler.cs, FrmReceteler.cs, FrmReceteDetaylari.cs ve FrmSatislar.cs formlari kendi tablolarina ait tum ekleme, guncelleme, silme ve listeleme islemlerini yurutur.

Kurulum ve Calistirma

- SQL Server Management Studio acilarak depodaki veritabani.sql dosyasi calistirilir ve EczaneOtomasyonu veritabani tum tablolari ile olusturulur.
- Baglanti.cs dosyasindaki Server bolumu kendi bilgisayardaki SQL Server adina gore kontrol edilir.
- EczaneOtomasyonu_1.slnx dosyasi Visual Studio ile acilip F5 tusuna basilarak uygulama baslatilir.
