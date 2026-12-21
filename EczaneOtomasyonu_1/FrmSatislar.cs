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
        private TextBox txtReceteId, txtHastaId, txtToplamTutar;
        private ComboBox cmbOdemeTuru;
        private DateTimePicker dtpSatisTarihi;
        private int seciliId = 0;

        public FrmSatislar()
        {
            InitializeComponent();
            ArayuzuKur();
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

            Panel pnlForm = UiTema.AltFormKartOlustur(this, 88, 146);

            pnlForm.Controls.Add(Etiket("Reçete ID", 22, 18));
            txtReceteId = UiTema.AltFormTextBox(22, 42, 100);

            pnlForm.Controls.Add(Etiket("Hasta ID", 136, 18));
            txtHastaId = UiTema.AltFormTextBox(136, 42, 100);

            pnlForm.Controls.Add(Etiket("Toplam Tutar (TL)", 250, 18));
            txtToplamTutar = UiTema.AltFormTextBox(250, 42, 140);

            pnlForm.Controls.Add(Etiket("Ödeme Türü", 404, 18));
            cmbOdemeTuru = new ComboBox
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = UiTema.TitleText,
                BackColor = Color.FromArgb(248, 250, 252),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(404, 42),
                Size = new Size(145, 30)
            };
            cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kredi Kartı", "SGK", "Havale/EFT" });
            cmbOdemeTuru.SelectedIndex = 0;

            pnlForm.Controls.Add(Etiket("Satış Tarihi", 563, 18));
            dtpSatisTarihi = new DateTimePicker
            {
                Font = new Font("Segoe UI", 9.8f),
                ForeColor = UiTema.TitleText,
                BackColor = Color.White,
                Location = new Point(563, 42),
                Size = new Size(170, 30),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };

            Button btnEkle = ButonOlustur("Ekle", 22, 90, UiTema.BtnEkle, (s, e) => Ekle());
            Button btnGuncelle = ButonOlustur("Güncelle", 132, 90, UiTema.BtnGuncelle, (s, e) => Guncelle());
            Button btnSil = ButonOlustur("Sil", 242, 90, UiTema.BtnSil, (s, e) => Sil());
            Button btnTemizle = ButonOlustur("Temizle", 352, 90, UiTema.BtnTemizle, (s, e) => Temizle());

            pnlForm.Controls.AddRange(new Control[]
            {
                txtReceteId, txtHastaId, txtToplamTutar, cmbOdemeTuru, dtpSatisTarihi,
                btnEkle, btnGuncelle, btnSil, btnTemizle
            });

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
                    "SELECT SatisID, ReceteID, HastaID, ToplamTutar, OdemeTuru, SatisTarihi FROM Satislar ORDER BY SatisID DESC", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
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

            txtReceteId.Text = dgv.Columns.Contains("ReceteID") ? row.Cells["ReceteID"].Value?.ToString() ?? "" : "";
            txtHastaId.Text = dgv.Columns.Contains("HastaID") ? row.Cells["HastaID"].Value?.ToString() ?? "" : "";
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

        private object OpsiyonelInt(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return DBNull.Value;
            if (int.TryParse(metin.Trim(), out int val)) return val;
            return DBNull.Value;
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
            if (!TutarOku(out decimal tutar)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Satislar (ReceteID, HastaID, ToplamTutar, OdemeTuru, SatisTarihi) VALUES (@recete, @hasta, @tutar, @odeme, @tarih)", conn))
                {
                    cmd.Parameters.AddWithValue("@recete", OpsiyonelInt(txtReceteId.Text));
                    cmd.Parameters.AddWithValue("@hasta", OpsiyonelInt(txtHastaId.Text));
                    cmd.Parameters.AddWithValue("@tutar", tutar);
                    cmd.Parameters.AddWithValue("@odeme", cmbOdemeTuru.SelectedItem?.ToString() ?? "Nakit");
                    cmd.Parameters.AddWithValue("@tarih", dtpSatisTarihi.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            Temizle();
            Listele();
        }

        private void Guncelle()
        {
            if (seciliId == 0) return;
            if (!TutarOku(out decimal tutar)) return;
            using (SqlConnection conn = Baglanti.BaglantiGetir())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Satislar SET ReceteID=@recete, HastaID=@hasta, ToplamTutar=@tutar, OdemeTuru=@odeme, SatisTarihi=@tarih WHERE SatisID=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@recete", OpsiyonelInt(txtReceteId.Text));
                    cmd.Parameters.AddWithValue("@hasta", OpsiyonelInt(txtHastaId.Text));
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

        private void Sil()
        {
            if (seciliId == 0) return;
            if (MessageBox.Show("Seçili satış silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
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

        private void Temizle()
        {
            seciliId = 0;
            txtReceteId.Clear();
            txtHastaId.Clear();
            txtToplamTutar.Clear();
            cmbOdemeTuru.SelectedIndex = 0;
            dtpSatisTarihi.Value = DateTime.Now;
        }
    }
}
