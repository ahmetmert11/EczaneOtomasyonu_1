using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EczaneOtomasyonu_1
{
    public partial class FrmHastalar : Form
    {
        private DataGridView dgv;
        private TextBox txtAd, txtSoyad, txtTCNo, txtTelefon, txtSigortaTuru;
        private int seciliId = 0;

        public FrmHastalar()
        {
            InitializeComponent();
            ArayuzuKur();
            Listele();
        }

        private void ArayuzuKur()
        {
            Text = "Hastalar";
            UiTema.DoubleBufferAc(this);
            UiTema.AltFormBaslikKur(
                this,
                "Hastalar Yönetimi",
                "",
                "user", UiTema.KpiTealAccent, UiTema.KpiTealEnd);

            Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 146);

            pnlForm.Controls.Add(Etiket("Ad", 22, 18));
            txtAd = UiTema.AltFormTextBox(22, 42, 130);

            pnlForm.Controls.Add(Etiket("Soyad", 166, 18));
            txtSoyad = UiTema.AltFormTextBox(166, 42, 130);

            pnlForm.Controls.Add(Etiket("TC No", 310, 18));
            txtTCNo = UiTema.AltFormTextBox(310, 42, 130);
            txtTCNo.MaxLength = 11;
            txtTCNo.KeyPress += SadeceRakam_KeyPress;

            pnlForm.Controls.Add(Etiket("Telefon", 454, 18));
            txtTelefon = UiTema.AltFormTextBox(454, 42, 130);
            txtTelefon.MaxLength = 11;
            txtTelefon.KeyPress += SadeceRakam_KeyPress;

            pnlForm.Controls.Add(Etiket("Sigorta Türü", 598, 18));
            txtSigortaTuru = UiTema.AltFormTextBox(598, 42, 130);
            txtSigortaTuru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Button btnEkle = ButonOlustur("Ekle", 22, 90, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 132, 90, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 242, 90, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 352, 90, UiTema.BtnTemizle, (s, e) => Temizle());

            pnlForm.Controls.AddRange(new Control[] { txtAd, txtSoyad, txtTCNo, txtTelefon, txtSigortaTuru, btnEkle, btnGuncelle, btnSil, btnTemizle });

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
            using (SqlCommand cmd = new SqlCommand("sp_HastaListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Columns.Contains("HastaID"))
                        dt.DefaultView.Sort = "HastaID DESC";
                    dgv.DataSource = dt;
                }
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgv.Rows[e.RowIndex];
            if (dgv.Columns.Contains("HastaID") && row.Cells["HastaID"].Value != null && row.Cells["HastaID"].Value != DBNull.Value)
                seciliId = Convert.ToInt32(row.Cells["HastaID"].Value);
            else
                seciliId = 0;

            txtAd.Text = dgv.Columns.Contains("Ad") ? row.Cells["Ad"].Value?.ToString() ?? "" : "";
            txtSoyad.Text = dgv.Columns.Contains("Soyad") ? row.Cells["Soyad"].Value?.ToString() ?? "" : "";
            txtTCNo.Text = dgv.Columns.Contains("TCNo") ? row.Cells["TCNo"].Value?.ToString() ?? "" : "";
            txtTelefon.Text = dgv.Columns.Contains("Telefon") ? row.Cells["Telefon"].Value?.ToString() ?? "" : "";
            txtSigortaTuru.Text = dgv.Columns.Contains("SigortaTuru") ? row.Cells["SigortaTuru"].Value?.ToString() ?? "" : "";
        }

        private void SadeceRakam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private bool TcDogrula(string tc)
        {
            if (tc.Length != 11)
            {
                MessageBox.Show("TC Kimlik No tam 11 haneli olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTCNo.Focus();
                return false;
            }

            foreach (char ch in tc)
            {
                if (!char.IsDigit(ch))
                {
                    MessageBox.Show("TC Kimlik No yalnızca rakamlardan oluşmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTCNo.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool TelefonDogrula(string telefon)
        {
            if (string.IsNullOrEmpty(telefon)) return true;

            if (telefon.Length > 11)
            {
                MessageBox.Show("Telefon numarası en fazla 11 haneli olabilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return false;
            }

            foreach (char ch in telefon)
            {
                if (!char.IsDigit(ch))
                {
                    MessageBox.Show("Telefon numarası yalnızca rakamlardan oluşmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefon.Focus();
                    return false;
                }
            }

            return true;
        }

        private void Ekle()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text)) return;
            string tc = txtTCNo.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            if (!TcDogrula(tc) || !TelefonDogrula(telefon)) return;

            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_HastaEkle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@TCNo", tc);
                        cmd.Parameters.AddWithValue("@SigortaTuru", txtSigortaTuru.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(telefon) ? (object)DBNull.Value : telefon);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Hasta eklenirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Guncelle()
        {
            if (seciliId == 0 || string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text)) return;
            string tc = txtTCNo.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            if (!TcDogrula(tc) || !TelefonDogrula(telefon)) return;

            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_HastaGuncelle", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@HastaID", seciliId);
                        cmd.Parameters.AddWithValue("@Ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@TCNo", tc);
                        cmd.Parameters.AddWithValue("@SigortaTuru", txtSigortaTuru.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(telefon) ? (object)DBNull.Value : telefon);
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Hasta güncellenirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili hasta silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_HastaSil", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@HastaID", seciliId);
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
                        "Bu hastaya ait reçete veya satış kayıtları bulunduğu için silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Hasta silinirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Temizle()
        {
            seciliId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTCNo.Clear();
            txtTelefon.Clear();
            txtSigortaTuru.Clear();
        }

        private void FrmHastalar_Load(object sender, EventArgs e)
        {
        }
    }
}
