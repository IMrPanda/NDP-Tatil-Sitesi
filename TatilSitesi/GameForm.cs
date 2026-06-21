using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TatilSitesi
{
    public partial class GameForm : Form
    {
        decimal bakiye = 0;
        Random rnd = new Random();
        private bool isMouseDown = false;

        public GameForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Width = 400;
            this.Height = 300;
            this.Text = "Slot Makinesi";

            InitControls();
        }

        private void InitControls()
        {
            // === Başlangıç Paneli ===
            pnlBaslangic = new Panel() { Dock = DockStyle.Fill };
            lblBaslik = new Label() { Text = "Başlangıç Bakiyenizi Girin:", AutoSize = true, Top = 30, Left = 100 };
            txtBaslangicPara = new TextBox() { Top = 60, Left = 100, Width = 150 };
            btnBasla = new Button() { Text = "Başla", Top = 100, Left = 100 };
            btnBasla.Click += BtnBasla_Click;

            pnlBaslangic.Controls.AddRange(new Control[] { lblBaslik, txtBaslangicPara, btnBasla });
            this.Controls.Add(pnlBaslangic);

            // === Oyun Paneli ===
            pnlOyun = new Panel() { Dock = DockStyle.Fill, Visible = false };

            lblBakiye = new Label() { Text = "Bakiye: ₺0", Top = 10, Left = 10, AutoSize = true };
            txtBahis = new TextBox() { Top = 40, Left = 10, Width = 100 };
            btnSlotCevir = new Button() { Text = "Çevir", Top = 40, Left = 120 };
            btnSlotCevir.Click += BtnSlotCevir_Click;

            lblSlot1 = new Label() { Text = "❓", Font = new Font("Segoe UI", 15), Top = 80, Left = 30, Width = 50 };
            lblSlot2 = new Label() { Text = "❓", Font = new Font("Segoe UI", 15), Top = 80, Left = 90, Width = 50 };
            lblSlot3 = new Label() { Text = "❓", Font = new Font("Segoe UI", 15), Top = 80, Left = 150, Width = 50 };

            lblSonuc = new Label() { Text = "", Top = 140, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            pnlOyun.Controls.AddRange(new Control[] { lblBakiye, txtBahis, btnSlotCevir, lblSlot1, lblSlot2, lblSlot3, lblSonuc });
            this.Controls.Add(pnlOyun);
        }

        private void BtnBasla_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtBaslangicPara.Text, out decimal girisPara) && girisPara > 0)
            {
                bakiye = girisPara;
                lblBakiye.Text = $"Bakiye: ₺{bakiye}";
                pnlBaslangic.Visible = false;
                pnlOyun.Visible = true;
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir para miktarı girin.");
            }
        }

        private void BtnSlotCevir_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtBahis.Text, out decimal bahis) || bahis <= 0)
            {
                MessageBox.Show("Geçerli bir bahis girin.");
                return;
            }

            if (bahis > bakiye)
            {
                MessageBox.Show("Yetersiz bakiye.");
                return;
            }

            txtBahis.Enabled = false;
            btnSlotCevir.Enabled = false;

            int s1 = rnd.Next(1, 6);
            int s2 = rnd.Next(1, 6);
            int s3 = rnd.Next(1, 6);

            lblSlot1.Text = s1.ToString();
            lblSlot2.Text = s2.ToString();
            lblSlot3.Text = s3.ToString();

            decimal kazanc = 0;

            if (s1 == s2 && s2 == s3)
                kazanc = bahis * 10;
            else if (s1 == s2 || s1 == s3 || s2 == s3)
                kazanc = bahis * 2;
            else
                kazanc = -bahis;

            bakiye += kazanc;
            lblBakiye.Text = $"Bakiye: ₺{bakiye}";

            lblSonuc.Text = kazanc >= 0
                ? $"Tebrikler! Kazandınız: ₺{kazanc}"
                : $"Kaybettiniz: ₺{-kazanc}";

            txtBahis.Enabled = true;
            btnSlotCevir.Enabled = true;
        }


        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Oyunu kapatmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
            {
                e.Cancel = true; // Formun kapanmasını engelle
            }
        }

    }
}
