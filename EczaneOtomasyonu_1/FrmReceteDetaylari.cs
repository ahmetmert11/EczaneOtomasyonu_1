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

            pnlForm.Controls.Add(Etiket("Adet", 368, 18));
            txtAdet = UiTema.AltFormTextBox(368, 42, 155);

            pnlForm.Controls.Add(Etiket("Birim Fiyat (TL)", 541, 18));
            txtBirimFiyat = UiTema.AltFormTextBox(541, 42, 185);

            Button btnEkle = ButonOlustur("Ekle", 22, 90, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 132, 90, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 242, 90, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 352, 90, UiTema.BtnTemizle, (s, e) => Temizle());

            pnlForm.Controls.AddRange(new Control[] { txtReceteId, txtIlacId, txtAdet, txtBirimFiyat, btnEkle, btnGuncelle, btnSil, btnTemizle });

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
                    "SELECT DetayID, ReceteID, IlacID, Adet, BirimFiyat FROM ReceteDetaylari ORDER BY DetayID DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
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
        }

        private void Ekle()
        {
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO ReceteDetaylari (ReceteID, IlacID, Adet, BirimFiyat) VALUES (@recete, @ilac, @adet, @fiyat)", conn))
                {
                    cmd.Parameters.AddWithValue("@recete", Convert.ToInt32(txtReceteId.Text));
                    cmd.Parameters.AddWithValue("@ilac", Convert.ToInt32(txtIlacId.Text));
                    cmd.Parameters.AddWithValue("@adet", Convert.ToInt32(txtAdet.Text));
                    cmd.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(txtBirimFiyat.Text));
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (seciliId == 0) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE ReceteDetaylari SET ReceteID=@recete, IlacID=@ilac, Adet=@adet, BirimFiyat=@fiyat WHERE DetayID=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@recete", Convert.ToInt32(txtReceteId.Text));
                    cmd.Parameters.AddWithValue("@ilac", Convert.ToInt32(txtIlacId.Text));
                    cmd.Parameters.AddWithValue("@adet", Convert.ToInt32(txtAdet.Text));
                    cmd.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(txtBirimFiyat.Text));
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
            if (MessageBox.Show("Seçili reçete detayı silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM ReceteDetaylari WHERE DetayID=@id", conn))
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
        }

        private void FrmReceteDetaylari_Load(object sender, EventArgs e)
        {
        }
    }
}