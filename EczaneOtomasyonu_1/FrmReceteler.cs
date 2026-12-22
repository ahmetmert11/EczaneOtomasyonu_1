using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EczaneOtomasyonu_1
{
    public partial class FrmReceteler : Form
    {
        private DataGridView dgv;
        private TextBox txtHastaId, txtReceteNo, txtDoktorAdi;
        private DateTimePicker dtpTarih;
        private CheckBox chkAktif;
        private int seciliId = 0;

        public FrmReceteler()
        {
            InitializeComponent();
            ArayuzuKur();
            Listele();
        }

        private void ArayuzuKur()
        {
            Text = "Reçeteler";
            UiTema.DoubleBufferAc(this);
            UiTema.AltFormBaslikKur(
                this,
                "Reçeteler Yönetimi",
                "",
                "receipt", UiTema.KpiGreenAccent, UiTema.KpiGreenEnd);

            Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 146);

            pnlForm.Controls.Add(Etiket("Hasta ID", 22, 18));
            txtHastaId = UiTema.AltFormTextBox(22, 42, 100);

            pnlForm.Controls.Add(Etiket("Reçete No", 136, 18));
            txtReceteNo = UiTema.AltFormTextBox(136, 42, 140);

            pnlForm.Controls.Add(Etiket("Doktor Adı", 290, 18));
            txtDoktorAdi = UiTema.AltFormTextBox(290, 42, 180);

            pnlForm.Controls.Add(Etiket("Tarih", 484, 18));
            dtpTarih = new DateTimePicker
            {
                Font = new Font("Segoe UI", 9.8f),
                ForeColor = UiTema.TitleText,
                BackColor = Color.White,
                Location = new Point(484, 42),
                Size = new Size(165, 30),
                Format = DateTimePickerFormat.Short
            };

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

            pnlForm.Controls.AddRange(new Control[] { txtHastaId, txtReceteNo, txtDoktorAdi, dtpTarih, chkAktif, btnEkle, btnGuncelle, btnSil, btnTemizle });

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
            using (SqlCommand cmd = new SqlCommand("sp_ReceteListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Columns.Contains("ReceteId"))
                        dt.DefaultView.Sort = "ReceteId DESC";
                    dgv.DataSource = dt;
                }
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgv.Rows[e.RowIndex];
            if (dgv.Columns.Contains("ReceteID") && row.Cells["ReceteID"].Value != null && row.Cells["ReceteID"].Value != DBNull.Value)
                seciliId = Convert.ToInt32(row.Cells["ReceteID"].Value);
            else
                seciliId = 0;

            txtHastaId.Text = dgv.Columns.Contains("HastaID") ? row.Cells["HastaID"].Value?.ToString() ?? "" : "";
            txtReceteNo.Text = dgv.Columns.Contains("ReceteNo") ? row.Cells["ReceteNo"].Value?.ToString() ?? "" : "";
            txtDoktorAdi.Text = dgv.Columns.Contains("DoktorAdi") ? row.Cells["DoktorAdi"].Value?.ToString() ?? "" : "";
            if (dgv.Columns.Contains("Tarih") && row.Cells["Tarih"].Value != null && row.Cells["Tarih"].Value != DBNull.Value)
                dtpTarih.Value = Convert.ToDateTime(row.Cells["Tarih"].Value);
            chkAktif.Checked = dgv.Columns.Contains("AktifMi") && row.Cells["AktifMi"].Value != null && row.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["AktifMi"].Value);
        }

        private void Ekle()
        {
            if (string.IsNullOrWhiteSpace(txtReceteNo.Text)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ReceteEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HastaID", string.IsNullOrWhiteSpace(txtHastaId.Text) ? (object)DBNull.Value : Convert.ToInt32(txtHastaId.Text));
                    cmd.Parameters.AddWithValue("@ReceteNo", txtReceteNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@DoktorAdi", txtDoktorAdi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Tarih", dtpTarih.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (seciliId == 0 || string.IsNullOrWhiteSpace(txtReceteNo.Text)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ReceteGuncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ReceteId", seciliId);
                    cmd.Parameters.AddWithValue("@HastaID", string.IsNullOrWhiteSpace(txtHastaId.Text) ? (object)DBNull.Value : Convert.ToInt32(txtHastaId.Text));
                    cmd.Parameters.AddWithValue("@ReceteNo", txtReceteNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@DoktorAdi", txtDoktorAdi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Tarih", dtpTarih.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili reçete silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_ReceteSil", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ReceteId", seciliId);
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
                        "Bu reçeteye ait detay veya satış kayıtları bulunduğu için silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Reçete silinirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Temizle()
        {
            seciliId = 0;
            txtHastaId.Clear();
            txtReceteNo.Clear();
            txtDoktorAdi.Clear();
            dtpTarih.Value = DateTime.Now;
            chkAktif.Checked = true;
        }

        private void FrmReceteler_Load(object sender, EventArgs e)
        {
        }
    }
}