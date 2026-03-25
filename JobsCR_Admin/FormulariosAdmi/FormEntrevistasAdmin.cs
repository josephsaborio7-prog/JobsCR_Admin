using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace JobsCR_Admin.FormulariosAdmi
{
    public partial class FormEntrevistasAdmin : Form
    {
        private string ruta = @"C:\Users\josf1\source\repos\JobsCR_Admin\JobsCR_Admin\XML\XML_candidatos.xml";
        private XDocument doc;

        public FormEntrevistasAdmin()
        {
            InitializeComponent();
            btnGenerarEntrevistas.Click += btnGenerarEntrevistas_Click;
        }

        // Clase auxiliar para DataGridView
        public class CandidatoEntrevista
        {
            public bool Seleccionado { get; set; } // checkbox
            public string Nombre { get; set; }
            public string ID { get; set; }
            public string Correo { get; set; }
            public string Telefono { get; set; }
            public string Estado { get; set; }
            public string Notificacion { get; set; }
        }

        // Evento Load
        private void FormEntrevistasAdmin_Load(object sender, EventArgs e)
        {
            CargarCandidatosAceptados();
        }

        // Cargar candidatos aceptados
        private void CargarCandidatosAceptados()
        {
            doc = XDocument.Load(ruta);

            var lista = doc.Descendants("Candidato")
                .Where(x => x.Element("Estado")?.Value == "Aceptado")
                .Select(x => new CandidatoEntrevista
                {
                    Seleccionado = false,
                    Nombre = x.Element("Nombre")?.Value ?? "",
                    ID = x.Element("id")?.Value ?? "",
                    Correo = x.Element("Correo")?.Value ?? "",
                    Telefono = x.Element("Telefono")?.Value ?? "",
                    Estado = x.Element("Estado")?.Value ?? "",
                    Notificacion = x.Element("Notificacion")?.Value ?? ""
                }).ToList();

            dataGridView1.DataSource = lista;
            dataGridView1.AutoResizeColumns();

            // Agregar columna checkbox si no existe
            if (!dataGridView1.Columns.Contains("Seleccionado"))
            {
                DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                chk.HeaderText = "Seleccionar";
                chk.DataPropertyName = "Seleccionado";
                dataGridView1.Columns.Insert(0, chk);
            }
        }

        private void btnGenerarEntrevistas_Click(object sender, EventArgs e)
        {

            string empresa = txtEmpresa.Text.Trim();
            if (string.IsNullOrEmpty(empresa))
            {
                MessageBox.Show("Ingresa el nombre de la empresa.");
                return;
            }

            // Obtener la lista del DataGridView
            var lista = (List<CandidatoEntrevista>)dataGridView1.DataSource;
            var seleccionados = lista.Where(c => c.Seleccionado).ToList();

            if (seleccionados.Count == 0)
            {
                MessageBox.Show("No hay candidatos seleccionados.");
                return;
            }

            foreach (var c in seleccionados)
            {
                // Buscar candidato en el XML
                var candidatoXml = doc.Descendants("Candidato")
                                      .First(x => x.Element("id").Value == c.ID);

                candidatoXml.Element("Notificacion").Value =
                    $"¡Felicidades! Has pasado a la siguiente ronda de selección. Serás contactado por {empresa}.";
            }

            doc.Save(ruta);
            MessageBox.Show("Entrevistas generadas correctamente.");
            CargarCandidatosAceptados(); // refresca la tabla

        }
    }
}

