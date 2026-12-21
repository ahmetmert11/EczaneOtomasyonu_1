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
        private TextBox txtAd, txtSoyad, txtTCNo, txtSigortaTuru;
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
            txtAd = UiTema.AltFormTextBox(22, 42, 165);

            pnlForm.Controls.Add(Etiket("Soyad", 203, 18));
            txtSoyad = UiTema.AltFormTextBox(203, 42, 165);

            pnlForm.Controls.Add(Etiket("TC No", 384, 18));
            txtTCNo = UiTema.AltFormTextBox(384, 42, 165);

            pnlForm.Controls.Add(Etiket("Sigorta Türü", 565, 18));
            txtSigortaTuru = UiTema.AltFormTextBox(565, 42, 165);
            txtSigortaTuru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Button btnEkle = ButonOlustur("Ekle", 22, 90, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 132, 90, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 242, 90, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 352, 90, UiTema.BtnTemizle, (s, e) => Temizle());

            pnlForm.Controls.AddRange(new Control[] { txtAd, txtSoyad, txtTCNo, txtSigortaTuru, btnEkle, btnGuncelle, btnSil, btnTemizle });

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
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT HastaID, Ad, Soyad, TCNo, SigortaTuru FROM Hastalar ORDER BY HastaID DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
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
            txtSigortaTuru.Text = dgv.Columns.Contains("SigortaTuru") ? row.Cells["SigortaTuru"].Value?.ToString() ?? "" : "";
        }

        private void Ekle()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Hastalar (Ad, Soyad, TCNo, SigortaTuru) VALUES (@ad, @soyad, @tc, @sigorta)", conn))
                {
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                    cmd.Parameters.AddWithValue("@tc", txtTCNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@sigorta", txtSigortaTuru.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (seciliId == 0 || string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Hastalar SET Ad=@ad, Soyad=@soyad, TCNo=@tc, SigortaTuru=@sigorta WHERE HastaID=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                    cmd.Parameters.AddWithValue("@tc", txtTCNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@sigorta", txtSigortaTuru.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", seciliId);
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili hasta silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Hastalar WHERE HastaID=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", seciliId);
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Temizle()
        {
            seciliId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTCNo.Clear();
            txtSigortaTuru.Clear();
        }

        private void FrmHastalar_Load(object sender, EventArgs e)
        {
        }
    }
}
