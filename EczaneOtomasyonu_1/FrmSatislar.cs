using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace EczaneOtomasyonu_1
{
    public partial class FrmSatislar : Form
    {
        private DataGridView dgv;
        private ComboBox cmbHasta, cmbRecete, cmbIlac, cmbOdemeTuru;
        private NumericUpDown numAdet;
        private TextBox txtBirimFiyat, txtToplamTutar;
        private DateTimePicker dtpSatisTarihi;
        private int seciliId = 0;
        private decimal _birimFiyat = 0m;
        private bool _yukleniyor = false;

        public FrmSatislar()
        {
            InitializeComponent();
            ArayuzuKur();
            SecenekleriYukle();
            Listele();
        }

        private void ArayuzuKur()
        {
            Text = "Satışlar";
            UiTema.DoubleBufferAc(this);
            UiTema.AltFormBaslikKur(
                this,
                "Satışlar Yönetimi",
                "",
                "cart", UiTema.KpiGreenAccent, UiTema.KpiGreenEnd);

            Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 196);

            pnlForm.Controls.Add(Etiket("Hasta", 22, 16));
            cmbHasta = ComboOlustur(22, 38, 200);

            pnlForm.Controls.Add(Etiket("Reçete", 236, 16));
            cmbRecete = ComboOlustur(236, 38, 175);

            pnlForm.Controls.Add(Etiket("Ödeme Türü", 425, 16));
            cmbOdemeTuru = ComboOlustur(425, 38, 135);
            cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "SGK", "Havale/EFT" });
            cmbOdemeTuru.SelectedIndex = 0;

            pnlForm.Controls.Add(Etiket("Satış Tarihi", 574, 16));
            dtpSatisTarihi = new DateTimePicker
            {
                Font = new Font("Segoe UI", 9.8f),
                ForeColor = UiTema.TitleText,
                BackColor = Color.White,
                Location = new Point(574, 38),
                Size = new Size(160, 30),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };

            pnlForm.Controls.Add(Etiket("İlaç", 22, 78));
            cmbIlac = ComboOlustur(22, 100, 260);
            cmbIlac.SelectedIndexChanged += CmbIlac_SelectedIndexChanged;

            pnlForm.Controls.Add(Etiket("Adet", 296, 78));
            numAdet = new NumericUpDown
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = UiTema.TitleText,
                BackColor = Color.FromArgb(248, 250, 252),
                Location = new Point(296, 100),
                Size = new Size(90, 30),
                Minimum = 1,
                Maximum = 10000,
                Value = 1
            };
            numAdet.ValueChanged += NumAdet_ValueChanged;

            pnlForm.Controls.Add(Etiket("Birim Fiyat (TL)", 400, 78));
            txtBirimFiyat = UiTema.AltFormTextBox(400, 100, 145);
            txtBirimFiyat.ReadOnly = true;
            txtBirimFiyat.BackColor = Color.FromArgb(241, 245, 249);
            txtBirimFiyat.Text = "0,00";

            pnlForm.Controls.Add(Etiket("Toplam Tutar (TL)", 559, 78));
            txtToplamTutar = UiTema.AltFormTextBox(559, 100, 175);

            Button btnEkle = ButonOlustur("Ekle", 22, 144, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 132, 144, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 242, 144, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 352, 144, UiTema.BtnTemizle, (s, e) => Temizle());

            pnlForm.Controls.AddRange(new Control[]
            {
                cmbHasta, cmbRecete, cmbOdemeTuru, dtpSatisTarihi,
                cmbIlac, numAdet, txtBirimFiyat, txtToplamTutar,
                btnEkle, btnGuncelle, btnSil, btnTemizle
            });

            dgv = new DataGridView();
            dgv.CellClick += Dgv_CellClick;
            Panel pnlGrid = UiTema.AltFormGridKartiOlustur(this, dgv, 300);

            Controls.AddRange(new Control[] { pnlForm, pnlGrid });
        }

        private Label Etiket(string text, int x, int y) => UiTema.AltFormEtiket(text, x, y);

        private ComboBox ComboOlustur(int x, int y, int width)
        {
            return new ComboBox
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = UiTema.TitleText,
                BackColor = Color.FromArgb(248, 250, 252),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(x, y),
                Size = new Size(width, 30)
            };
        }

        private Button ButonOlustur(string text, int x, int y, Color renk, EventHandler tiklama) =>
            UiTema.YuvarlakButonOlustur(text, x, y, 100, 36, renk, tiklama);

        private void SecenekleriYukle()
        {
            _yukleniyor = true;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();

                    DataTable dtHasta = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT HastaID, (Ad + ' ' + Soyad) AS AdSoyad FROM Hastalar ORDER BY Ad, Soyad", conn))
                    {
                        da.Fill(dtHasta);
                    }
                    DataRow bosHasta = dtHasta.NewRow();
                    bosHasta["HastaID"] = DBNull.Value;
                    bosHasta["AdSoyad"] = "(Hasta Seçiniz)";
                    dtHasta.Rows.InsertAt(bosHasta, 0);
                    cmbHasta.DisplayMember = "AdSoyad";
                    cmbHasta.ValueMember = "HastaID";
                    cmbHasta.DataSource = dtHasta;

                    DataTable dtRecete = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT ReceteId AS ReceteID, ReceteNo FROM Receteler ORDER BY ReceteId DESC", conn))
                    {
                        da.Fill(dtRecete);
                    }
                    DataRow bosRecete = dtRecete.NewRow();
                    bosRecete["ReceteID"] = DBNull.Value;
                    bosRecete["ReceteNo"] = "(Reçetesiz)";
                    dtRecete.Rows.InsertAt(bosRecete, 0);
                    cmbRecete.DisplayMember = "ReceteNo";
                    cmbRecete.ValueMember = "ReceteID";
                    cmbRecete.DataSource = dtRecete;

                    DataTable dtIlac = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT IlacId AS IlacID, IlacAdi FROM Ilaclar ORDER BY IlacAdi", conn))
                    {
                        da.Fill(dtIlac);
                    }
                    DataRow bosIlac = dtIlac.NewRow();
                    bosIlac["IlacID"] = DBNull.Value;
                    bosIlac["IlacAdi"] = "(İlaç Seçiniz)";
                    dtIlac.Rows.InsertAt(bosIlac, 0);
                    cmbIlac.DisplayMember = "IlacAdi";
                    cmbIlac.ValueMember = "IlacID";
                    cmbIlac.DataSource = dtIlac;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void CmbIlac_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;

            if (cmbIlac.SelectedValue == null || cmbIlac.SelectedValue == DBNull.Value)
            {
                _birimFiyat = 0m;
                txtBirimFiyat.Text = "0,00";
                return;
            }

            if (!int.TryParse(cmbIlac.SelectedValue.ToString(), out int ilacId)) return;

            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Fiyat FROM Ilaclar WHERE IlacID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", ilacId);
                        object sonuc = cmd.ExecuteScalar();
                        _birimFiyat = (sonuc != null && sonuc != DBNull.Value) ? Convert.ToDecimal(sonuc) : 0m;
                    }
                }
                txtBirimFiyat.Text = _birimFiyat.ToString("N2");
                TutarHesapla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlaç fiyatı alınırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NumAdet_ValueChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            if (cmbIlac.SelectedValue != null && cmbIlac.SelectedValue != DBNull.Value)
            {
                TutarHesapla();
            }
        }

        private void TutarHesapla()
        {
            decimal toplam = _birimFiyat * numAdet.Value;
            txtToplamTutar.Text = toplam.ToString("N2");
        }

        private void Listele()
        {
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT SatisID, ReceteID, HastaID, ToplamTutar, OdemeTuru, SatisTarihi FROM Satislar ORDER BY SatisID DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void ComboDegerSec(ComboBox cmb, object deger)
        {
            if (cmb.Items.Count == 0) return;
            if (deger == null || deger == DBNull.Value)
            {
                cmb.SelectedIndex = 0;
                return;
            }

            try
            {
                cmb.SelectedValue = deger;
                if (cmb.SelectedIndex < 0) cmb.SelectedIndex = 0;
            }
            catch
            {
                cmb.SelectedIndex = 0;
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgv.Rows[e.RowIndex];

            if (dgv.Columns.Contains("SatisID") && row.Cells["SatisID"].Value != null && row.Cells["SatisID"].Value != DBNull.Value)
                seciliId = Convert.ToInt32(row.Cells["SatisID"].Value);
            else
                seciliId = 0;

            _yukleniyor = true;
            try
            {
                if (dgv.Columns.Contains("ReceteID"))
                    ComboDegerSec(cmbRecete, row.Cells["ReceteID"].Value);

                if (dgv.Columns.Contains("HastaID"))
                    ComboDegerSec(cmbHasta, row.Cells["HastaID"].Value);

                txtToplamTutar.Text = dgv.Columns.Contains("ToplamTutar") ? row.Cells["ToplamTutar"].Value?.ToString() ?? "" : "";

                if (dgv.Columns.Contains("OdemeTuru") && row.Cells["OdemeTuru"].Value != null && row.Cells["OdemeTuru"].Value != DBNull.Value)
                {
                    string odeme = row.Cells["OdemeTuru"].Value.ToString();
                    int idx = cmbOdemeTuru.Items.IndexOf(odeme);
                    if (idx >= 0) cmbOdemeTuru.SelectedIndex = idx;
                }

                if (dgv.Columns.Contains("SatisTarihi") && row.Cells["SatisTarihi"].Value != null && row.Cells["SatisTarihi"].Value != DBNull.Value)
                    dtpSatisTarihi.Value = Convert.ToDateTime(row.Cells["SatisTarihi"].Value);
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private object ComboOpsiyonelDeger(ComboBox cmb)
        {
            if (cmb.SelectedValue == null || cmb.SelectedValue == DBNull.Value)
                return DBNull.Value;
            return cmb.SelectedValue;
        }

        private bool TutarOku(out decimal tutar)
        {
            string ham = txtToplamTutar.Text.Trim();
            if (decimal.TryParse(ham, NumberStyles.Any, CultureInfo.CurrentCulture, out tutar))
                return true;
            if (decimal.TryParse(ham, NumberStyles.Any, CultureInfo.InvariantCulture, out tutar))
                return true;
            MessageBox.Show("Lütfen geçerli bir toplam tutar giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void Ekle()
        {
            if (cmbHasta.SelectedValue == null || cmbHasta.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Lütfen bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbHasta.Focus();
                return;
            }
            if (!TutarOku(out decimal tutar)) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Satislar (ReceteID, HastaID, ToplamTutar, OdemeTuru, SatisTarihi) VALUES (@recete, @hasta, @tutar, @odeme, @tarih)", conn))
                    {
                        cmd.Parameters.AddWithValue("@recete", ComboOpsiyonelDeger(cmbRecete));
                        cmd.Parameters.AddWithValue("@hasta", cmbHasta.SelectedValue);
                        cmd.Parameters.AddWithValue("@tutar", tutar);
                        cmd.Parameters.AddWithValue("@odeme", cmbOdemeTuru.SelectedItem?.ToString() ?? "Nakit");
                        cmd.Parameters.AddWithValue("@tarih", dtpSatisTarihi.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Satış eklenirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Guncelle()
        {
            if (seciliId == 0) return;
            if (cmbHasta.SelectedValue == null || cmbHasta.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Lütfen bir hasta seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbHasta.Focus();
                return;
            }
            if (!TutarOku(out decimal tutar)) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Satislar SET ReceteID=@recete, HastaID=@hasta, ToplamTutar=@tutar, OdemeTuru=@odeme, SatisTarihi=@tarih WHERE SatisID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@recete", ComboOpsiyonelDeger(cmbRecete));
                        cmd.Parameters.AddWithValue("@hasta", cmbHasta.SelectedValue);
                        cmd.Parameters.AddWithValue("@tutar", tutar);
                        cmd.Parameters.AddWithValue("@odeme", cmbOdemeTuru.SelectedItem?.ToString() ?? "Nakit");
                        cmd.Parameters.AddWithValue("@tarih", dtpSatisTarihi.Value);
                        cmd.Parameters.AddWithValue("@id", seciliId);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Satış güncellenirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili satış silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Satislar WHERE SatisID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliId);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Bu satış kaydı başka bir tabloyla ilişkili olduğu için silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Satış silinirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Temizle()
        {
            _yukleniyor = true;
            try
            {
                seciliId = 0;
                _birimFiyat = 0m;
                if (cmbHasta.Items.Count > 0) cmbHasta.SelectedIndex = 0;
                if (cmbRecete.Items.Count > 0) cmbRecete.SelectedIndex = 0;
                if (cmbIlac.Items.Count > 0) cmbIlac.SelectedIndex = 0;
                numAdet.Value = 1;
                txtBirimFiyat.Text = "0,00";
                txtToplamTutar.Clear();
                cmbOdemeTuru.SelectedIndex = 0;
                dtpSatisTarihi.Value = DateTime.Now;
            }
            finally
            {
                _yukleniyor = false;
            }
        }
    }
}
