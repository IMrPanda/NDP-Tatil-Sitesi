using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TatilSitesi._ndp_proje_yariyil2.Helpers;


namespace TatilSitesi
{
    public partial class KişiYönetimForm : Form
    {
        private Form oncekiForm;
        GameForm gameForm;
        OturanIslemleri kisiIslem = new OturanIslemleri();
        DaireIslemleri daireIslem = new DaireIslemleri();

        public KişiYönetimForm(Form anaForm)
        {
            InitializeComponent();
            oncekiForm = anaForm;
        }

        public void OncekiFormaDon()
        {
            FormHelpers.OncekiFormaDon(this);
        }

        private void GeridönButton_Click(object sender, EventArgs e)
        {
            OncekiFormaDon();
        }

        private void oyunButton_Click(object sender, EventArgs e)
        {
            if (gameForm == null || gameForm.IsDisposed)
            {
                gameForm = new GameForm();
                gameForm.FormClosed += (s, args) => oyunButton.Enabled = true;
                gameForm.Show();
                oyunButton.Enabled = false;
            }
            else
            {
                gameForm.Focus();
            }
        }

        private void KişiYönetimForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
            // DaireID’leri ComboBox’a yükle
            daireIslem.DaireleriYukle();
            cmbDaireID.DataSource = daireIslem.Listele();
            cmbDaireID.DisplayMember = "Ad";
            cmbDaireID.ValueMember = "ID";

            kisiIslem.OturanlariYukle();
            dgvKisiler.DataSource = kisiIslem.Listele();
            dgvKisiler.CellClick += dgvKisiler_CellClick;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {

            string yeniTC = txtTC.Text.Trim();
            int secilenDaireID = Convert.ToInt32(cmbDaireID.SelectedValue);

            if (kisiIslem.Listele().Any(k => k.TCNo == yeniTC))
            {
                MessageBox.Show("Bu TC numarası zaten kayıtlı! Lütfen farklı bir TC girin.");
                return;
            }

            if (rbtnAileReisi.Checked)
            {
                bool zatenVar = kisiIslem
                    .DaireyeGoreListele(secilenDaireID)
                    .Any(k => k is AileReisi);

                if (zatenVar)
                {
                    MessageBox.Show("Bu dairede zaten bir Aile Reisi var!");
                    return;
                }
            }


            try
            {

                Oturan kisi;

                if (rbtnAileReisi.Checked)
                    kisi = new AileReisi(txtTC.Text, txtAdSoyad.Text, txtTelefon.Text,
                        Convert.ToInt32(cmbDaireID.SelectedValue), dtpGirisTarihi.Value);
                else
                    kisi = new Misafir(txtTC.Text, txtAdSoyad.Text, txtTelefon.Text,
                        Convert.ToInt32(cmbDaireID.SelectedValue), dtpGirisTarihi.Value);

                kisiIslem.OturanEkle(kisi);
                MessageBox.Show("Kişi eklendi!");
                TemizleVeYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {

                string guncelTC = txtTC.Text.Trim();
                int secilenDaireID = Convert.ToInt32(cmbDaireID.SelectedValue);

                // Eğer güncellenmek istenen kişi Aile Reisi olacaksa
                if (rbtnAileReisi.Checked)
                {
                    // Seçili dairede, bu kişiden farklı bir Aile Reisi var mı?
                    bool zatenVar = kisiIslem
                        .DaireyeGoreListele(secilenDaireID)
                        .Any(k => k is AileReisi && k.TCNo != guncelTC);

                    if (zatenVar)
                    {
                        MessageBox.Show("Bu dairede zaten başka bir Aile Reisi var!");
                        return;
                    }
                }


                Oturan kisi;

                if (rbtnAileReisi.Checked)
                    kisi = new AileReisi(txtTC.Text, txtAdSoyad.Text, txtTelefon.Text,
                        Convert.ToInt32(cmbDaireID.SelectedValue), dtpGirisTarihi.Value);
                else
                    kisi = new Misafir(txtTC.Text, txtAdSoyad.Text, txtTelefon.Text,
                        Convert.ToInt32(cmbDaireID.SelectedValue), dtpGirisTarihi.Value);

                kisiIslem.OturanGuncelle(kisi);
                MessageBox.Show("Güncellendi!");
                TemizleVeYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                kisiIslem.OturanSil(txtTC.Text);
                MessageBox.Show("Silindi!");
                TemizleVeYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            dgvKisiler.DataSource = null;
            dgvKisiler.DataSource = kisiIslem.Listele();
        }
        private void TemizleVeYenile()
        {
            txtTC.Clear();
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            rbtnAileReisi.Checked = true;
            dtpGirisTarihi.Value = DateTime.Now;

            kisiIslem.OturanlariYukle();
            dgvKisiler.DataSource = null;
            dgvKisiler.DataSource = kisiIslem.Listele();
        }

        private void dgvKisiler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            
            // Seçilen satırın bilgilerini form kontrollerine aktar
            if (e.RowIndex < 0)
                return; // Sütun başlığına tıklanmış, işlem yapma

            DataGridViewRow satir = dgvKisiler.Rows[e.RowIndex];
       

            txtTC.Text = satir.Cells["TCNo"].Value?.ToString();
            txtAdSoyad.Text = satir.Cells["AdSoyad"].Value?.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value?.ToString();
            cmbDaireID.SelectedValue = Convert.ToInt32(satir.Cells["DaireID"].Value);
            dtpGirisTarihi.Value = Convert.ToDateTime(satir.Cells["GirisTarihi"].Value);

            // Kişi tipini belirleme
            var kisi = satir.DataBoundItem as Oturan;
            if (kisi != null)
            {
                rbtnAileReisi.Checked = kisi is AileReisi;
                rbtnMisafir.Checked = kisi is Misafir;
            }
        }

        private void txtTC_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtTelefon_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
