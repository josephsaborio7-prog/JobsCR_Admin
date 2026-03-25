using JobsCR_Admin.FormulariosAdmi;
using System;
using System.Windows.Forms;
using System.Xml;
namespace JobsCR_Admin
{
    public partial class FormLoginAdmin : Form
    {
        string ruta = @"C:\Users\josf1\source\repos\JobsCR_Admin\JobsCR_Admin\XML\usuarios.xml";
        public FormLoginAdmin()
        {
            InitializeComponent();
        }

        private void FormLoginAdmin_Load(object sender, EventArgs e)
        {

        }

        private void txtPassword_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)

        {
            XmlDocument xml = new XmlDocument();
            xml.Load(ruta);

            XmlNode usuario = xml.SelectSingleNode("//Usuario[Username='" + txtUsuario.Text + "' and Password='" + txtPassword.Text + "']");

            if (usuario != null)
            {
                MessageBox.Show("Bienvenido :] ");

                FormDashboardAdmin panel = new FormDashboardAdmin();
                panel.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Algo salio mal :[ ");
            }
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

