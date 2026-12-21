using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.Globalization;
namespace EczaneOtomasyonu_1
{
    public partial class FrmAnaSayfa : Form
    {
        private Button _aktifMenuButonu;
        private List<Control> _anaSayfaKontrolleri;
        private Form _acikAltForm;
        private DataGridView _dgvKritikStok;
        private DataGridView _dgvSonSatislar;

        public FrmAnaSayfa()
        {
            InitializeComponent();
            TemaUygula();
            AnaSayfaVerileriniYukle();
        }

        private void TemaUygula()
        {
            BackColor = UiTema.PageBg;
            pnlMenu.BackColor = UiTema.SidebarBg;
            pnlIcerik.BackColor = UiTema.PageBg;
            pnlIcerik.ForeColor = UiTema.BodyText;
            UiTema.DoubleBufferAc(this);
            UiTema.DoubleBufferAc(pnlMenu);
            UiTema.DoubleBufferAc(pnlIcerik);

            // Sol menü logo alanı (vektörel artı + havan simgesi)
            lblBaslik.Text = "";
            lblBaslik.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                UiTema.YumusakCizimAyarla(g);
                g.Clear(UiTema.SidebarBg);
                UiTema.LogoCiz(g, 20, 23, 44);
                using (Font f = new Font("Segoe UI", 12.5f, FontStyle.Bold))
                using (SolidBrush b = new SolidBrush(Color.White))
                {
                    g.DrawString("Eczane", f, b, 74f, 22f);
                    g.DrawString("Otomasyonu", f, b, 74f, 43f);
                }
            };

            // Sol menü buton stilleri
            _aktifMenuButonu = btnAnaSayfa;
            MenuButonunuBagla(btnAnaSayfa, "Ana Sayfa", "home");
            MenuButonunuBagla(btnIlaclar, "İlaçlar", "pill");
            MenuButonunuBagla(btnHastalar, "Hastalar", "user");
            MenuButonunuBagla(btnReceteler, "Reçeteler", "receipt");
            MenuButonunuBagla(btnTedarikciler, "Tedarikçiler", "truck");
            MenuButonunuBagla(btnSatislar, "Satışlar", "cart");
            MenuButonunuBagla(btnkategori, "Kategoriler", "grid");
            MenuButonunuBagla(btnReceteDetaylari, "Reçete Detayları", "file");

