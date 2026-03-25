using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Proyecto_reclutamiento
{
    public partial class crear_cuenta : Form
    {
        public crear_cuenta()
        {
            InitializeComponent();
        }

        private void button_salir_Click(object sender, EventArgs e)
        {
            Menu_usuario ventana = new Menu_usuario();
            this.Close();
        }

        private void button_registrar_Click(object sender, EventArgs e)
        {
            string ruta = "C:\\Users\\josf1\\source\\repos\\JobsCR_Admin\\JobsCR_Admin\\XML\\XMLFile1.xml";
            XDocument doc = XDocument.Load(ruta);

            var usuarioExiste = doc.Descendants("Usuario").FirstOrDefault(u => u.Element("id").Value == id.Text);

            if (usuarioExiste != null)
            {
                MessageBox.Show("El usuario ya se encuentra registrado");
                return;
            }
            XElement nuevoUsuario = new XElement("Usuario", new XElement("id", id.Text), new XElement("Contraseña", contraseña.Text), new XElement("Nombre", nombre.Text), new XElement("PrimerApellido", apellido1.Text), new XElement("SegundoApellido", apellido2.Text), new XElement("Correo", correo.Text), new XElement("Telefono", telefono.Text));

            doc.Root.Add(nuevoUsuario);
            doc.Save(ruta);
            MessageBox.Show("Usuario registrado correctamente");
        }

        private void crear_cuenta_Load(object sender, EventArgs e)
        {

        }
    }
}
