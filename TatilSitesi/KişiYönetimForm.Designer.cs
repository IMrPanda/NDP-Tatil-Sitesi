namespace TatilSitesi
{
    partial class KişiYönetimForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            kişiYönetimLabel = new Label();
            geridönButton = new Button();
            oyunButton = new Button();
            txtTC = new TextBox();
            txtAdSoyad = new TextBox();
            txtTelefon = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbDaireID = new ComboBox();
            rbtnAileReisi = new RadioButton();
            rbtnMisafir = new RadioButton();
            dtpGirisTarihi = new DateTimePicker();
            dgvKisiler = new DataGridView();
            btnEkle = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnListele = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKisiler).BeginInit();
            SuspendLayout();
            // 
            // kişiYönetimLabel
            // 
            kişiYönetimLabel.AutoSize = true;
            kişiYönetimLabel.Font = new Font("Rockwell Extra Bold", 36F);
            kişiYönetimLabel.Location = new Point(24, 18);
            kişiYönetimLabel.Margin = new Padding(9, 0, 9, 0);
            kişiYönetimLabel.Name = "kişiYönetimLabel";
            kişiYönetimLabel.Size = new Size(387, 56);
            kişiYönetimLabel.TabIndex = 1;
            kişiYönetimLabel.Text = "Kisi Yönetim";
            // 
            // geridönButton
            // 
            geridönButton.Location = new Point(14, 596);
            geridönButton.Margin = new Padding(5, 6, 5, 6);
            geridönButton.Name = "geridönButton";
            geridönButton.Size = new Size(166, 66);
            geridönButton.TabIndex = 6;
            geridönButton.Text = "Geri Dön";
            geridönButton.UseVisualStyleBackColor = true;
            geridönButton.Click += GeridönButton_Click;
            // 
            // oyunButton
            // 
            oyunButton.Location = new Point(681, 608);
            oyunButton.Name = "oyunButton";
            oyunButton.Size = new Size(145, 57);
            oyunButton.TabIndex = 8;
            oyunButton.Text = "öhm";
            oyunButton.UseVisualStyleBackColor = true;
            oyunButton.Click += oyunButton_Click;
            // 
            // txtTC
            // 
            txtTC.Location = new Point(14, 112);
            txtTC.MaxLength = 11;
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(195, 36);
            txtTC.TabIndex = 9;
            txtTC.KeyPress += txtTC_KeyPress;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(215, 112);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(226, 36);
            txtAdSoyad.TabIndex = 10;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(447, 112);
            txtTelefon.MaxLength = 11;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(211, 36);
            txtTelefon.TabIndex = 11;
            txtTelefon.KeyPress += txtTelefon_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 79);
            label1.Name = "label1";
            label1.Size = new Size(38, 30);
            label1.TabIndex = 12;
            label1.Text = "TC";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(215, 79);
            label2.Name = "label2";
            label2.Size = new Size(106, 30);
            label2.TabIndex = 13;
            label2.Text = "Ad Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(447, 79);
            label3.Name = "label3";
            label3.Size = new Size(84, 30);
            label3.TabIndex = 14;
            label3.Text = "Telefon";
            // 
            // cmbDaireID
            // 
            cmbDaireID.FormattingEnabled = true;
            cmbDaireID.Location = new Point(12, 172);
            cmbDaireID.Name = "cmbDaireID";
            cmbDaireID.Size = new Size(190, 38);
            cmbDaireID.TabIndex = 15;
            // 
            // rbtnAileReisi
            // 
            rbtnAileReisi.AutoSize = true;
            rbtnAileReisi.Location = new Point(227, 176);
            rbtnAileReisi.Name = "rbtnAileReisi";
            rbtnAileReisi.Size = new Size(116, 34);
            rbtnAileReisi.TabIndex = 16;
            rbtnAileReisi.TabStop = true;
            rbtnAileReisi.Text = "Aile Reisi";
            rbtnAileReisi.UseVisualStyleBackColor = true;
            // 
            // rbtnMisafir
            // 
            rbtnMisafir.AutoSize = true;
            rbtnMisafir.Location = new Point(349, 176);
            rbtnMisafir.Name = "rbtnMisafir";
            rbtnMisafir.Size = new Size(96, 34);
            rbtnMisafir.TabIndex = 17;
            rbtnMisafir.TabStop = true;
            rbtnMisafir.Text = "Misafir";
            rbtnMisafir.UseVisualStyleBackColor = true;
            // 
            // dtpGirisTarihi
            // 
            dtpGirisTarihi.Location = new Point(478, 176);
            dtpGirisTarihi.Name = "dtpGirisTarihi";
            dtpGirisTarihi.Size = new Size(348, 36);
            dtpGirisTarihi.TabIndex = 18;
            // 
            // dgvKisiler
            // 
            dgvKisiler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKisiler.Location = new Point(215, 252);
            dgvKisiler.Name = "dgvKisiler";
            dgvKisiler.Size = new Size(611, 329);
            dgvKisiler.TabIndex = 19;
            dgvKisiler.CellClick += dgvKisiler_CellClick;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(21, 252);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(159, 55);
            btnEkle.TabIndex = 20;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(24, 323);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(153, 52);
            btnSil.TabIndex = 21;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(28, 396);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(149, 58);
            btnGuncelle.TabIndex = 22;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(28, 475);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(149, 58);
            btnListele.TabIndex = 23;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // KişiYönetimForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(851, 677);
            Controls.Add(btnListele);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(dgvKisiler);
            Controls.Add(dtpGirisTarihi);
            Controls.Add(rbtnMisafir);
            Controls.Add(rbtnAileReisi);
            Controls.Add(cmbDaireID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTelefon);
            Controls.Add(txtAdSoyad);
            Controls.Add(txtTC);
            Controls.Add(oyunButton);
            Controls.Add(geridönButton);
            Controls.Add(kişiYönetimLabel);
            Font = new Font("Segoe UI", 16F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "KişiYönetimForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KişiYönetimForm";
            Load += KişiYönetimForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKisiler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label kişiYönetimLabel;
        private Button geridönButton;
        private Button oyunButton;
        private TextBox txtTC;
        private TextBox txtAdSoyad;
        private TextBox txtTelefon;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cmbDaireID;
        private RadioButton rbtnAileReisi;
        private RadioButton rbtnMisafir;
        private DateTimePicker dtpGirisTarihi;
        private DataGridView dgvKisiler;
        private Button btnEkle;
        private Button btnSil;
        private Button btnGuncelle;
        private Button btnListele;
    }
}