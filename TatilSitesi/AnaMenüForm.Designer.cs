namespace TatilSitesi
{
    partial class anaMenüForm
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
            label1 = new Label();
            KişiYönetimButton = new Button();
            MekanButton = new Button();
            ÖdemeButton = new Button();
            SosyalTesisButton = new Button();
            ayarlarButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Rockwell Extra Bold", 36F);
            label1.Location = new Point(50, 35);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(322, 56);
            label1.TabIndex = 0;
            label1.Text = "Tatil Sitesi";
            // 
            // KişiYönetimButton
            // 
            KişiYönetimButton.Location = new Point(50, 122);
            KişiYönetimButton.Name = "KişiYönetimButton";
            KişiYönetimButton.Size = new Size(310, 67);
            KişiYönetimButton.TabIndex = 1;
            KişiYönetimButton.Text = "Kişi Yönetimi";
            KişiYönetimButton.UseVisualStyleBackColor = true;
            KişiYönetimButton.Click += KişiYönetimButton_Click;
            // 
            // MekanButton
            // 
            MekanButton.Location = new Point(397, 122);
            MekanButton.Name = "MekanButton";
            MekanButton.Size = new Size(310, 67);
            MekanButton.TabIndex = 2;
            MekanButton.Text = "Mekan Yönetimi";
            MekanButton.UseVisualStyleBackColor = true;
            MekanButton.Click += MekanButton_Click;
            // 
            // ÖdemeButton
            // 
            ÖdemeButton.Location = new Point(50, 237);
            ÖdemeButton.Name = "ÖdemeButton";
            ÖdemeButton.Size = new Size(310, 67);
            ÖdemeButton.TabIndex = 3;
            ÖdemeButton.Text = "Borç-Ödeme Yönetimi";
            ÖdemeButton.UseVisualStyleBackColor = true;
            ÖdemeButton.Click += ÖdemeButton_Click;
            // 
            // SosyalTesisButton
            // 
            SosyalTesisButton.Location = new Point(397, 237);
            SosyalTesisButton.Name = "SosyalTesisButton";
            SosyalTesisButton.Size = new Size(310, 67);
            SosyalTesisButton.TabIndex = 4;
            SosyalTesisButton.Text = "Sosyal Tesis Yönetimi";
            SosyalTesisButton.UseVisualStyleBackColor = true;
            SosyalTesisButton.Click += SosyalTesisButton_Click;
            // 
            // ayarlarButton
            // 
            ayarlarButton.Location = new Point(225, 348);
            ayarlarButton.Name = "ayarlarButton";
            ayarlarButton.Size = new Size(310, 67);
            ayarlarButton.TabIndex = 5;
            ayarlarButton.Text = "Ayarlar";
            ayarlarButton.UseVisualStyleBackColor = true;
            ayarlarButton.Click += AyarlarButton_Click;
            // 
            // anaMenüForm
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(815, 488);
            Controls.Add(ayarlarButton);
            Controls.Add(SosyalTesisButton);
            Controls.Add(ÖdemeButton);
            Controls.Add(MekanButton);
            Controls.Add(KişiYönetimButton);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 16F);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(5, 6, 5, 6);
            MaximizeBox = false;
            Name = "anaMenüForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TATİL SİTESİ YÖNETİMİ";
            Load += anaMenüForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button KişiYönetimButton;
        private Button MekanButton;
        private Button ÖdemeButton;
        private Button SosyalTesisButton;
        private Button ayarlarButton;
    }
}
