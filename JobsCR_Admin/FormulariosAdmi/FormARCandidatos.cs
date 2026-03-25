using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace JobsCR_Admin.FormulariosAdmi
{
    public partial class FormARCandidatos : Form
    {
        string ruta = @"C:\Users\josf1\source\repos\JobsCR_Admin\JobsCR_Admin\XML\XML_candidatos.xml";
        XDocument doc;

        // Clase auxiliar para mostrar en DataGridView
        public class CandidatoGrid
        {
            public string Nombre { get; set; }
            public string ID { get; set; }
            public string Correo { get; set; }
            public string Telefono { get; set; }
            public string Estado { get; set; }
            public string Notificacion { get; set; }
        }

        public FormARCandidatos()
        {
            InitializeComponent();
        }

        private void FormARCandidatos_Load(object sender, EventArgs e)
        {
            CargarCandidatos();
        }

        private void CargarCandidatos()
        {
            doc = XDocument.Load(ruta);

            // Asegurar que todos los candidatos tengan Estado y Notificacion
            foreach (var c in doc.Descendants("Candidato"))
            {
                if (c.Element("Estado") == null)
                    c.Add(new XElement("Estado", "Pendiente"));
                if (c.Element("Notificacion") == null)
                    c.Add(new XElement("Notificacion", ""));
            }
            doc.Save(ruta);

            // Cargar lista para DataGridView
            var lista = doc.Descendants("Candidato")
                .Select(x => new CandidatoGrid
                {
                    Nombre = x.Element("Nombre")?.Value ?? "",
                    ID = x.Element("id")?.Value ?? "",
                    Correo = x.Element("Correo")?.Value ?? "",
                    Telefono = x.Element("Telefono")?.Value ?? "",
                    Estado = x.Element("Estado")?.Value ?? "",
                    Notificacion = x.Element("Notificacion")?.Value ?? ""
                }).ToList();

            dataGridView1.DataSource = lista;
            dataGridView1.AutoResizeColumns();
        }

        // Obtener el candidato seleccionado de forma segura
        private CandidatoGrid ObtenerCandidatoSeleccionado()
        {
            if (dataGridView1.CurrentRow == null) return null;
            return dataGridView1.CurrentRow.DataBoundItem as CandidatoGrid;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerCandidatoSeleccionado();
            if (seleccionado == null) return;

            var candidato = doc.Descendants("Candidato")
                               .First(x => x.Element("id").Value == seleccionado.ID);
            candidato.Element("Estado").Value = "Aceptado";
            candidato.Element("Notificacion").Value = "¡Felicidades! Has sido aceptado para la siguiente fase.";
            doc.Save(ruta);
            CargarCandidatos();
        }

        private void btnDescartar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerCandidatoSeleccionado();
            if (seleccionado == null) return;

            var candidato = doc.Descendants("Candidato")
                               .First(x => x.Element("id").Value == seleccionado.ID);
            candidato.Element("Estado").Value = "Descartado";
            candidato.Element("Notificacion").Value = "Lo sentimos, no has sido seleccionado.";
            doc.Save(ruta);
            CargarCandidatos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerCandidatoSeleccionado();
            if (seleccionado == null) return;

            var candidato = doc.Descendants("Candidato")
                               .First(x => x.Element("id").Value == seleccionado.ID);
            candidato.Remove();
            doc.Save(ruta);
            CargarCandidatos();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }
    }
}