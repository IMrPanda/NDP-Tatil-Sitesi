namespace TatilSitesi
{
    partial class SosyalTesislerForm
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
            SosyalTesislerLabel = new Label();
            geridönButton = new Button();
            oyunButton = new Button();
            cmbDaireID = new ComboBox();
            cmbKisiler = new ComboBox();
            rbtnHavuz = new RadioButton();
            rbtnFitness = new RadioButton();
            btnKullandir = new Button();
            txtSonuc = new TextBox();
            SuspendLayout();
            // 
            // SosyalTesislerLabel
            // 
            SosyalTesislerLabel.AutoSize = true;
            SosyalTesislerLabel.Font = new Font("Rockwell Extra Bold", 36F);
            SosyalTesislerLabel.Location = new Point(206, 196);
            SosyalTesislerLabel.Margin = new Padding(9, 0, 9, 0);
            SosyalTesislerLabel.Name = "SosyalTesislerLabel";
            SosyalTesislerLabel.Size = new Size(446, 56);
            SosyalTesislerLabel.TabIndex = 1;
            SosyalTesislerLabel.Text = "Sosyal Tesisler";
            // 
            // geridönButton
            // 
            geridönButton.Location = new Point(5, 195);
            geridönButton.Margin = new Padding(5, 6, 5, 6);
            geridönButton.Name = "geridönButton";
            geridönButton.Size = new Size(154, 70);
            geridönButton.TabIndex = 6;
            geridönButton.Text = "Geri Dön";
            geridönButton.UseVisualStyleBackColor = true;
            geridönButton.Click += GeridönButton_Click;
            // 
            // oyunButton
            // 
            oyunButton.Location = new Point(700, 195);
            oyunButton.Name = "oyunButton";
            oyunButton.Size = new Size(164, 61);
            oyunButton.TabIndex = 8;
            oyunButton.Text = "öhm";
            oyunButton.UseVisualStyleBackColor = true;
            oyunButton.Click += oyunButton_Click;
            // 
            // cmbDaireID
            // 
            cmbDaireID.FormattingEnabled = true;
            cmbDaireID.Location = new Point(10, 24);
            cmbDaireID.Name = "cmbDaireID";
            cmbDaireID.Size = new Size(121, 38);
            cmbDaireID.TabIndex = 9;
            cmbDaireID.SelectedIndexChanged += cmbDaireID_SelectedIndexChanged;
            // 
            // cmbKisiler
            // 
            cmbKisiler.FormattingEnabled = true;
            cmbKisiler.Location = new Point(152, 24);
            cmbKisiler.Name = "cmbKisiler";
            cmbKisiler.Size = new Size(121, 38);
            cmbKisiler.TabIndex = 10;
            // 
            // rbtnHavuz
            // 
            rbtnHavuz.AutoSize = true;
            rbtnHavuz.Location = new Point(307, 29);
            rbtnHavuz.Name = "rbtnHavuz";
            rbtnHavuz.Size = new Size(91, 34);
            rbtnHavuz.TabIndex = 11;
            rbtnHavuz.TabStop = true;
            rbtnHavuz.Text = "Havuz";
            rbtnHavuz.UseVisualStyleBackColor = true;
            // 
            // rbtnFitness
            // 
            rbtnFitness.AutoSize = true;
            rbtnFitness.Location = new Point(404, 29);
            rbtnFitness.Name = "rbtnFitness";
            rbtnFitness.Size = new Size(96, 34);
            rbtnFitness.TabIndex = 12;
            rbtnFitness.TabStop = true;
            rbtnFitness.Text = "Fitness";
            rbtnFitness.UseVisualStyleBackColor = true;
            // 
            // btnKullandir
            // 
            btnKullandir.Location = new Point(526, 27);
            btnKullandir.Name = "btnKullandir";
            btnKullandir.Size = new Size(138, 36);
            btnKullandir.TabIndex = 13;
            btnKullandir.Text = "Kullan";
            btnKullandir.UseVisualStyleBackColor = true;
            btnKullandir.Click += btnKullandir_Click;
            // 
            // txtSonuc
            // 
            txtSonuc.Location = new Point(5, 112);
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.Size = new Size(659, 36);
            txtSonuc.TabIndex = 14;
            // 
            // SosyalTesislerForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(876, 271);
            Controls.Add(txtSonuc);
            Controls.Add(btnKullandir);
            Controls.Add(rbtnFitness);
            Controls.Add(rbtnHavuz);
            Controls.Add(cmbKisiler);
            Controls.Add(cmbDaireID);
            Controls.Add(oyunButton);
            Controls.Add(SosyalTesislerLabel);
            Controls.Add(geridönButton);
            Font = new Font("Segoe UI", 16F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "SosyalTesislerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SosyalTesislerForm";
            Load += SosyalTesislerForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label SosyalTesislerLabel;
        private Button geridönButton;
        private Button oyunButton;
        private ComboBox cmbDaireID;
        private ComboBox cmbKisiler;
        private RadioButton rbtnHavuz;
        private RadioButton rbtnFitness;
        private Button btnKullandir;
        private TextBox txtSonuc;
    }
}