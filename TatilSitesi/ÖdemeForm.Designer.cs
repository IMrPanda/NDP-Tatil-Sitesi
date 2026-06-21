namespace TatilSitesi
{
    partial class ÖdemeForm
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
            ÖdemeLabel = new Label();
            geridönButton = new Button();
            oyunButton = new Button();
            txtOdemeID = new TextBox();
            txtTutar = new TextBox();
            txtAciklama = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbDaireID = new ComboBox();
            dtpTarih = new DateTimePicker();
            lblToplamOdeme = new Label();
            dgvOdemeler = new DataGridView();
            btnListele = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnEkle = new Button();
            btnToplamGetir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).BeginInit();
            SuspendLayout();
            // 
            // ÖdemeLabel
            // 
            ÖdemeLabel.AutoSize = true;
            ÖdemeLabel.Font = new Font("Rockwell Extra Bold", 36F);
            ÖdemeLabel.Location = new Point(24, 18);
            ÖdemeLabel.Margin = new Padding(9, 0, 9, 0);
            ÖdemeLabel.Name = "ÖdemeLabel";
            ÖdemeLabel.Size = new Size(388, 56);
            ÖdemeLabel.TabIndex = 1;
            ÖdemeLabel.Text = "Borç-Ödeme";
            // 
            // geridönButton
            // 
            geridönButton.Location = new Point(14, 548);
            geridönButton.Margin = new Padding(5, 6, 5, 6);
            geridönButton.Name = "geridönButton";
            geridönButton.Size = new Size(167, 59);
            geridönButton.TabIndex = 6;
            geridönButton.Text = "Geri Dön";
            geridönButton.UseVisualStyleBackColor = true;
            geridönButton.Click += GeridönButton_Click;
            // 
            // oyunButton
            // 
            oyunButton.Location = new Point(767, 550);
            oyunButton.Name = "oyunButton";
            oyunButton.Size = new Size(145, 57);
            oyunButton.TabIndex = 9;
            oyunButton.Text = "öhm";
            oyunButton.UseVisualStyleBackColor = true;
            oyunButton.Click += oyunButton_Click;
            // 
            // txtOdemeID
            // 
            txtOdemeID.Location = new Point(24, 116);
            txtOdemeID.Name = "txtOdemeID";
            txtOdemeID.Size = new Size(130, 36);
            txtOdemeID.TabIndex = 10;
            // 
            // txtTutar
            // 
            txtTutar.Location = new Point(160, 116);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(134, 36);
            txtTutar.TabIndex = 11;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(300, 116);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(135, 36);
            txtAciklama.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 83);
            label1.Name = "label1";
            label1.Size = new Size(57, 30);
            label1.TabIndex = 13;
            label1.Text = "Borç";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(160, 83);
            label2.Name = "label2";
            label2.Size = new Size(86, 30);
            label2.TabIndex = 14;
            label2.Text = "Ödeme";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(303, 84);
            label3.Name = "label3";
            label3.Size = new Size(99, 30);
            label3.TabIndex = 15;
            label3.Text = "Açıklama";
            // 
            // cmbDaireID
            // 
            cmbDaireID.FormattingEnabled = true;
            cmbDaireID.Location = new Point(24, 180);
            cmbDaireID.Name = "cmbDaireID";
            cmbDaireID.Size = new Size(130, 38);
            cmbDaireID.TabIndex = 16;
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(186, 182);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(349, 36);
            dtpTarih.TabIndex = 17;
            // 
            // lblToplamOdeme
            // 
            lblToplamOdeme.AutoSize = true;
            lblToplamOdeme.Location = new Point(552, 187);
            lblToplamOdeme.Name = "lblToplamOdeme";
            lblToplamOdeme.Size = new Size(163, 30);
            lblToplamOdeme.TabIndex = 18;
            lblToplamOdeme.Text = "Toplam Ödeme";
            // 
            // dgvOdemeler
            // 
            dgvOdemeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOdemeler.Location = new Point(205, 256);
            dgvOdemeler.Name = "dgvOdemeler";
            dgvOdemeler.Size = new Size(707, 269);
            dgvOdemeler.TabIndex = 19;
            dgvOdemeler.CellClick += dgvOdemeler_CellClick;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(21, 467);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(149, 58);
            btnListele.TabIndex = 27;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(21, 388);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(149, 58);
            btnGuncelle.TabIndex = 26;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(17, 315);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(153, 52);
            btnSil.TabIndex = 25;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(14, 244);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(159, 55);
            btnEkle.TabIndex = 24;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnToplamGetir
            // 
            btnToplamGetir.Location = new Point(552, 116);
            btnToplamGetir.Name = "btnToplamGetir";
            btnToplamGetir.Size = new Size(180, 56);
            btnToplamGetir.TabIndex = 28;
            btnToplamGetir.Text = "Toplam Ödeme";
            btnToplamGetir.UseVisualStyleBackColor = true;
            btnToplamGetir.Click += btnToplamGetir_Click;
            // 
            // ÖdemeForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 622);
            Controls.Add(btnToplamGetir);
            Controls.Add(btnListele);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(dgvOdemeler);
            Controls.Add(lblToplamOdeme);
            Controls.Add(dtpTarih);
            Controls.Add(cmbDaireID);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAciklama);
            Controls.Add(txtTutar);
            Controls.Add(txtOdemeID);
            Controls.Add(oyunButton);
            Controls.Add(geridönButton);
            Controls.Add(ÖdemeLabel);
            Font = new Font("Segoe UI", 16F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "ÖdemeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ÖdemeForm";
            Load += ÖdemeForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ÖdemeLabel;
        private Button geridönButton;
        private Button oyunButton;
        private TextBox txtOdemeID;
        private TextBox txtTutar;
        private TextBox txtAciklama;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cmbDaireID;
        private DateTimePicker dtpTarih;
        private Label lblToplamOdeme;
        private DataGridView dgvOdemeler;
        private Button btnListele;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnEkle;
        private Button btnToplamGetir;
    }
}