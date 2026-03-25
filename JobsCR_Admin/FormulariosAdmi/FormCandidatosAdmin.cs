using System;
using System.Data;
using System.Windows.Forms;
using System.Xml;

namespace JobsCR_Admin.FormulariosAdmi
{
    public partial class FormCandidatosAdmin : Form
    {
        public FormCandidatosAdmin()
        {
            InitializeComponent();
        }

        private void dgvCandidatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void FormCandidatosAdmin_Load(object sender, EventArgs e)
        {
            CargarCandidatos();
        }
        private void CargarCandidatos()
        {
            DataTable tabla = new DataTable();

            tabla.Columns.Add("ID");
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Correo");
            tabla.Columns.Add("Estado");

            XmlDocument xml = new XmlDocument();
            xml.Load("XML/candidatos.xml");

            XmlNodeList lista = xml.SelectNodes("//Candidato");

            foreach (XmlNode nodo in lista)
            {
                tabla.Rows.Add(
                    nodo["Id"].InnerText,
                    nodo["Nombre"].InnerText,
                    nodo["Correo"].InnerText,
                    nodo["Estado"].InnerText
                );
            }

            dgvCandidatos.DataSource = tabla;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

            if (dgvCandidatos.CurrentRow != null)
            {
                string id = dgvCandidatos.CurrentRow.Cells["ID"].Value.ToString();

                XmlDocument xml = new XmlDocument();
                xml.Load("XML/candidatos.xml");

                XmlNode candidato = xml.SelectSingleNode("//Candidato[Id='" + id + "']");

                if (candidato != null)
                {
                    candidato["Estado"].InnerText = "Aceptado";
                    xml.Save("XML/candidatos.xml");

                    MessageBox.Show("Candidato aceptado");
                    CargarCandidatos();
                }
            }
        }

        private void btnDescartar_Click(object sender, EventArgs e)
        {

            if (dgvCandidatos.CurrentRow != null)
            {
                string id = dgvCandidatos.CurrentRow.Cells["ID"].Value.ToString();

                XmlDocument xml = new XmlDocument();
                xml.Load("XML/candidatos.xml");

                XmlNode candidato = xml.SelectSingleNode("//Candidato[Id='" + id + "']");

                if (candidato != null)
                {
                    candidato["Estado"].InnerText = "Rechazado";
                    xml.Save("XML/candidatos.xml");

                    MessageBox.Show("Candidato rechazado");
                    CargarCandidatos();
                }
            }
        }
    }
}


