using System;
using System.Windows.Forms;

namespace Proyecto_reclutamiento
{
    public partial class info : Form
    {
        public info()
        {
            InitializeComponent();
        }

        private void button_salir_Click(object sender, EventArgs e)
        {
            Menu_usuario ventana = new Menu_usuario();
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void info_Load(object sender, EventArgs e)
        {

        }
    }
}
