using System;
using System.Windows.Forms;

namespace JobsCR_Admin.FormulariosAdmi
{
    public partial class FormDashboardAdmin : Form
    {
        public FormDashboardAdmin()
        {
            InitializeComponent();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)

        {
            FormLoginAdmin login = new FormLoginAdmin();
            login.Show();

            this.Close();
        }

        private void btnCandidatos_Click(object sender, EventArgs e)
        {

            FormARCandidatos form = new FormARCandidatos();
            form.Show();
        }

        private void btnEntrevistas_Click(object sender, EventArgs e)
        {

            FormEntrevistasAdmin form = new FormEntrevistasAdmin();
            form.Show();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {

            FormUsuariosAdmin form = new FormUsuariosAdmin();
            form.Show();
        }
    }
}




