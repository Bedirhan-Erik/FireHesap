using firehesap;
using System;
using ClosedXML.Excel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace firehesap
{

    public partial class Form1 : Form
    {
        private DataTable hesaplamaVerileri;
        private SQLiteDataAdapter dataAdapter;
        private string connectionString = "Data Source=KumasHesap.sqlite;Version=3;";
        private HesaplamaSonucu sonHesaplama;

        
        public Form1()
        {
            InitializeComponent();
            DatabaseHelper.VeritabaniOlustur();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UrunTipleriniYukle();
            VerileriYukle();
            btnKaydet.Enabled = false;
        }

        private void UrunTipleriniYukle()
        {
            cmbUrunTipi.Items.Add("Yorgan");
            cmbUrunTipi.Items.Add("Çarþaf");
            cmbUrunTipi.Items.Add("Nevresim");
            cmbUrunTipi.Items.Add("Yastýk Kýlýfý");
            cmbUrunTipi.Items.Add("Diðer");
            cmbUrunTipi.SelectedIndex = 0;
        }

        private void VerileriYukle()
        {
            try
            {
                string sql = "SELECT * FROM Hesaplamalar ORDER BY ID DESC";
                dataAdapter = new SQLiteDataAdapter(sql, connectionString);
                new SQLiteCommandBuilder(dataAdapter);
                hesaplamaVerileri = new DataTable();
                dataAdapter.Fill(hesaplamaVerileri);
                dgKumaslar.DataSource = hesaplamaVerileri;
                dgKumaslar.ReadOnly = false;
                if (dgKumaslar.Columns.Contains("ID")) dgKumaslar.Columns["ID"].ReadOnly = true;
                if (dgKumaslar.Columns.Contains("Tarih")) dgKumaslar.Columns["Tarih"].ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken bir hata oluþtu: " + ex.Message);
            }
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            sonHesaplama = null;
            btnKaydet.Enabled = false;

            if (cmbUrunTipi.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir ürün tipi seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string urunTipi = cmbUrunTipi.SelectedItem.ToString();

            if (!TryParseDoubleFlexible(txtKumasGenislik.Text, out double Wf) ||
                !TryParseDoubleFlexible(txtKenarPay.Text, out double kenar) ||
                !TryParseDoubleFlexible(txtKumasUzunluk.Text, out double Lf) ||
                !TryParseDoubleFlexible(txtKusurOrani.Text, out double dYuzde) ||
                !TryParseDoubleFlexible(txtMarkerVerimi.Text, out double etaYuzde))
            {
                MessageBox.Show("Lütfen tüm zorunlu alanlarý geçerli sayýlarla doldurun.");
                return;
            }

            double d = dYuzde / 100.0;
            double eta = etaYuzde / 100.0;
            double Af = ((Wf - kenar) / 100.0) * Lf * (1 - d);
            if (Af <= 0)
            {
                MessageBox.Show("Kumaþ alaný sýfýr veya negatif olamaz.");
                return;
            }

            TryParseDoubleFlexible(txtParcaEn.Text, out double parcaEnCm);
            TryParseDoubleFlexible(txtParcaBoy.Text, out double parcaBoyCm);
            double Ap = (parcaEnCm > 0 && parcaBoyCm > 0)
                ? (parcaEnCm / 100.0) * (parcaBoyCm / 100.0)
                : ((Wf - kenar) / 100.0) * eta * 0.008;

            double Aeff_final = Af * eta;
            int N = Ap > 0 ? (int)Math.Floor(Aeff_final / Ap) : 0;
            double fire = Af > 0 ? 1.0 - ((N * Ap) / Af) : 1.0;
            lblSonuc.Text = $"Ürün Tipi: {urunTipi}\nKullanýlabilir Alan: {Af:F2} m²\nNet Ürün Adedi: {N}\nFire Oraný: %{fire * 100:F2}";

            sonHesaplama = new HesaplamaSonucu
            {
                UrunTipi = urunTipi,
                Genislik = Wf,
                Kenar = kenar,
                Uzunluk = Lf,
                Kusur = dYuzde,
                MarkerVerimi = etaYuzde,
                Fire = Math.Round(fire * 100, 2),
                NetAdet = N
            };

            btnKaydet.Enabled = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (sonHesaplama == null)
            {
                MessageBox.Show("Kaydedilecek bir hesaplama bulunmuyor. Lütfen önce 'Hesapla' butonuna basýn.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DatabaseHelper.KayitMevcutMu(sonHesaplama.UrunTipi, sonHesaplama.Genislik, sonHesaplama.Kenar, sonHesaplama.Uzunluk, sonHesaplama.Kusur, sonHesaplama.MarkerVerimi))
            {
                MessageBox.Show("Bu ürün tipi ve girdi deðerleriyle daha önce bir hesaplama yapýlmýþ. Tekrar kaydedilemez.", "Tekrar Eden Kayýt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.KayitEkle(sonHesaplama.UrunTipi, sonHesaplama.Genislik, sonHesaplama.Kenar, sonHesaplama.Uzunluk, sonHesaplama.Kusur, sonHesaplama.MarkerVerimi, sonHesaplama.Fire, sonHesaplama.NetAdet);
                MessageBox.Show("Hesaplama baþarýyla kaydedildi.", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                VerileriYukle();
                sonHesaplama = null;
                btnKaydet.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayýt sýrasýnda hata: " + ex.Message);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            VerileriYukle();
            MessageBox.Show("Veriler veritabanýndan yeniden yüklendi.");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                dgKumaslar.EndEdit();
                dataAdapter.Update(hesaplamaVerileri);
                MessageBox.Show("Grid'deki deðiþiklikler baþarýyla kaydedildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sýrasýnda hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgKumaslar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için tablodan bir veya daha fazla satýr seçin.");
                return;
            }
            if (MessageBox.Show("Seçili satýrlarý silmek istediðinizden emin misiniz?", "Silme Onayý", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dgKumaslar.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        (row.DataBoundItem as DataRowView).Row.Delete();
                    }
                }
                btnGuncelle_Click(sender, e);
            }
        }

        private void btnExceleAktar_Click(object sender, EventArgs e)
        {
            
            DataTable dt = DatabaseHelper.TumKayitlariGetir();
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Aktarýlacak veri bulunamadý.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            
            DialogResult secim = MessageBox.Show(
                "Yeni bir Excel dosyasý mý oluþturmak istersiniz, yoksa verileri var olan bir Excel dosyasýna mý eklemek istersiniz?\n\n" +
                "[EVET] -> Yeni Dosya Oluþtur\n" +
                "[HAYIR] -> Var Olan Dosyayý Seç",
                "Dosya Seçimi",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (secim == DialogResult.Cancel) return; 

            string dosyaYolu = "";
            bool dosyaVarMevcut = false;

       
            if (secim == DialogResult.Yes) 
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Dosyasý|*.xlsx", ValidateNames = true, FileName = "KumasHesapRaporu.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        dosyaYolu = sfd.FileName;
                        dosyaVarMevcut = false;
                    }
                    else return;
                }
            }
            else 
            {
                using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Dosyasý|*.xlsx", ValidateNames = true, Title = "Eklenecek Excel Dosyasýný Seçin" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        dosyaYolu = ofd.FileName;
                        dosyaVarMevcut = true;
                    }
                    else return;
                }
            }

            try
            {
                XLWorkbook workbook;

                if (dosyaVarMevcut)
                {
                    workbook = new XLWorkbook(dosyaYolu);
                }
                else
                {
                    
                    workbook = new XLWorkbook();
                }

                using (workbook)
                {
                    var sayfaAdi = "Hesaplamalar";

                    if (workbook.Worksheets.Contains(sayfaAdi))
                    {
                         workbook.Worksheet(sayfaAdi).Delete();
                    }
                    var worksheet = workbook.Worksheets.Add(sayfaAdi);
                    var table = worksheet.Cell(1, 1).InsertTable(dt);
                    table.Theme = XLTableTheme.None; 
                    var headerRow = table.HeadersRow();
                    headerRow.Style.Font.Bold = true;
                    headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRow.Style.Font.FontColor = XLColor.Black;
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(dosyaYolu);
                }
                MessageBox.Show("Ýþlem baþarýyla tamamlandý!", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException)
            {
                MessageBox.Show("Dosya þu anda baþka bir program (muhtemelen Excel) tarafýndan açýk.\nLütfen dosyayý kapatýp tekrar deneyin.", "Dosya Eriþim Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluþtu: \n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    

        private void SayiGirisi(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ',') && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == ',' || e.KeyChar == '.') && ((sender as TextBox).Text.Contains(".") || (sender as TextBox).Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

        private bool TryParseDoubleFlexible(string input, out double value)
        {
            return double.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }
    }
}