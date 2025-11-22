// Form1.Designer.cs
namespace firehesap
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lbl1 = new Label();
            txtKumasGenislik = new TextBox();
            lbl2 = new Label();
            txtKenarPay = new TextBox();
            lbl3 = new Label();
            txtKumasUzunluk = new TextBox();
            lbl4 = new Label();
            txtKusurOrani = new TextBox();
            lbl6 = new Label();
            txtMarkerVerimi = new TextBox();
            lblParcaEn = new Label();
            txtParcaEn = new TextBox();
            lblParcaBoy = new Label();
            txtParcaBoy = new TextBox();
            btnHesapla = new Button();
            lblSonuc = new Label();
            dgKumaslar = new DataGridView();
            btnYenile = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnExceleAktar = new Button();
            cmbUrunTipi = new ComboBox();
            labelUrunTipi = new Label();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)dgKumaslar).BeginInit();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(26, 45);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(148, 20);
            lbl1.TabIndex = 23;
            lbl1.Text = "Kumaş Genişliği (cm)";
            // 
            // txtKumasGenislik
            // 
            txtKumasGenislik.Location = new Point(170, 42);
            txtKumasGenislik.Name = "txtKumasGenislik";
            txtKumasGenislik.Size = new Size(120, 27);
            txtKumasGenislik.TabIndex = 1;
            txtKumasGenislik.KeyPress += SayiGirisi;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(28, 78);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(111, 20);
            lbl2.TabIndex = 22;
            lbl2.Text = "Kenar Payı (cm)";
            // 
            // txtKenarPay
            // 
            txtKenarPay.Location = new Point(170, 75);
            txtKenarPay.Name = "txtKenarPay";
            txtKenarPay.Size = new Size(120, 27);
            txtKenarPay.TabIndex = 2;
            txtKenarPay.KeyPress += SayiGirisi;
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(28, 112);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(146, 20);
            lbl3.TabIndex = 21;
            lbl3.Text = "Kumaş Uzunluğu (m)";
            // 
            // txtKumasUzunluk
            // 
            txtKumasUzunluk.Location = new Point(170, 108);
            txtKumasUzunluk.Name = "txtKumasUzunluk";
            txtKumasUzunluk.Size = new Size(120, 27);
            txtKumasUzunluk.TabIndex = 3;
            txtKumasUzunluk.KeyPress += SayiGirisi;
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(28, 144);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(111, 20);
            lbl4.TabIndex = 20;
            lbl4.Text = "Kusur Oranı (%)";
            // 
            // txtKusurOrani
            // 
            txtKusurOrani.Location = new Point(170, 141);
            txtKusurOrani.Name = "txtKusurOrani";
            txtKusurOrani.Size = new Size(120, 27);
            txtKusurOrani.TabIndex = 4;
            txtKusurOrani.KeyPress += SayiGirisi;
            // 
            // lbl6
            // 
            lbl6.AutoSize = true;
            lbl6.Location = new Point(28, 177);
            lbl6.Name = "lbl6";
            lbl6.Size = new Size(127, 20);
            lbl6.TabIndex = 19;
            lbl6.Text = "Marker Verimi (%)";
            // 
            // txtMarkerVerimi
            // 
            txtMarkerVerimi.Location = new Point(170, 174);
            txtMarkerVerimi.Name = "txtMarkerVerimi";
            txtMarkerVerimi.Size = new Size(120, 27);
            txtMarkerVerimi.TabIndex = 5;
            txtMarkerVerimi.KeyPress += SayiGirisi;
            // 
            // lblParcaEn
            // 
            lblParcaEn.AutoSize = true;
            lblParcaEn.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblParcaEn.Location = new Point(28, 213);
            lblParcaEn.Name = "lblParcaEn";
            lblParcaEn.Size = new Size(104, 16);
            lblParcaEn.TabIndex = 18;
            lblParcaEn.Text = "Parça En (cm)";
            // 
            // txtParcaEn
            // 
            txtParcaEn.Location = new Point(170, 207);
            txtParcaEn.Name = "txtParcaEn";
            txtParcaEn.Size = new Size(120, 27);
            txtParcaEn.TabIndex = 7;
            txtParcaEn.KeyPress += SayiGirisi;
            // 
            // lblParcaBoy
            // 
            lblParcaBoy.AutoSize = true;
            lblParcaBoy.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblParcaBoy.Location = new Point(28, 246);
            lblParcaBoy.Name = "lblParcaBoy";
            lblParcaBoy.Size = new Size(113, 16);
            lblParcaBoy.TabIndex = 17;
            lblParcaBoy.Text = "Parça Boy (cm)";
            // 
            // txtParcaBoy
            // 
            txtParcaBoy.Location = new Point(170, 240);
            txtParcaBoy.Name = "txtParcaBoy";
            txtParcaBoy.Size = new Size(120, 27);
            txtParcaBoy.TabIndex = 8;
            txtParcaBoy.KeyPress += SayiGirisi;
            // 
            // btnHesapla
            // 
            btnHesapla.BackColor = Color.SteelBlue;
            btnHesapla.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnHesapla.ForeColor = Color.White;
            btnHesapla.Location = new Point(28, 280);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(120, 50);
            btnHesapla.TabIndex = 9;
            btnHesapla.Text = "HESAPLA";
            btnHesapla.UseVisualStyleBackColor = false;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Microsoft Sans Serif", 9F);
            lblSonuc.Location = new Point(320, 25);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(194, 18);
            lblSonuc.TabIndex = 16;
            lblSonuc.Text = "Sonuçlar burada görünecek.";
            // 
            // dgKumaslar
            // 
            dgKumaslar.AllowUserToAddRows = false;
            dgKumaslar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgKumaslar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgKumaslar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgKumaslar.Location = new Point(12, 337);
            dgKumaslar.Name = "dgKumaslar";
            dgKumaslar.RowHeadersWidth = 51;
            dgKumaslar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgKumaslar.Size = new Size(858, 221);
            dgKumaslar.TabIndex = 15;
            // 
            // btnYenile
            // 
            btnYenile.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            btnYenile.Location = new Point(296, 281);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(110, 50);
            btnYenile.TabIndex = 11;
            btnYenile.Text = "Listeyi Yenile";
            btnYenile.UseVisualStyleBackColor = true;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.IndianRed;
            btnSil.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(528, 281);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(119, 50);
            btnSil.TabIndex = 13;
            btnSil.Text = "Seçili Kaydı Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.SeaGreen;
            btnGuncelle.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(412, 281);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(110, 50);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Grid Değişikliklerini Kaydet";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnExceleAktar
            // 
            btnExceleAktar.BackColor = Color.DarkGreen;
            btnExceleAktar.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            btnExceleAktar.ForeColor = Color.White;
            btnExceleAktar.Location = new Point(653, 281);
            btnExceleAktar.Name = "btnExceleAktar";
            btnExceleAktar.Size = new Size(119, 50);
            btnExceleAktar.TabIndex = 14;
            btnExceleAktar.Text = "Excel'e Aktar";
            btnExceleAktar.UseVisualStyleBackColor = false;
            btnExceleAktar.Click += btnExceleAktar_Click;
            // 
            // cmbUrunTipi
            // 
            cmbUrunTipi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrunTipi.FormattingEnabled = true;
            cmbUrunTipi.Location = new Point(170, 8);
            cmbUrunTipi.Name = "cmbUrunTipi";
            cmbUrunTipi.Size = new Size(120, 28);
            cmbUrunTipi.TabIndex = 6;
            // 
            // labelUrunTipi
            // 
            labelUrunTipi.AutoSize = true;
            labelUrunTipi.Location = new Point(28, 11);
            labelUrunTipi.Name = "labelUrunTipi";
            labelUrunTipi.Size = new Size(69, 20);
            labelUrunTipi.TabIndex = 11;
            labelUrunTipi.Text = "Ürün Tipi";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.DodgerBlue;
            btnKaydet.Enabled = false;
            btnKaydet.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(154, 280);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(136, 50);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(882, 578);
            Controls.Add(btnKaydet);
            Controls.Add(labelUrunTipi);
            Controls.Add(cmbUrunTipi);
            Controls.Add(btnExceleAktar);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(btnYenile);
            Controls.Add(dgKumaslar);
            Controls.Add(lblSonuc);
            Controls.Add(btnHesapla);
            Controls.Add(txtParcaBoy);
            Controls.Add(lblParcaBoy);
            Controls.Add(txtParcaEn);
            Controls.Add(lblParcaEn);
            Controls.Add(txtMarkerVerimi);
            Controls.Add(lbl6);
            Controls.Add(txtKusurOrani);
            Controls.Add(lbl4);
            Controls.Add(txtKumasUzunluk);
            Controls.Add(lbl3);
            Controls.Add(txtKenarPay);
            Controls.Add(lbl2);
            Controls.Add(txtKumasGenislik);
            Controls.Add(lbl1);
            MinimumSize = new Size(900, 625);
            Name = "Form1";
            Text = "Fire Hesaplama v2.0 - Veritabanı";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgKumaslar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl1; private System.Windows.Forms.TextBox txtKumasGenislik; private System.Windows.Forms.Label lbl2; private System.Windows.Forms.TextBox txtKenarPay; private System.Windows.Forms.Label lbl3; private System.Windows.Forms.TextBox txtKumasUzunluk; private System.Windows.Forms.Label lbl4; private System.Windows.Forms.TextBox txtKusurOrani; private System.Windows.Forms.Label lbl6; private System.Windows.Forms.TextBox txtMarkerVerimi; private System.Windows.Forms.Label lblParcaEn; private System.Windows.Forms.TextBox txtParcaEn; private System.Windows.Forms.Label lblParcaBoy; private System.Windows.Forms.TextBox txtParcaBoy; private System.Windows.Forms.Button btnHesapla; private System.Windows.Forms.Label lblSonuc; private System.Windows.Forms.DataGridView dgKumaslar; private System.Windows.Forms.Button btnYenile; private System.Windows.Forms.Button btnSil; private System.Windows.Forms.Button btnGuncelle; private System.Windows.Forms.Button btnExceleAktar; private System.Windows.Forms.ComboBox cmbUrunTipi; private System.Windows.Forms.Label labelUrunTipi; private System.Windows.Forms.Button btnKaydet;
    }
}