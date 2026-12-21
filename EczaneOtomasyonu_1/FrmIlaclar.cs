
            using System;
            using System.Data;
            using System.Data.SqlClient;
            using System.Drawing;
            using System.Windows.Forms;

namespace EczaneOtomasyonu_1
    {
        public partial class FrmIlaclar : Form
        {
            private DataGridView dgv;
            private TextBox txtIlacAdi, txtFiyat, txtStok;
            private int seciliId = 0;

            public FrmIlaclar()
            {
                InitializeComponent();
                ArayuzuKur();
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

                Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 146);

                pnlForm.Controls.Add(Etiket("İlaç Adı", 22, 18));
                txtIlacAdi = UiTema.AltFormTextBox(22, 42, 320);

                pnlForm.Controls.Add(Etiket("Fiyat (TL)", 360, 18));
                txtFiyat = UiTema.AltFormTextBox(360, 42, 175);

                pnlForm.Controls.Add(Etiket("Stok Adedi", 553, 18));
                txtStok = UiTema.AltFormTextBox(553, 42, 175);

                Button btnEkle = ButonOlustur("Ekle", 22, 90, UiTema.BtnEkle, (s, e) => Ekle());
                Button btnGuncelle = ButonOlustur("Güncelle", 132, 90, UiTema.BtnGuncelle, (s, e) => Guncelle());
                Button btnSil = ButonOlustur("Sil", 242, 90, UiTema.BtnSil, (s, e) => Sil());
                Button btnTemizle = ButonOlustur("Temizle", 352, 90, UiTema.BtnTemizle, (s, e) => Temizle());

                pnlForm.Controls.AddRange(new Control[] { txtIlacAdi, txtFiyat, txtStok, btnEkle, btnGuncelle, btnSil, btnTemizle });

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
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Ilaclar ORDER BY 1 DESC", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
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
                txtFiyat.Text = dgv.Columns.Contains("Fiyat") ? row.Cells["Fiyat"].Value?.ToString() ?? "" : "";
                txtStok.Text = dgv.Columns.Contains("Stok") ? row.Cells["Stok"].Value?.ToString() ?? "" : "";
            }

            private void Ekle()
            {
                if (string.IsNullOrWhiteSpace(txtIlacAdi.Text)) return;
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    // Sütun adların farklıysa (IlacAdi, Fiyat, Stok) kendi adlarınla değiştir
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Ilaclar (IlacAdi, Fiyat, Stok) VALUES (@ad, @fiyat, @stok)", conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", txtIlacAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(txtFiyat.Text));
                        cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text));
                        cmd.ExecuteNonQuery();
                    }
                }
                Temizle();
                Listele();
            }

            private void Guncelle()
            {
                if (seciliId == 0 || string.IsNullOrWhiteSpace(txtIlacAdi.Text)) return;
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Ilaclar SET IlacAdi=@ad, Fiyat=@fiyat, Stok=@stok WHERE IlacID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", txtIlacAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(txtFiyat.Text));
                        cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text));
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
                if (MessageBox.Show("Seçili ilaç silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                using (SqlConnection conn = Baglanti.BaglantiGetir())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Ilaclar WHERE IlacID=@id", conn))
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
                txtIlacAdi.Clear();
                txtFiyat.Clear();
                txtStok.Clear();
            }

            private void FrmIlaclar_Load(object sender, EventArgs e)
            {
            }
        }
    }

