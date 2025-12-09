using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgenciaMVC.View
{
    public partial class formInicio : Form
    {
        public formInicio()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            frmClientes formClientes = new frmClientes();
            formClientes.ShowDialog();
            formClientes.Close();
        }

        private void btnViajes_Click(object sender, EventArgs e)
        {
            frmViajes formViajes = new frmViajes();
            formViajes.ShowDialog();
            formViajes.Close();
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            frmReservas formReservas = new frmReservas();
            formReservas.ShowDialog();
            formReservas.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
