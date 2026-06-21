namespace TatilSitesi
{
    partial class GameForm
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
            pnlOyun = new Panel();
            lblSlot3 = new Label();
            lblSlot2 = new Label();
            lblSlot1 = new Label();
            lblSonuc = new Label();
            btnSlotCevir = new Button();
            txtBahis = new TextBox();
            lblBakiye = new Label();
            lblBaslik = new Label();
            txtBaslangicPara = new TextBox();
            btnBasla = new Button();
            pnlBaslangic = new Panel();
            pnlOyun.SuspendLayout();
            pnlBaslangic.SuspendLayout();
            SuspendLayout();
            // 
            // pnlOyun
            // 
            pnlOyun.Controls.Add(lblSlot3);
            pnlOyun.Controls.Add(lblSlot2);
            pnlOyun.Controls.Add(lblSlot1);
            pnlOyun.Controls.Add(lblSonuc);
            pnlOyun.Controls.Add(btnSlotCevir);
            pnlOyun.Controls.Add(txtBahis);
            pnlOyun.Controls.Add(lblBakiye);
            pnlOyun.Location = new Point(66, 21);
            pnlOyun.Name = "pnlOyun";
            pnlOyun.Size = new Size(315, 178);
            pnlOyun.TabIndex = 1;
            pnlOyun.Visible = false;
            // 
            // lblSlot3
            // 
            lblSlot3.AutoSize = true;
            lblSlot3.Font = new Font("Segoe UI", 15F);
            lblSlot3.Location = new Point(229, 23);
            lblSlot3.Name = "lblSlot3";
            lblSlot3.Size = new Size(65, 28);
            lblSlot3.TabIndex = 6;
            lblSlot3.Text = "label3";
            // 
            // lblSlot2
            // 
            lblSlot2.AutoSize = true;
            lblSlot2.Font = new Font("Segoe UI", 15F);
            lblSlot2.Location = new Point(177, 24);
            lblSlot2.Name = "lblSlot2";
            lblSlot2.Size = new Size(65, 28);
            lblSlot2.TabIndex = 5;
            lblSlot2.Text = "label2";
            // 
            // lblSlot1
            // 
            lblSlot1.AutoSize = true;
            lblSlot1.Font = new Font("Segoe UI", 15F);
            lblSlot1.Location = new Point(125, 24);
            lblSlot1.Name = "lblSlot1";
            lblSlot1.Size = new Size(65, 28);
            lblSlot1.TabIndex = 4;
            lblSlot1.Text = "label1";
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 15F);
            lblSonuc.Location = new Point(177, 92);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(65, 28);
            lblSonuc.TabIndex = 3;
            lblSonuc.Text = "label1";
            // 
            // btnSlotCevir
            // 
            btnSlotCevir.Location = new Point(24, 93);
            btnSlotCevir.Name = "btnSlotCevir";
            btnSlotCevir.Size = new Size(75, 23);
            btnSlotCevir.TabIndex = 2;
            btnSlotCevir.Text = "button1";
            btnSlotCevir.UseVisualStyleBackColor = true;
            btnSlotCevir.Click += BtnSlotCevir_Click;
            // 
            // txtBahis
            // 
            txtBahis.Location = new Point(24, 53);
            txtBahis.Name = "txtBahis";
            txtBahis.Size = new Size(100, 23);
            txtBahis.TabIndex = 1;
            // 
            // lblBakiye
            // 
            lblBakiye.AutoSize = true;
            lblBakiye.Location = new Point(24, 24);
            lblBakiye.Name = "lblBakiye";
            lblBakiye.Size = new Size(38, 15);
            lblBakiye.TabIndex = 0;
            lblBakiye.Text = "label1";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(19, 21);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(143, 15);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Başlangıç Bakiyenizi Girin:";
            // 
            // txtBaslangicPara
            // 
            txtBaslangicPara.Location = new Point(19, 54);
            txtBaslangicPara.Name = "txtBaslangicPara";
            txtBaslangicPara.Size = new Size(100, 23);
            txtBaslangicPara.TabIndex = 1;
            // 
            // btnBasla
            // 
            btnBasla.Location = new Point(19, 95);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(75, 23);
            btnBasla.TabIndex = 2;
            btnBasla.Text = "Başla";
            btnBasla.UseVisualStyleBackColor = true;
            btnBasla.Click += BtnBasla_Click;
            // 
            // pnlBaslangic
            // 
            pnlBaslangic.Controls.Add(pnlOyun);
            pnlBaslangic.Controls.Add(btnBasla);
            pnlBaslangic.Controls.Add(txtBaslangicPara);
            pnlBaslangic.Controls.Add(lblBaslik);
            pnlBaslangic.Dock = DockStyle.Fill;
            pnlBaslangic.Location = new Point(0, 0);
            pnlBaslangic.Name = "pnlBaslangic";
            pnlBaslangic.Size = new Size(452, 238);
            pnlBaslangic.TabIndex = 0;
            pnlBaslangic.Visible = false;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 238);
            Controls.Add(pnlBaslangic);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "GameForm";
            Text = "GameForm";
            FormClosing += GameForm_FormClosing;
            pnlOyun.ResumeLayout(false);
            pnlOyun.PerformLayout();
            pnlBaslangic.ResumeLayout(false);
            pnlBaslangic.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlOyun;
        private Label lblSlot3;
        private Label lblSlot2;
        private Label lblSlot1;
        private Label lblSonuc;
        private Button btnSlotCevir;
        private TextBox txtBahis;
        private Label lblBakiye;
        private Label lblBaslik;
        private TextBox txtBaslangicPara;
        private Button btnBasla;
        private Panel pnlBaslangic;
    }
}