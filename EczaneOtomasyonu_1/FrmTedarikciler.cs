using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EczaneOtomasyonu_1
{
    public partial class FrmTedarikciler : Form
    {
        private DataGridView dgv;
        private TextBox txtFirmaAdi, txtTelefon, txtAdres;
        private CheckBox chkAktif;
        private int seciliId = 0;

        public FrmTedarikciler()
        {
            InitializeComponent();
            ArayuzuKur();
            Listele();
        }

        private void ArayuzuKur()
        {
            Text = "Tedarikçiler";
            UiTema.DoubleBufferAc(this);
            UiTema.AltFormBaslikKur(
                this,
                "Tedarikçiler Yönetimi",
                "",
                "truck", UiTema.KpiBlueAccent, UiTema.KpiBlueEnd);

            Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 146);

            pnlForm.Controls.Add(EtiketOlustur("Firma Adı", 22, 18));
            txtFirmaAdi = KutuOlustur(22, 42, 220);

            pnlForm.Controls.Add(EtiketOlustur("Telefon", 258, 18));
            txtTelefon = KutuOlustur(258, 42, 160);

            pnlForm.Controls.Add(EtiketOlustur("Adres", 434, 18));
            txtAdres = KutuOlustur(434, 42, 215);

            chkAktif = new CheckBox
            {
                Text = "Aktif",
                Checked = true,
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = UiTema.BodyText,
                BackColor = Color.White,
                Location = new Point(665, 45),
                AutoSize = true
            };

            Button btnEkle = ButonOlustur("Ekle", 22, 90, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 132, 90, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 242, 90, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 352, 90, UiTema.BtnTemizle, (s, e) => Temizle());

            pnlForm.Controls.AddRange(new Control[]
            {
                txtFirmaAdi, txtTelefon, txtAdres, chkAktif,
                btnEkle, btnGuncelle, btnSil, btnTemizle
            });

            dgv = new DataGridView();
            dgv.CellClick += Dgv_CellClick;
            Panel pnlGrid = UiTema.AltFormGridKartiOlustur(this, dgv, 250);

            Controls.AddRange(new Control[] { pnlForm, pnlGrid });
        }

        private Label EtiketOlustur(string text, int x, int y) => UiTema.AltFormEtiket(text, x, y);

        private TextBox KutuOlustur(int x, int y, int genislik) => UiTema.AltFormTextBox(x, y, genislik);

        private Button ButonOlustur(string text, int x, int y, Color renk, EventHandler tiklama) =>
            UiTema.YuvarlakButonOlustur(text, x, y, 100, 36, renk, tiklama);

        private void Listele()
        {
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand("sp_TedarikciListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Columns.Contains("TedarikciID"))
                        dt.DefaultView.Sort = "TedarikciID DESC";
                    dgv.DataSource = dt;
                }
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgv.Rows[e.RowIndex];
            if (dgv.Columns.Contains("TedarikciID") && row.Cells["TedarikciID"].Value != null && row.Cells["TedarikciID"].Value != DBNull.Value)
                seciliId = Convert.ToInt32(row.Cells["TedarikciID"].Value);
            else
                seciliId = 0;

            txtFirmaAdi.Text = dgv.Columns.Contains("FirmaAdi") ? row.Cells["FirmaAdi"].Value?.ToString() ?? "" : "";
            txtTelefon.Text = dgv.Columns.Contains("Telefon") ? row.Cells["Telefon"].Value?.ToString() ?? "" : "";
            txtAdres.Text = dgv.Columns.Contains("Adres") ? row.Cells["Adres"].Value?.ToString() ?? "" : "";
            chkAktif.Checked = dgv.Columns.Contains("AktifMi") && row.Cells["AktifMi"].Value != null && row.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["AktifMi"].Value);
        }

        private void Ekle()
        {
            if (string.IsNullOrWhiteSpace(txtFirmaAdi.Text)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_TedarikciEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    string telefon = txtTelefon.Text.Trim();
                    string adres = txtAdres.Text.Trim();
                    cmd.Parameters.AddWithValue("@FirmaAdi", txtFirmaAdi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(telefon) ? (object)DBNull.Value : telefon);
                    cmd.Parameters.AddWithValue("@Adres", string.IsNullOrEmpty(adres) ? (object)DBNull.Value : adres);
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (seciliId == 0 || string.IsNullOrWhiteSpace(txtFirmaAdi.Text)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_TedarikciGuncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    string telefon = txtTelefon.Text.Trim();
                    string adres = txtAdres.Text.Trim();
                    cmd.Parameters.AddWithValue("@TedarikciID", seciliId);
                    cmd.Parameters.AddWithValue("@FirmaAdi", txtFirmaAdi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrEmpty(telefon) ? (object)DBNull.Value : telefon);
                    cmd.Parameters.AddWithValue("@Adres", string.IsNullOrEmpty(adres) ? (object)DBNull.Value : adres);
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void FrmTedarikciler_Load(object sender, EventArgs e)
        {

        }

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili tedarikçi silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_TedarikciSil", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TedarikciID", seciliId);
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
                        "Bu tedarikçiye bağlı ilaç kayıtları bulunduğu için silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Tedarikçi silinirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Temizle()
        {
            seciliId = 0;
            txtFirmaAdi.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
            chkAktif.Checked = true;
        }
    }
}
