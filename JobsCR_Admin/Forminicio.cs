using Proyecto_reclutamiento;
using System;
using System.Windows.Forms;
namespace JobsCR_Admin
{
    public partial class Forminicio : Form
    {
        public Forminicio()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Forminicio_Load(object sender, EventArgs e)
        {

        }

        private void btnAdministrador_Click(object sender, EventArgs e)
        {
            FormLoginAdmin adminForm = new FormLoginAdmin();
            adminForm.Show();
            this.Hide();
        }

        private void btnCandidato_Click(object sender, EventArgs e)
        {

            Menu_usuario candidatoForm = new Menu_usuario();
            candidatoForm.Show();
            this.Hide();
        }
    }
}

