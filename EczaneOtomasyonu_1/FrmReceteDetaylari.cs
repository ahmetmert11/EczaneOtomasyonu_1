using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EczaneOtomasyonu_1
{
    public partial class FrmReceteDetaylari : Form
    {
        private DataGridView dgv;
        private TextBox txtReceteId, txtIlacId, txtAdet, txtBirimFiyat;
        private Label lblMevcutStok;
        private int seciliId = 0;

        public FrmReceteDetaylari()
        {
            InitializeComponent();
            ArayuzuKur();
            Listele();
        }

        private void ArayuzuKur()
        {
            Text = "Reçete Detayları";
            UiTema.DoubleBufferAc(this);
            UiTema.AltFormBaslikKur(
                this,
                "Reçete Detayları Yönetimi",
                "",
                "file", UiTema.KpiBlueAccent, UiTema.KpiBlueEnd);

            Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 146);

            pnlForm.Controls.Add(Etiket("Reçete ID", 22, 18));
            txtReceteId = UiTema.AltFormTextBox(22, 42, 155);

            pnlForm.Controls.Add(Etiket("İlaç ID", 195, 18));
            txtIlacId = UiTema.AltFormTextBox(195, 42, 155);
            txtIlacId.Leave += (s, e) => IlacBilgisiniGuncelle(fiyatGuncelle: true);

            pnlForm.Controls.Add(Etiket("Adet", 368, 18));
            txtAdet = UiTema.AltFormTextBox(368, 42, 155);

            pnlForm.Controls.Add(Etiket("Birim Fiyat (TL)", 541, 18));
            txtBirimFiyat = UiTema.AltFormTextBox(541, 42, 185);

            Button btnEkle = ButonOlustur("Ekle", 22, 90, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 132, 90, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 242, 90, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 352, 90, UiTema.BtnTemizle, (s, e) => Temizle());
            Button btnYenile = UiTema.YuvarlakButonOlustur("Yenile", 462, 90, 96, 36, UiTema.LinkBlue, (s, e) => Yenile());

            lblMevcutStok = new Label
            {
                Text = "Mevcut Stok: -",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = UiTema.MutedText,
                BackColor = Color.White,
                Location = new Point(570, 90),
                Size = new Size(156, 36),
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlForm.Controls.AddRange(new Control[] { txtReceteId, txtIlacId, txtAdet, txtBirimFiyat, btnEkle, btnGuncelle, btnSil, btnTemizle, btnYenile, lblMevcutStok });

            dgv = new DataGridView();
            dgv.CellClick += Dgv_CellClick;
            Panel pnlGrid = UiTema.AltFormGridKartiOlustur(this, dgv, 250);

            Controls.AddRange(new Control[] { pnlForm, pnlGrid });
        }

        private Label Etiket(string text, int x, int y) => UiTema.AltFormEtiket(text, x, y);

        private Button ButonOlustur(string text, int x, int y, Color renk, EventHandler tiklama) =>
            UiTema.YuvarlakButonOlustur(text, x, y, 100, 36, renk, tiklama);

        private void Listele()
        {
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand("sp_ReceteDetayListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Columns.Contains("DetayID"))
                        dt.DefaultView.Sort = "DetayID DESC";
                    dgv.DataSource = dt;
                }
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgv.Rows[e.RowIndex];
            if (dgv.Columns.Contains("DetayID") && row.Cells["DetayID"].Value != null && row.Cells["DetayID"].Value != DBNull.Value)
                seciliId = Convert.ToInt32(row.Cells["DetayID"].Value);
            else
                seciliId = 0;

            txtReceteId.Text = dgv.Columns.Contains("ReceteID") ? row.Cells["ReceteID"].Value?.ToString() ?? "" : "";
            txtIlacId.Text = dgv.Columns.Contains("IlacID") ? row.Cells["IlacID"].Value?.ToString() ?? "" : "";
            txtAdet.Text = dgv.Columns.Contains("Adet") ? row.Cells["Adet"].Value?.ToString() ?? "" : "";
            txtBirimFiyat.Text = dgv.Columns.Contains("BirimFiyat") ? row.Cells["BirimFiyat"].Value?.ToString() ?? "" : "";
            IlacBilgisiniGuncelle(fiyatGuncelle: true);
        }

        private void IlacBilgiGetir(int ilacId, out int? stok, out decimal? fiyat)
        {
            stok = null;
            fiyat = null;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand("sp_IlacListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["IlacId"] != DBNull.Value && Convert.ToInt32(row["IlacId"]) == ilacId)
                        {
                            if (dt.Columns.Contains("StokAdedi") && row["StokAdedi"] != DBNull.Value)
                                stok = Convert.ToInt32(row["StokAdedi"]);
                            if (dt.Columns.Contains("Fiyat") && row["Fiyat"] != DBNull.Value)
                                fiyat = Convert.ToDecimal(row["Fiyat"]);
                            return;
                        }
                    }
                }
            }
        }

        private void StokEtiketiAyarla(int? yeniStok, int? oncekiStok = null)
        {
            if (lblMevcutStok == null) return;
            if (!yeniStok.HasValue)
            {
                lblMevcutStok.Text = "Mevcut Stok: -";
                lblMevcutStok.ForeColor = UiTema.MutedText;
                return;
            }

            if (oncekiStok.HasValue && oncekiStok.Value != yeniStok.Value)
                lblMevcutStok.Text = $"Mevcut Stok: {oncekiStok.Value} -> {yeniStok.Value}";
            else
                lblMevcutStok.Text = $"Mevcut Stok: {yeniStok.Value}";

            lblMevcutStok.ForeColor = yeniStok.Value <= 20 ? UiTema.BtnSil : UiTema.KpiGreenAccent;
        }

        private void IlacBilgisiniGuncelle(int? hedefIlacId = null, int? oncekiStok = null, bool fiyatGuncelle = false)
        {
            int ilacId;
            if (hedefIlacId.HasValue)
            {
                ilacId = hedefIlacId.Value;
            }
            else if (!int.TryParse(txtIlacId.Text.Trim(), out ilacId))
            {
                StokEtiketiAyarla(null);
                return;
            }

            try
            {
                IlacBilgiGetir(ilacId, out int? stok, out decimal? fiyat);
                StokEtiketiAyarla(stok, oncekiStok);
                if (fiyatGuncelle && fiyat.HasValue)
                    txtBirimFiyat.Text = fiyat.Value.ToString("N2");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("İlaç bilgisi alınırken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Yenile()
        {
            Listele();
            if (int.TryParse(txtIlacId.Text.Trim(), out int ilacId) && ilacId > 0)
                IlacBilgisiniGuncelle(ilacId, null, false);
            else
                StokEtiketiAyarla(null);
        }

        private bool GirdileriDogrula(out object receteId, out int ilacId, out int adet, out decimal birimFiyat)
        {
            receteId = DBNull.Value;
            ilacId = 0;
            adet = 0;
            birimFiyat = 0m;

            string receteMetin = txtReceteId.Text.Trim();
            if (!string.IsNullOrEmpty(receteMetin))
            {
                if (!int.TryParse(receteMetin, out int parsedReceteId) || parsedReceteId <= 0)
                {
                    MessageBox.Show("Lütfen geçerli bir Reçete ID giriniz veya boş bırakınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtReceteId.Focus();
                    return false;
                }
                receteId = parsedReceteId;
            }
            if (!int.TryParse(txtIlacId.Text.Trim(), out ilacId) || ilacId <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir İlaç ID giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIlacId.Focus();
                return false;
            }
            if (!int.TryParse(txtAdet.Text.Trim(), out adet) || adet <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir adet giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdet.Focus();
                return false;
            }
            if (!decimal.TryParse(txtBirimFiyat.Text.Trim(), out birimFiyat) || birimFiyat < 0)
            {
                MessageBox.Show("Lütfen geçerli bir birim fiyat giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBirimFiyat.Focus();
                return false;
            }
            return true;
        }

        private void Ekle()
        {
            if (!GirdileriDogrula(out object receteId, out int ilacId, out int adet, out decimal birimFiyat)) return;
            try
            {
                IlacBilgiGetir(ilacId, out int? oncekiStok, out _);
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_ReceteDetayEkle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ReceteID", receteId);
                        cmd.Parameters.AddWithValue("@IlacID", ilacId);
                        cmd.Parameters.AddWithValue("@Adet", adet);
                        cmd.Parameters.AddWithValue("@BirimFiyat", birimFiyat);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
                IlacBilgisiniGuncelle(ilacId, oncekiStok, false);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Reçete detayı eklenirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Guncelle()
        {
            if (seciliId == 0) return;
            if (!GirdileriDogrula(out object receteId, out int ilacId, out int adet, out decimal birimFiyat)) return;
            try
            {
                IlacBilgiGetir(ilacId, out int? oncekiStok, out _);
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_ReceteDetayGuncelle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DetayID", seciliId);
                        cmd.Parameters.AddWithValue("@ReceteID", receteId);
                        cmd.Parameters.AddWithValue("@IlacID", ilacId);
                        cmd.Parameters.AddWithValue("@Adet", adet);
                        cmd.Parameters.AddWithValue("@BirimFiyat", birimFiyat);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
                IlacBilgisiniGuncelle(ilacId, oncekiStok, false);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Reçete detayı güncellenirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili reçete detayı silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int ilacId = 0;
                int? oncekiStok = null;
                if (int.TryParse(txtIlacId.Text.Trim(), out ilacId) && ilacId > 0)
                    IlacBilgiGetir(ilacId, out oncekiStok, out _);

                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_ReceteDetaySil", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DetayID", seciliId);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
                if (ilacId > 0)
                    IlacBilgisiniGuncelle(ilacId, oncekiStok, false);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Bu reçete detayı başka bir tabloyla ilişkili olduğu için silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Reçete detayı silinirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Temizle()
        {
            seciliId = 0;
            txtReceteId.Clear();
            txtIlacId.Clear();
            txtAdet.Clear();
            txtBirimFiyat.Clear();
            StokEtiketiAyarla(null);
        }

        private void FrmReceteDetaylari_Load(object sender, EventArgs e)
        {
        }
    }
}