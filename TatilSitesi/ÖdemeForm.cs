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
    public partial class ÖdemeForm : Form
    {
        private Form oncekiForm;
        GameForm gameForm;
        OdemeIslemleri odemeIslem = new OdemeIslemleri();
        DaireIslemleri daireIslem = new DaireIslemleri();

        public ÖdemeForm(Form anaForm, int daireID = -1, float aidat = 0, float odenenToplam = 0)
        {
            InitializeComponent();
            oncekiForm = anaForm;

            // Eğer daireID verilmişse, o daireyi seç ve bilgileri göster
            if (daireID != -1)
            {
                cmbDaireID.SelectedValue = daireID;
                txtOdemeID.Text = $"Aidat: {aidat} TL";
                txtTutar.Text = odenenToplam.ToString();
            }
        }

        public void FormAc()
        {
            this.Show();
        }

        public void FormKapat()
        {
            this.Close();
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

        private void ÖdemeForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
            daireIslem.DaireleriYukle();
            cmbDaireID.DataSource = daireIslem.Listele();
            cmbDaireID.DisplayMember = "Ad";
            cmbDaireID.ValueMember = "ID";

            odemeIslem.OdemeleriYukle();
            dgvOdemeler.DataSource = odemeIslem.Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                int daireID = Convert.ToInt32(cmbDaireID.SelectedValue);
                float tutar = float.Parse(txtTutar.Text);

                // Ödeme ekle
                Odeme odeme = new Odeme(
                    Convert.ToInt32(txtOdemeID.Text),
                    daireID,
                    tutar,
                    dtpTarih.Value,
                    txtAciklama.Text
                );

                odemeIslem.OdemeEkle(odeme);

                // Dairenin ödenen tutarını güncelle
                var daire = daireIslem.Listele().FirstOrDefault(d => d.ID == daireID);
                if (daire != null)
                {
                    daire.OdenenToplam += tutar;
                    daireIslem.DaireGuncelle(daire);
                }

                MessageBox.Show("Ödeme eklendi ve daire bilgisi güncellendi!");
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
                int id = Convert.ToInt32(txtOdemeID.Text);
                odemeIslem.OdemeSil(id);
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
            dgvOdemeler.DataSource = null;
            dgvOdemeler.DataSource = odemeIslem.Listele();
        }

        private void btnToplamGetir_Click(object sender, EventArgs e)
        {
            try
            {
                int daireID = Convert.ToInt32(cmbDaireID.SelectedValue);
                float toplam = odemeIslem.ToplamOdemeGetir(daireID);
                lblToplamOdeme.Text = $"Toplam Ödeme: {toplam} TL";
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
                Odeme odeme = new Odeme(
                    Convert.ToInt32(txtOdemeID.Text),
                    Convert.ToInt32(cmbDaireID.SelectedValue),
                    float.Parse(txtTutar.Text),
                    dtpTarih.Value,
                    txtAciklama.Text
                );

                odemeIslem.OdemeGuncelle(odeme);
                MessageBox.Show("Güncellendi!");
                TemizleVeYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        private void TemizleVeYenile()
        {
            txtOdemeID.Clear();
            txtTutar.Clear();
            txtAciklama.Clear();
            lblToplamOdeme.Text = "Toplam Ödeme: -";

            odemeIslem.OdemeleriYukle();
            dgvOdemeler.DataSource = null;
            dgvOdemeler.DataSource = odemeIslem.Listele();
        }

        private void dgvOdemeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Seçilen satırın bilgilerini form kontrollerine aktar
            if (e.RowIndex < 0)
                return; // Sütun başlığına tıklanmış, işlem yapma

            DataGridViewRow satir = dgvOdemeler.Rows[e.RowIndex];


            txtOdemeID.Text = satir.Cells["OdemeID"].Value?.ToString();
            txtAciklama.Text = satir.Cells["Aciklama"].Value?.ToString();
            txtTutar.Text = satir.Cells["Tutar"].Value?.ToString();
            dtpTarih.Value = Convert.ToDateTime(satir.Cells["Tarih"].Value);
            cmbDaireID.SelectedValue = Convert.ToInt32(satir.Cells["DaireID"].Value);

        }
    }
}
