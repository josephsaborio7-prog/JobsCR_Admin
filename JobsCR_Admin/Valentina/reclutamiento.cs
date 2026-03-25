using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Proyecto_reclutamiento
{
    public partial class reclutamiento : Form
    {
        int pasoactual = 1;
        public reclutamiento()
        {
            InitializeComponent();
        }

        private void reclutamiento_Load(object sender, EventArgs e)
        {
            MostrarPaso();
        }

        void MostrarPaso()
        {
            paso1.Visible = false;
            paso2.Visible = false;
            paso3.Visible = false;


            if (pasoactual == 1)
                paso1.Visible = true;

            if (pasoactual == 2)
                paso2.Visible = true;

            if (pasoactual == 3)
                paso3.Visible = true;

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void reclutamiento_Load_1(object sender, EventArgs e)
        {

        }

        private void button_guardar_Click_1(object sender, EventArgs e)
        {

            string ruta = "C:\\Users\\josf1\\source\\repos\\JobsCR_Admin\\JobsCR_Admin\\XML\\XML_candidatos.xml";

            XDocument doc = XDocument.Load(ruta);

            if (string.IsNullOrWhiteSpace(nombre.Text) || string.IsNullOrWhiteSpace(id.Text))
            {
                MessageBox.Show("Por favor completa los campos obligatorios.");
                return;
            }

            XElement candidato = new XElement("Candidato",
                                    new XElement("Nombre", nombre.Text),
                                    new XElement("id", id.Text),
                                    new XElement("Correo", correo.Text),
                                    new XElement("Telefono", telefono.Text),
                                     new XElement("Estado", "Pendiente"),
                                      new XElement("Notificacion", "")
                                );

            doc.Root.Add(candidato);
            doc.Save(ruta);

            MessageBox.Show("Registro guardado correctamente");
            MessageBox.Show("Solicitud en espera");
        }



        private void button_salir_Click(object sender, EventArgs e)
        {
            Menu_usuario ventana = new Menu_usuario();
            ventana.Show(); // Mostrar el formulario de menú
            this.Close();   // Cerrar el actual

        }
    }
}

