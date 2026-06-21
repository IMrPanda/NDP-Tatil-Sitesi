namespace TatilSitesi
{
    partial class DaireYönetimForm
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
            components = new System.ComponentModel.Container();
            MekanYönetimLabel = new Label();
            geridönButton = new Button();
            oyunButton = new Button();
            txtID = new TextBox();
            txtAd = new TextBox();
            txtKonum = new TextBox();
            txtAidat = new TextBox();
            txtOdenen = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnListele = new Button();
            dgvDaireler = new DataGridView();
            daireBindingSource = new BindingSource(components);
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDaireler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)daireBindingSource).BeginInit();
            SuspendLayout();
            // 
            // MekanYönetimLabel
            // 
            MekanYönetimLabel.AutoSize = true;
            MekanYönetimLabel.Font = new Font("Rockwell Extra Bold", 36F);
            MekanYönetimLabel.Location = new Point(17, 9);
            MekanYönetimLabel.Margin = new Padding(9, 0, 9, 0);
            MekanYönetimLabel.Name = "MekanYönetimLabel";
            MekanYönetimLabel.Size = new Size(435, 56);
            MekanYönetimLabel.TabIndex = 1;
            MekanYönetimLabel.Text = "Daire Yönetim";
            // 
            // geridönButton
            // 
            geridönButton.Location = new Point(7, 374);
            geridönButton.Margin = new Padding(5, 6, 5, 6);
            geridönButton.Name = "geridönButton";
            geridönButton.Size = new Size(128, 62);
            geridönButton.TabIndex = 6;
            geridönButton.Text = "Geri Dön";
            geridönButton.UseVisualStyleBackColor = true;
            geridönButton.Click += GeridönButton_Click;
            // 
            // oyunButton
            // 
            oyunButton.Location = new Point(526, 375);
            oyunButton.Name = "oyunButton";
            oyunButton.Size = new Size(145, 57);
            oyunButton.TabIndex = 7;
            oyunButton.Text = "öhm";
            oyunButton.UseVisualStyleBackColor = true;
            oyunButton.Click += oyunButton_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(17, 101);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 36);
            txtID.TabIndex = 8;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(141, 101);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(100, 36);
            txtAd.TabIndex = 9;
            // 
            // txtKonum
            // 
            txtKonum.Location = new Point(271, 101);
            txtKonum.Name = "txtKonum";
            txtKonum.Size = new Size(100, 36);
            txtKonum.TabIndex = 10;
            // 
            // txtAidat
            // 
            txtAidat.Location = new Point(395, 101);
            txtAidat.Name = "txtAidat";
            txtAidat.Size = new Size(100, 36);
            txtAidat.TabIndex = 11;
            // 
            // txtOdenen
            // 
            txtOdenen.Location = new Point(501, 101);
            txtOdenen.Name = "txtOdenen";
            txtOdenen.Size = new Size(100, 36);
            txtOdenen.TabIndex = 12;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(24, 143);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(86, 42);
            btnEkle.TabIndex = 13;
            btnEkle.Text = "ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(24, 198);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(109, 42);
            btnGuncelle.TabIndex = 14;
            btnGuncelle.Text = "güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(24, 257);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(73, 38);
            btnSil.TabIndex = 15;
            btnSil.Text = "sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnListele
            // 
            btnListele.Location = new Point(23, 310);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(87, 37);
            btnListele.TabIndex = 16;
            btnListele.Text = "listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // dgvDaireler
            // 
            dgvDaireler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDaireler.Location = new Point(141, 156);
            dgvDaireler.Name = "dgvDaireler";
            dgvDaireler.Size = new Size(530, 191);
            dgvDaireler.TabIndex = 17;
            dgvDaireler.CellClick += dgvDaireler_CellClick;
            // 
            // daireBindingSource
            // 
            daireBindingSource.DataSource = typeof(Daire);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 68);
            label1.Name = "label1";
            label1.Size = new Size(34, 30);
            label1.TabIndex = 18;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(141, 65);
            label2.Name = "label2";
            label2.Size = new Size(52, 30);
            label2.TabIndex = 19;
            label2.Text = "İsim";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(271, 65);
            label3.Name = "label3";
            label3.Size = new Size(81, 30);
            label3.TabIndex = 20;
            label3.Text = "Konum";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(395, 68);
            label4.Name = "label4";
            label4.Size = new Size(63, 30);
            label4.TabIndex = 21;
            label4.Text = "Aidat";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(501, 65);
            label5.Name = "label5";
            label5.Size = new Size(91, 30);
            label5.TabIndex = 22;
            label5.Text = "Ödenen";
            // 
            // DaireYönetimForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(683, 444);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvDaireler);
            Controls.Add(btnListele);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtOdenen);
            Controls.Add(txtAidat);
            Controls.Add(txtKonum);
            Controls.Add(txtAd);
            Controls.Add(txtID);
            Controls.Add(oyunButton);
            Controls.Add(geridönButton);
            Controls.Add(MekanYönetimLabel);
            Font = new Font("Segoe UI", 16F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "DaireYönetimForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DaireYönetimForm";
            Load += DaireYönetimForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDaireler).EndInit();
            ((System.ComponentModel.ISupportInitialize)daireBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label MekanYönetimLabel;
        private Button geridönButton;
        private Button oyunButton;
        private TextBox txtID;
        private TextBox txtAd;
        private TextBox txtKonum;
        private TextBox txtAidat;
        private TextBox txtOdenen;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnListele;
        private DataGridView dgvDaireler;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private BindingSource daireBindingSource;
    }
}