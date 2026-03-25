using System;
using System.Windows.Forms;

namespace Proyecto_reclutamiento
{
    public partial class Menu_usuario : Form
    {
        public Menu_usuario()
        {
            InitializeComponent();
        }

        private void button_info_Click(object sender, EventArgs e)
        {
            info ventana_info = new info();
            ventana_info.ShowDialog();
        }

        private void button_crear_cuenta_Click(object sender, EventArgs e)
        {
            crear_cuenta ventana_crear = new crear_cuenta();
            ventana_crear.ShowDialog();
        }

        private void button_seccion_Click(object sender, EventArgs e)
        {
            inicio_seccion ventana_seccion = new inicio_seccion();
            ventana_seccion.ShowDialog();
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }
    }
}
