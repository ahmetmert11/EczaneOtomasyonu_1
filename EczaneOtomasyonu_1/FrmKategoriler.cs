using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EczaneOtomasyonu_1
{
    public partial class FrmKategoriler : Form
    {
        private DataGridView dgv;
        private TextBox txtKategoriAdi;
        private CheckBox chkAktif;
        private int seciliId = 0;

        public FrmKategoriler()
        {
            InitializeComponent();
            ArayuzuKur();
            Listele();
        }

        private void ArayuzuKur()
        {
            Text = "Kategoriler";
            UiTema.DoubleBufferAc(this);
            UiTema.AltFormBaslikKur(
                this,
                "Kategoriler Yönetimi",
                "",
                "grid", UiTema.LinkBlue, UiTema.KpiBlueEnd);

            Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 100);

            pnlForm.Controls.Add(UiTema.AltFormEtiket("Kategori Adı", 22, 18));
            txtKategoriAdi = UiTema.AltFormTextBox(22, 42, 230);

            chkAktif = new CheckBox
            {
                Text = "Aktif",
                Checked = true,
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = UiTema.BodyText,
                BackColor = Color.White,
                Location = new Point(268, 45),
                AutoSize = true
            };

            Button btnEkle = ButonOlustur("Ekle", 344, 38, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 444, 38, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 544, 38, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 644, 38, UiTema.BtnTemizle, (s, e) => Temizle());

            pnlForm.Controls.AddRange(new Control[] { txtKategoriAdi, chkAktif, btnEkle, btnGuncelle, btnSil, btnTemizle });

            dgv = new DataGridView();
            dgv.CellClick += Dgv_CellClick;
            Panel pnlGrid = UiTema.AltFormGridKartiOlustur(this, dgv, 204);

            Controls.AddRange(new Control[] { pnlForm, pnlGrid });
        }

        private Button ButonOlustur(string text, int x, int y, Color renk, EventHandler tiklama) =>
            UiTema.YuvarlakButonOlustur(text, x, y, 92, 36, renk, tiklama);

        private void Listele()
        {
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand("sp_KategoriListele", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Columns.Contains("KategoriID"))
                        dt.DefaultView.Sort = "KategoriID DESC";
                    dgv.DataSource = dt;
                }
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgv.Rows[e.RowIndex];
            if (dgv.Columns.Contains("KategoriID") && row.Cells["KategoriID"].Value != null && row.Cells["KategoriID"].Value != DBNull.Value)
                seciliId = Convert.ToInt32(row.Cells["KategoriID"].Value);
            else
                seciliId = 0;

            txtKategoriAdi.Text = dgv.Columns.Contains("KategoriAdi") ? row.Cells["KategoriAdi"].Value?.ToString() ?? "" : "";
            chkAktif.Checked = dgv.Columns.Contains("AktifMi") && row.Cells["AktifMi"].Value != null && row.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["AktifMi"].Value);
        }

        private void Ekle()
        {
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_KategoriEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (seciliId == 0 || string.IsNullOrWhiteSpace(txtKategoriAdi.Text)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_KategoriGuncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@KategoriID", seciliId);
                    cmd.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili kategori silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_KategoriSil", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@KategoriID", seciliId);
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
                        "Bu kategoriye bağlı ilaç kayıtları bulunduğu için silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Kategori silinirken veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Temizle()
        {
            seciliId = 0;
            txtKategoriAdi.Clear();
            chkAktif.Checked = true;
        }
    }
}
