using System;
using System.Data;
using System.Windows.Forms;
using System.Xml;

namespace JobsCR_Admin.FormulariosAdmi
{
    public partial class FormUsuariosAdmin : Form
    {
        string ruta = @"C:\Users\josf1\source\repos\JobsCR_Admin\JobsCR_Admin\XML\usuarios.xml";
        public FormUsuariosAdmin()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void CargarUsuarios()
        {
            DataTable tabla = new DataTable();

            tabla.Columns.Add("ID");
            tabla.Columns.Add("Usuario");
            tabla.Columns.Add("Rol");

            XmlDocument xml = new XmlDocument();
            xml.Load(ruta);

            XmlNodeList lista = xml.SelectNodes("//Usuario");

            foreach (XmlNode nodo in lista)
            {
                tabla.Rows.Add(
                    nodo["Id"].InnerText,
                    nodo["Username"].InnerText,
                    nodo["Rol"].InnerText
                );
            }

            dgvUsuarios.DataSource = tabla;
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];

                txtId.Text = fila.Cells[0].Value.ToString();
                txtUsuario.Text = fila.Cells[1].Value.ToString();
                comboRol.Text = fila.Cells[2].Value.ToString();
            }
        }
        private void FormUsuariosAdmin_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            XmlDocument xml = new XmlDocument();
            xml.Load(ruta);

            XmlNode raiz = xml.SelectSingleNode("Usuarios");

            XmlElement usuario = xml.CreateElement("Usuario");

            XmlElement id = xml.CreateElement("Id");
            id.InnerText = txtId.Text;

            XmlElement username = xml.CreateElement("Username");
            username.InnerText = txtUsuario.Text;

            XmlElement password = xml.CreateElement("Password");
            password.InnerText = txtPassword.Text;

            XmlElement rol = xml.CreateElement("Rol");
            rol.InnerText = comboRol.Text;

            usuario.AppendChild(id);
            usuario.AppendChild(username);
            usuario.AppendChild(password);
            usuario.AppendChild(rol);

            raiz.AppendChild(usuario);

            xml.Save(ruta);

            MessageBox.Show("Se guardo el usuario");

            CargarUsuarios();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            XmlDocument xml = new XmlDocument();
            xml.Load(ruta);

            XmlNode usuario = xml.SelectSingleNode("//Usuario[Id='" + txtId.Text + "']");

            if (usuario != null)
            {
                txtUsuario.Text = usuario["Username"].InnerText;
                txtPassword.Text = usuario["Password"].InnerText;
                comboRol.Text = usuario["Rol"].InnerText;
            }
            else
            {
                MessageBox.Show("No se encontro el usuario :/ ");
            }
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {

            XmlDocument xml = new XmlDocument();
            xml.Load(ruta);

            XmlNode usuario = xml.SelectSingleNode("//Usuario[Id='" + txtId.Text + "']");

            if (usuario != null)
            {
                usuario.ParentNode.RemoveChild(usuario);
                xml.Save(ruta);

                MessageBox.Show("Usuario eliminado");

                CargarUsuarios();
            }
            else
            {
                MessageBox.Show("Usuario no encontrado");
            }
        }


        private void btnEditar_Click(object sender, EventArgs e)
        {

            XmlDocument xml = new XmlDocument();
            xml.Load(ruta);

            XmlNode usuario = xml.SelectSingleNode("//Usuario[Id='" + txtId.Text + "']");

            if (usuario != null)
            {
                usuario["Username"].InnerText = txtUsuario.Text;
                usuario["Password"].InnerText = txtPassword.Text;
                usuario["Rol"].InnerText = comboRol.Text;

                xml.Save(ruta);

                MessageBox.Show("Se actualizo el usuario");

                CargarUsuarios();
            }
            else
            {
                MessageBox.Show("Usuario no encontrado :[ ");
            }
        }


        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FormDashboardAdmin dashboard = new FormDashboardAdmin();
            dashboard.Show();

            this.Close();
        }
    }

}


