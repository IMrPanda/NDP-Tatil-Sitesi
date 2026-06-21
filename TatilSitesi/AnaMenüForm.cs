using TatilSitesi._ndp_proje_yariyil2.Helpers;

namespace TatilSitesi

{
    public partial class anaMenüForm : Form
    {
        DaireIslemleri daireIslem = new DaireIslemleri();

        public anaMenüForm()
        {
            InitializeComponent();
            FormHelpers.SetAnaMenuForm(this);
            foreach (var b in new[] { ayarlarButton, ÖdemeButton, KişiYönetimButton, SosyalTesisButton, MekanButton })
            {
                b.FlatAppearance.BorderSize = 0;
                b.FlatStyle = FlatStyle.Flat;
                b.ForeColor = Color.Black;
                ActiveControl = null;
            }
        }

        public void FormAc()
        {
            // Ana menü zaten açık olduğu için burada özel bir işlem yapmıyoruz
        }

        public void FormKapat()
        {
            Application.Exit();
        }

        public void OncekiFormaDon()
        {
            // Ana menüden önceki forma dönüş yok
        }

        private void KişiYönetimButton_Click(object sender, EventArgs e)
        {
            var yeniForm = new KişiYönetimForm(this);
            // Form kapatıldığında otomatik olarak ana menüye dönmesi için
            FormHelpers.YeniFormAc(yeniForm, this);
        }

        private void MekanButton_Click(object sender, EventArgs e)
        {
            var yeniForm = new DaireYönetimForm(this);
            FormHelpers.YeniFormAc(yeniForm, this);
        }

        private void ÖdemeButton_Click(object sender, EventArgs e)
        {
            var yeniForm = new ÖdemeForm(this);
            FormHelpers.YeniFormAc(yeniForm, this);
        }

        private void SosyalTesisButton_Click(object sender, EventArgs e)
        {
            var yeniForm = new SosyalTesislerForm(this);
            FormHelpers.YeniFormAc(yeniForm, this);
        }

        private void AyarlarButton_Click(object sender, EventArgs e)
        {
            var yeniForm = new ayarlarForm(this);

            FormHelpers.YeniFormAc(yeniForm, this);

        }

        private void anaMenüForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
        }
    }
}