            // Üst başlık sağ taraf: Tarih ve Sistem Aktif rozeti
            Panel pnlTarih = new Panel
            {
                Location = new Point(718, 22),
                Size = new Size(248, 34),
                BackColor = UiTema.PageBg
            };
            UiTema.DoubleBufferAc(pnlTarih);
            pnlTarih.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                UiTema.YumusakCizimAyarla(g);
                UiTema.IkonCiz(g, "calendar", 4f, 9f, 16f, UiTema.MutedText);
                string tarih = DateTime.Now.ToString("dd MMMM yyyy, dddd", new CultureInfo("tr-TR"));
                using (Font f = new Font("Segoe UI", 9.5f, FontStyle.Regular))
                using (SolidBrush b = new SolidBrush(UiTema.BodyText))
                {
                    StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near };
                    g.DrawString(tarih, f, b, new RectangleF(26f, 0f, pnlTarih.Width - 28f, pnlTarih.Height), sf);
                }
            };
            pnlIcerik.Controls.Add(pnlTarih);

            Panel pnlDurum = new Panel
            {
                Location = new Point(974, 21),
                Size = new Size(129, 34),
                BackColor = UiTema.PageBg
            };
            UiTema.DoubleBufferAc(pnlDurum);
            pnlDurum.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                UiTema.YumusakCizimAyarla(g);
                RectangleF pill = new RectangleF(1f, 2f, pnlDurum.Width - 3f, pnlDurum.Height - 5f);
                using (GraphicsPath path = UiTema.YuvarlakDikdortgen(pill, 15f))
                {
                    using (SolidBrush bg = new SolidBrush(UiTema.ActiveBadgeBg))
                        g.FillPath(bg, path);
                    using (Pen pen = new Pen(UiTema.ActiveBadgeBorder, 1f))
                        g.DrawPath(pen, path);
                }
                using (SolidBrush dot = new SolidBrush(UiTema.ActiveBadgeDot))
                    g.FillEllipse(dot, 14f, 11f, 11f, 11f);
                using (Font f = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                using (SolidBrush tb = new SolidBrush(UiTema.ActiveBadgeText))
                {
                    StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near };
                    g.DrawString("Sistem Aktif", f, tb, new RectangleF(32f, 0f, pnlDurum.Width - 36f, pnlDurum.Height - 1f), sf);
                }
            };
            pnlIcerik.Controls.Add(pnlDurum);

            // 3 KPI kartı
            UiTema.KpiKartUygula(pnlIlacKart, UiTema.KpiBlueStart, UiTema.KpiBlueEnd, UiTema.KpiBlueBorder, UiTema.KpiBlueIconBg, "ilac");
            UiTema.KpiKartUygula(pnlHastaKart, UiTema.KpiTealStart, UiTema.KpiTealEnd, UiTema.KpiTealBorder, UiTema.KpiTealIconBg, "hasta");
            UiTema.KpiKartUygula(pnlSatisKart, UiTema.KpiGreenStart, UiTema.KpiGreenEnd, UiTema.KpiGreenBorder, UiTema.KpiGreenIconBg, "satis");

            // Alt özet kartları
            Panel pnlKritikStok = OzetKartOlustur(
                28, 244, 1075, 200,
                "Kritik Stoktaki İlaçlar", "warning", UiTema.WarningAccent,
                out _dgvKritikStok,
                () =>
                {
                    AktifButonuAyarla(btnIlaclar);
                    FormAc(new FrmIlaclar());
                });
            pnlIcerik.Controls.Add(pnlKritikStok);

            Panel pnlSonSatislar = OzetKartOlustur(
                28, 462, 1075, 202,
                "Son Satışlar", "cart", UiTema.LinkBlue,
                out _dgvSonSatislar,
                () =>
                {
                    AktifButonuAyarla(btnSatislar);
                    FormAc(new FrmSatislar());
                });
            pnlIcerik.Controls.Add(pnlSonSatislar);

            _anaSayfaKontrolleri = pnlIcerik.Controls.Cast<Control>().ToList();
        }

        private void AktifButonuAyarla(Button btn)
        {
            _aktifMenuButonu = btn;
            pnlMenu.Invalidate(true);
        }

        private void MenuButonunuBagla(Button btn, string text, string ikonTipi)
        {
            UiTema.MenuButonuStille(btn, text, ikonTipi, () => _aktifMenuButonu == btn);
            btn.Click += (s, e) => AktifButonuAyarla(btn);
        }

        private Panel OzetKartOlustur(int x, int y, int width, int height, string baslik, string ikonTipi, Color ikonRenk, out DataGridView dgv, Action tumunuGor)
        {
            Panel pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = UiTema.PageBg
            };
            UiTema.DoubleBufferAc(pnl);
            pnl.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                UiTema.KartCiz(g, pnl.Width, pnl.Height, UiTema.CardBg, UiTema.CardBg, UiTema.CardBorder, 12f);

                UiTema.IkonCiz(g, ikonTipi, 22f, 16f, 22f, ikonRenk);
                using (Font titleFont = new Font("Segoe UI", 12.5f, FontStyle.Bold))
                using (SolidBrush tb = new SolidBrush(UiTema.TitleText))
                {
                    g.DrawString(baslik, titleFont, tb, 52f, 15f);
                }
            };

            Label lblTumunuGor = new Label
            {
                Text = "Tümünü Gör  ›",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = UiTema.LinkBlue,
                BackColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight,
                Cursor = Cursors.Hand,
                Location = new Point(width - 150, 14),
                Size = new Size(126, 26)
            };
            lblTumunuGor.Click += (s, e) => tumunuGor?.Invoke();
            pnl.Controls.Add(lblTumunuGor);

            dgv = new DataGridView
            {
                Location = new Point(18, 52),
                Size = new Size(width - 36, height - 70)
            };
            UiTema.GridStille(dgv);
            pnl.Controls.Add(dgv);

            return pnl;
        }
        private void AnaSayfaVerileriniYukle()
        {
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();

                    // 1. Toplam İlaç
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Ilaclar", conn))
                    {
                        lblIlacBaslik.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 2. Toplam Hasta
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Hastalar", conn))
                    {
                        lblHastaBaslik.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 3. Bugünkü Satış
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ISNULL(SUM(ToplamTutar), 0) FROM Satislar WHERE CAST(SatisTarihi AS DATE) = CAST(GETDATE() AS DATE)", conn))
                    {
                        decimal bugunSatis = Convert.ToDecimal(cmd.ExecuteScalar());
                        lblSatisBaslik.Text = bugunSatis.ToString("N2") + " TL";
                    }

                    // 4. Kritik Stoktaki İlaçlar
                    if (_dgvKritikStok != null)
                    {
                        try
                        {
                            using (SqlDataAdapter da = new SqlDataAdapter(
                                "SELECT TOP 5 IlacAdi AS [İlaç Adı], Fiyat AS [Fiyat (TL)], Stok AS [Mevcut Stok] FROM Ilaclar WHERE Stok <= 20 ORDER BY Stok ASC", conn))
                            {
                                DataTable dt = new DataTable();
                                da.Fill(dt);
                                _dgvKritikStok.DataSource = dt;
                            }
                        }
                        catch
                        {
                            _dgvKritikStok.DataSource = null;
                        }
                    }

                    // 5. Son Satışlar
                    if (_dgvSonSatislar != null)
                    {
                        try
                        {
                            using (SqlDataAdapter da = new SqlDataAdapter(
                                "SELECT TOP 5 s.SatisTarihi AS [Tarih / Saat], ISNULL(h.Ad + ' ' + h.Soyad, '-') AS [Hasta], s.OdemeTuru AS [Ödeme Türü], s.ToplamTutar AS [Tutar (TL)] FROM Satislar s LEFT JOIN Hastalar h ON s.HastaID = h.HastaID ORDER BY s.SatisID DESC", conn))
                            {
                                DataTable dt = new DataTable();
                                da.Fill(dt);
                                _dgvSonSatislar.DataSource = dt;
                            }
                        }
                        catch
                        {
                            _dgvSonSatislar.DataSource = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormAc(Form altForm)
        {
            if (_acikAltForm != null)
            {
                pnlIcerik.Controls.Remove(_acikAltForm);
                _acikAltForm.Close();
                _acikAltForm.Dispose();
                _acikAltForm = null;
            }

            if (_anaSayfaKontrolleri != null)
            {
                foreach (Control ctrl in _anaSayfaKontrolleri)
                {
                    ctrl.Visible = false;
                }
            }

            _acikAltForm = altForm;
            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(altForm);
            altForm.Show();
        }
        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            if (_acikAltForm != null)
            {
                pnlIcerik.Controls.Remove(_acikAltForm);
                _acikAltForm.Close();
                _acikAltForm.Dispose();
                _acikAltForm = null;
            }

            if (_anaSayfaKontrolleri != null)
            {
                foreach (Control ctrl in _anaSayfaKontrolleri)
                {
                    ctrl.Visible = true;
                }
            }

            AktifButonuAyarla(btnAnaSayfa);
            AnaSayfaVerileriniYukle();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormAc(new FrmTedarikciler());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormAc(new FrmSatislar());
        }

        private void btnkategori_Click(object sender, EventArgs e)
        {
            FormAc(new FrmKategoriler());
        }

        private void pnlIcerik_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlHastaKart_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlSatisKart_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblSayfaBaslik_Click(object sender, EventArgs e)
        {

        }

        private void btnReceteler_Click(object sender, EventArgs e)
        {
            FormAc(new FrmReceteler());
        }

        private void btnReceteDetaylari_Click(object sender, EventArgs e)
        {
            FormAc(new FrmReceteDetaylari());
        }

        private void btnHastalar_Click(object sender, EventArgs e)
        {
            FormAc(new FrmHastalar());
        }

        private void btnIlaclar_Click(object sender, EventArgs e)
        {
            FormAc(new FrmIlaclar());
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lblHastaBaslik_Click(object sender, EventArgs e)
        {

        }

        private void lblIlacSayisi_Click(object sender, EventArgs e)
        {

        }

        private void lblSatisBaslik_Click(object sender, EventArgs e)
        {

        }
    }
}
