using TatilSitesi._ndp_proje_yariyil2.Helpers;

namespace TatilSitesi
{
    public partial class ayarlarForm : Form
    {
        private Form oncekiForm;
        GameForm gameForm;
        DaireIslemleri daireIslem = new DaireIslemleri();
        public event Action AidatGuncellendi;

        public ayarlarForm(Form anaForm)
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

        private void btnUygula_Click(object sender, EventArgs e)
        {
            ThemeManager.DarkModeEnabled = rbtnDarkMode.Checked;
            ThemeManager.ApplyTheme(this);

            // Diğer açık formlara da uygula
            foreach (Form form in Application.OpenForms)
            {
                if (form != this)
                {
                    ThemeManager.ApplyTheme(form);
                }
            }
        }
        private void UygulaTumKontrollere(Control.ControlCollection controls, Color back, Color fore)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is Panel || ctrl is GroupBox)
                {
                    UygulaTumKontrollere(ctrl.Controls, back, fore);
                }
                else
                {
                    ctrl.BackColor = back;
                    ctrl.ForeColor = fore;
                }
            }
        }

        private void ayarlarForm_Load(object sender, EventArgs e)
        {
            ThemeManager.ApplyTheme(this);
        }
    }
}
