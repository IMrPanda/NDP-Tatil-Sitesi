namespace TatilSitesi
{
    partial class ayarlarForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ayarlarLabel = new Label();
            rbtnLightMode = new RadioButton();
            rbtnDarkMode = new RadioButton();
            geridönButton = new Button();
            oyunButton = new Button();
            btnUygula = new Button();
            SuspendLayout();
            // 
            // ayarlarLabel
            // 
            ayarlarLabel.AutoSize = true;
            ayarlarLabel.Font = new Font("Rockwell Extra Bold", 35F);
            ayarlarLabel.Location = new Point(108, 56);
            ayarlarLabel.Margin = new Padding(5, 0, 5, 0);
            ayarlarLabel.Name = "ayarlarLabel";
            ayarlarLabel.Size = new Size(230, 55);
            ayarlarLabel.TabIndex = 0;
            ayarlarLabel.Text = "Ayarlar";
            // 
            // rbtnLightMode
            // 
            rbtnLightMode.AutoSize = true;
            rbtnLightMode.Location = new Point(31, 171);
            rbtnLightMode.Name = "rbtnLightMode";
            rbtnLightMode.Size = new Size(159, 34);
            rbtnLightMode.TabIndex = 3;
            rbtnLightMode.TabStop = true;
            rbtnLightMode.Text = "Aydınlık Mod";
            rbtnLightMode.UseVisualStyleBackColor = true;
            // 
            // rbtnDarkMode
            // 
            rbtnDarkMode.AutoSize = true;
            rbtnDarkMode.Location = new Point(31, 211);
            rbtnDarkMode.Name = "rbtnDarkMode";
            rbtnDarkMode.Size = new Size(159, 34);
            rbtnDarkMode.TabIndex = 4;
            rbtnDarkMode.TabStop = true;
            rbtnDarkMode.Text = "Karanlık Mod";
            rbtnDarkMode.UseVisualStyleBackColor = true;
            // 
            // geridönButton
            // 
            geridönButton.Location = new Point(12, 279);
            geridönButton.Name = "geridönButton";
            geridönButton.Size = new Size(119, 45);
            geridönButton.TabIndex = 5;
            geridönButton.Text = "Geri Dön";
            geridönButton.UseVisualStyleBackColor = true;
            geridönButton.Click += GeridönButton_Click;
            // 
            // oyunButton
            // 
            oyunButton.Location = new Point(307, 279);
            oyunButton.Name = "oyunButton";
            oyunButton.Size = new Size(118, 45);
            oyunButton.TabIndex = 10;
            oyunButton.Text = "öhm";
            oyunButton.UseVisualStyleBackColor = true;
            oyunButton.Click += oyunButton_Click;
            // 
            // btnUygula
            // 
            btnUygula.Location = new Point(262, 180);
            btnUygula.Name = "btnUygula";
            btnUygula.Size = new Size(106, 52);
            btnUygula.TabIndex = 11;
            btnUygula.Text = "Uygula";
            btnUygula.UseVisualStyleBackColor = true;
            btnUygula.Click += btnUygula_Click;
            // 
            // ayarlarForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(437, 345);
            Controls.Add(btnUygula);
            Controls.Add(oyunButton);
            Controls.Add(geridönButton);
            Controls.Add(rbtnDarkMode);
            Controls.Add(rbtnLightMode);
            Controls.Add(ayarlarLabel);
            Font = new Font("Segoe UI", 16F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "ayarlarForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ayarlar";
            Load += ayarlarForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ayarlarLabel;
        private RadioButton rbtnLightMode;
        private RadioButton rbtnDarkMode;
        private Button geridönButton;
        private Button oyunButton;
        private Button btnUygula;
    }
}
