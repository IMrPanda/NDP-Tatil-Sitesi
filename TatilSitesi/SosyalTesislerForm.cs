using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TatilSitesi._ndp_proje_yariyil2.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;


namespace TatilSitesi
{
    public partial class SosyalTesislerForm : Form
    {
        private Form oncekiForm;
        GameForm gameForm;
        DaireIslemleri daireIslem = new DaireIslemleri();
        OturanIslemleri oturanIslem = new OturanIslemleri();
        OdemeIslemleri odemeIslem = new OdemeIslemleri();
        TesisKullanimiIslemleri tesisIslem = new TesisKullanimiIslemleri();

        List<Oturan> seciliDaireninKisileri = new List<Oturan>();

        public SosyalTesislerForm(Form anaForm)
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

        private void SosyalTesislerForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
            daireIslem.DaireleriYukle();
            cmbDaireID.DataSource = daireIslem.Listele();
            cmbDaireID.DisplayMember = "Ad";
            cmbDaireID.ValueMember = "ID";

            oturanIslem.OturanlariYukle();
            odemeIslem.OdemeleriYukle();
        }

        private void cmbDaireID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDaireID.SelectedValue is int daireID)
            {
                seciliDaireninKisileri = oturanIslem.DaireyeGoreListele(daireID);
                cmbKisiler.DataSource = seciliDaireninKisileri;
                cmbKisiler.DisplayMember = "AdSoyad";
                cmbKisiler.ValueMember = "TCNo";
            }
        }

        private void btnKullandir_Click(object sender, EventArgs e)
        {
            if (cmbDaireID.SelectedValue == null || cmbKisiler.SelectedValue == null)
                return;

            int daireID = Convert.ToInt32(cmbDaireID.SelectedValue);
            Daire daire = daireIslem.DaireGetir(daireID);

            // Güncel aidat borcunu ödemelere göre güncelle  
            float odenen = odemeIslem.ToplamOdemeGetir(daireID);
            daire.OdenenToplam = odenen;

            string adSoyad = ((Oturan)cmbKisiler.SelectedItem).AdSoyad;
            string tesis = rbtnHavuz.Checked ? "Havuz" : "Fitness";

            tesisIslem.TesisKullanimiKaydet(daire, adSoyad, tesis);

            string mesaj = daire.BorcuVarMi()
                ? $"{adSoyad} {tesis} kullanmak istedi. BORÇ VAR → KULLANDIRILMADI"
                : $"{adSoyad} {tesis} kullanmak istedi. Borç yok → KULLANDIRILDI";

            txtSonuc.Text = mesaj;
            MessageBox.Show("Log atıldı!");
        }
       }
}
