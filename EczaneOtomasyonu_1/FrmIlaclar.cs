using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace EczaneOtomasyonu_1
{
    public partial class FrmIlaclar : Form
    {
        private DataGridView dgv;
        private TextBox txtIlacAdi, txtFiyat, txtStok;
        private ComboBox cmbKategori, cmbTedarikci;
        private DateTimePicker dtpSonKullanmaTarihi;
        private int seciliId = 0;
        private bool seciliReceteliMi = true;

        public FrmIlaclar()
        {
            InitializeComponent();
            ArayuzuKur();
            SecenekleriYukle();
            Listele();
        }

        private void ArayuzuKur()
        {
            Text = "İlaçlar";
            UiTema.DoubleBufferAc(this);
            UiTema.AltFormBaslikKur(
                this,
                "İlaçlar Yönetimi",
                "",
                "pill", UiTema.KpiBlueAccent, UiTema.KpiBlueEnd);

            Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 196);

            pnlForm.Controls.Add(Etiket("İlaç Adı", 22, 16));
            txtIlacAdi = UiTema.AltFormTextBox(22, 38, 230);

            pnlForm.Controls.Add(Etiket("Kategori", 268, 16));
            cmbKategori = ComboOlustur(268, 38, 220);

            pnlForm.Controls.Add(Etiket("Tedarikçi", 504, 16));
            cmbTedarikci = ComboOlustur(504, 38, 226);

            pnlForm.Controls.Add(Etiket("Fiyat (TL)", 22, 78));
            txtFiyat = UiTema.AltFormTextBox(22, 100, 200);

            pnlForm.Controls.Add(Etiket("Stok Adedi", 238, 78));
            txtStok = UiTema.AltFormTextBox(238, 100, 200);

            pnlForm.Controls.Add(Etiket("Son Kullanma Tarihi", 454, 78));
            dtpSonKullanmaTarihi = new DateTimePicker
            {
                Font = new Font("Segoe UI", 9.8f),
                ForeColor = UiTema.TitleText,
                BackColor = Color.White,
                Location = new Point(454, 100),
                Size = new Size(276, 30),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddYears(1)
            };

            Button btnEkle = ButonOlustur("Ekle", 22, 144, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 132, 144, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 242, 144, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 352, 144, UiTema.BtnTemizle, (s, e) => Temizle());

            pnlForm.Controls.AddRange(new Control[]
            {
                txtIlacAdi, cmbKategori, cmbTedarikci,
                txtFiyat, txtStok, dtpSonKullanmaTarihi,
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
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();

                    DataTable dtKategori = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("sp_KategoriListele", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dtKategori);
                        }
                    }
                    if (dtKategori.Columns.Contains("KategoriAdi"))
                    {
                        dtKategori.DefaultView.Sort = "KategoriAdi ASC";
                        dtKategori = dtKategori.DefaultView.ToTable();
                    }
                    DataRow bosKategori = dtKategori.NewRow();
                    bosKategori["KategoriID"] = DBNull.Value;
                    bosKategori["KategoriAdi"] = "(Kategori Seçiniz)";
                    dtKategori.Rows.InsertAt(bosKategori, 0);
                    cmbKategori.DisplayMember = "KategoriAdi";
                    cmbKategori.ValueMember = "KategoriID";
                    cmbKategori.DataSource = dtKategori;

                    DataTable dtTedarikci = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("sp_TedarikciListele", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dtTedarikci);
                        }
                    }
                    if (dtTedarikci.Columns.Contains("FirmaAdi"))
                    {
                        dtTedarikci.DefaultView.Sort = "FirmaAdi ASC";
                        dtTedarikci = dtTedarikci.DefaultView.ToTable();
                    }
                    DataRow bosTedarikci = dtTedarikci.NewRow();
                    bosTedarikci["TedarikciID"] = DBNull.Value;
                    bosTedarikci["FirmaAdi"] = "(Tedarikçi Seçiniz)";
                    dtTedarikci.Rows.InsertAt(bosTedarikci, 0);
                    cmbTedarikci.DisplayMember = "FirmaAdi";
                    cmbTedarikci.ValueMember = "TedarikciID";
                    cmbTedarikci.DataSource = dtTedarikci;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori ve tedarikçi listeleri yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Listele()
        {
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand("sp_IlacListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Columns.Contains("IlacId"))
                        dt.DefaultView.Sort = "IlacId DESC";
                    dgv.DataSource = dt;
                }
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
            if (dgv.Columns.Contains("IlacID") && row.Cells["IlacID"].Value != null && row.Cells["IlacID"].Value != DBNull.Value)
                seciliId = Convert.ToInt32(row.Cells["IlacID"].Value);
            else
                seciliId = 0;

            txtIlacAdi.Text = dgv.Columns.Contains("IlacAdi") ? row.Cells["IlacAdi"].Value?.ToString() ?? "" : "";
            if (dgv.Columns.Contains("KategoriID"))
                ComboDegerSec(cmbKategori, row.Cells["KategoriID"].Value);
            if (dgv.Columns.Contains("TedarikciID"))
                ComboDegerSec(cmbTedarikci, row.Cells["TedarikciID"].Value);
            txtFiyat.Text = dgv.Columns.Contains("Fiyat") ? row.Cells["Fiyat"].Value?.ToString() ?? "" : "";
            txtStok.Text = dgv.Columns.Contains("StokAdedi") ? row.Cells["StokAdedi"].Value?.ToString() ?? "" : "";
            if (dgv.Columns.Contains("SonKullanmaTarihi") && row.Cells["SonKullanmaTarihi"].Value != null && row.Cells["SonKullanmaTarihi"].Value != DBNull.Value)
                dtpSonKullanmaTarihi.Value = Convert.ToDateTime(row.Cells["SonKullanmaTarihi"].Value);
            seciliReceteliMi = dgv.Columns.Contains("ReceteliMi") && row.Cells["ReceteliMi"].Value != null && row.Cells["ReceteliMi"].Value != DBNull.Value
                ? Convert.ToBoolean(row.Cells["ReceteliMi"].Value)
                : true;
        }

        private bool GirdileriDogrula(out decimal fiyat, out int stok)
        {
            fiyat = 0m;
            stok = 0;

            if (string.IsNullOrWhiteSpace(txtIlacAdi.Text))
            {
                MessageBox.Show("Lütfen ilaç adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIlacAdi.Focus();
                return false;
            }

            if (cmbKategori.SelectedValue == null || cmbKategori.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Lütfen bir kategori seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbKategori.Focus();
                return false;
            }

            if (cmbTedarikci.SelectedValue == null || cmbTedarikci.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Lütfen bir tedarikçi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbTedarikci.Focus();
                return false;
            }

            string fiyatMetin = txtFiyat.Text.Trim();
            if (!decimal.TryParse(fiyatMetin, NumberStyles.Any, CultureInfo.CurrentCulture, out fiyat) &&
                !decimal.TryParse(fiyatMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out fiyat))
            {
                MessageBox.Show("Lütfen geçerli bir fiyat giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFiyat.Focus();
                return false;
            }

            if (!int.TryParse(txtStok.Text.Trim(), out stok) || stok < 0)
            {
                MessageBox.Show("Lütfen geçerli bir stok adedi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStok.Focus();
                return false;
            }

            return true;
        }

        private void Ekle()
        {
            if (!GirdileriDogrula(out decimal fiyat, out int stok)) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_IlacEkle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IlacAdi", txtIlacAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@KategoriID", cmbKategori.SelectedValue);
                        cmd.Parameters.AddWithValue("@TedarikciID", cmbTedarikci.SelectedValue);
                        cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                        cmd.Parameters.AddWithValue("@StokAdedi", stok);
                        cmd.Parameters.AddWithValue("@ReceteliMi", true);
                        cmd.Parameters.AddWithValue("@SonKullanmaTarihi", dtpSonKullanmaTarihi.Value.Date);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("İlaç eklenirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Guncelle()
        {
            if (seciliId == 0) return;
            if (!GirdileriDogrula(out decimal fiyat, out int stok)) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_IlacGuncelle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IlacId", seciliId);
                        cmd.Parameters.AddWithValue("@IlacAdi", txtIlacAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@KategoriID", cmbKategori.SelectedValue);
                        cmd.Parameters.AddWithValue("@TedarikciID", cmbTedarikci.SelectedValue);
                        cmd.Parameters.AddWithValue("@Fiyat", fiyat);
                        cmd.Parameters.AddWithValue("@StokAdedi", stok);
                        cmd.Parameters.AddWithValue("@ReceteliMi", seciliReceteliMi);
                        cmd.Parameters.AddWithValue("@SonKullanmaTarihi", dtpSonKullanmaTarihi.Value.Date);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("İlaç güncellenirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili ilaç silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_IlacSil", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@IlacId", seciliId);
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
                        "Bu ilaç reçete detayları veya başka kayıtlarla ilişkili olduğu için silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("İlaç silinirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Temizle()
        {
            seciliId = 0;
            seciliReceteliMi = true;
            txtIlacAdi.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbTedarikci.Items.Count > 0) cmbTedarikci.SelectedIndex = 0;
            txtFiyat.Clear();
            txtStok.Clear();
            dtpSonKullanmaTarihi.Value = DateTime.Today.AddYears(1);
        }

        private void FrmIlaclar_Load(object sender, EventArgs e)
        {
        }
    }
}
