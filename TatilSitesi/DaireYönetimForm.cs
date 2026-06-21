using TatilSitesi._ndp_proje_yariyil2.Helpers;

namespace TatilSitesi
{
    public partial class DaireYönetimForm : Form
    {
        private Form oncekiForm;
        GameForm gameForm;
        DaireIslemleri daireIslem = new DaireIslemleri();
        public DaireYönetimForm(Form anaForm)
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

        private void DaireYönetimForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
            daireIslem.DaireleriYukle();
            dgvDaireler.DataSource = null;
            dgvDaireler.DataSource = daireIslem.Listele();
            dgvDaireler.CellClick += dgvDaireler_CellClick;

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {

            int yeniID = Convert.ToInt32(txtID.Text);

            if (daireIslem.Listele().Any(d => d.ID == yeniID))
            {
                MessageBox.Show("Bu ID zaten var! Lütfen benzersiz bir ID girin.");
                return;
            }

            if (dgvDaireler.SelectedRows.Count > 0)
            {
                var selectedRow = dgvDaireler.SelectedRows[0];
                int daireID = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                float aidat = Convert.ToSingle(selectedRow.Cells["Aidat"].Value);
                float odenen = Convert.ToSingle(selectedRow.Cells["OdenenToplam"].Value);

                ÖdemeForm odemeForm = new ÖdemeForm(this, daireID, aidat, odenen);
                odemeForm.Show();
            }
            else
            {
                MessageBox.Show("Lütfen ödeme yapılacak bir daire seçin.");
            }

            try
            {
                Daire daire = new Daire(
                    Convert.ToInt32(txtID.Text),
                    txtAd.Text,
                    txtKonum.Text,
                    float.Parse(txtAidat.Text),
                    float.Parse(txtOdenen.Text)
                );

                daireIslem.DaireEkle(daire);
                MessageBox.Show("Daire eklendi!");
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
                MessageBox.Show("Seçilen ID: " + txtID.Text);

                Daire daire = new Daire(
                    Convert.ToInt32(txtID.Text),
                    txtAd.Text,
                    txtKonum.Text,
                    float.Parse(txtAidat.Text),
                    float.Parse(txtOdenen.Text)
                );

                daireIslem.DaireGuncelle(daire);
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
                int id = Convert.ToInt32(txtID.Text);
                daireIslem.DaireSil(id);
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
            dgvDaireler.DataSource = null;
            dgvDaireler.DataSource = daireIslem.Listele();
        }

        private void TemizleVeYenile()
        {
            txtID.Clear();
            txtAd.Clear();
            txtKonum.Clear();
            txtAidat.Clear();
            txtOdenen.Clear();

            daireIslem.DaireleriYukle();
            dgvDaireler.DataSource = null;
            dgvDaireler.DataSource = daireIslem.Listele();
        }

        private void dgvDaireler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return; // Sütun başlığına tıklanmış, işlem yapma

           
                DataGridViewRow satir = dgvDaireler.Rows[e.RowIndex];

                txtID.Text = satir.Cells["ID"]?.Value?.ToString() ?? string.Empty;
                txtAd.Text = satir.Cells["Ad"]?.Value?.ToString() ?? string.Empty;
                txtKonum.Text = satir.Cells["Konum"]?.Value?.ToString() ?? string.Empty;
                txtAidat.Text = satir.Cells["Aidat"]?.Value?.ToString() ?? string.Empty;
                txtOdenen.Text = satir.Cells["OdenenToplam"]?.Value?.ToString() ?? string.Empty;
            
        }
    }
}
