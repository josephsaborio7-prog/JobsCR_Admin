using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Proyecto_reclutamiento
{
    public partial class inicio_seccion : Form
    {
        public inicio_seccion()
        {
            InitializeComponent();
        }

        private void button_salir_Click(object sender, EventArgs e)
        {
            Menu_usuario ventana = new Menu_usuario();
            this.Close();
        }

        private void button_ingresar_Click(object sender, EventArgs e)
        {
            string ruta = "C:\\Users\\josf1\\source\\repos\\JobsCR_Admin\\JobsCR_Admin\\XML\\XMLFile1.xml";
            XDocument doc = XDocument.Load(ruta);

            var usuario = doc.Descendants("Usuario").FirstOrDefault(u => (string)u.Element("id") == id.Text && (string)u.Element("Contraseña") == contraseña.Text);

            if (usuario != null)
            {
                string nombre = (string)usuario.Element("Nombre");

                MessageBox.Show("Bienvenido " + nombre);

                reclutamiento ventana_recluta = new reclutamiento();
                ventana_recluta.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("La Identificación o la contraseña son incorrectas");
            }
        }

        private void inicio_seccion_Load(object sender, EventArgs e)
        {

        }
    }
}

