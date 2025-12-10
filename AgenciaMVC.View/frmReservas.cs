using AgenciaMVC.Controller.APIs;
using AgenciaMVC.Model.Properties;
using System;
using System.Collections;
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
    public partial class frmReservas : Form
    {
        public frmReservas()
        {

            InitializeComponent();
            rdbViaje.Checked = true;
            Recargar();
        }

        ReservasAPI apiReserva = new ReservasAPI();
        ClientesAPI apiCliente = new ClientesAPI();
        ViajesAPI apiViajes = new ViajesAPI();

        public void Recargar()
        {
            dgvReservas.DataSource = null;
            dgvReservas.DataSource = apiReserva.Listar();
            cargarCombobox(cboClientes, apiCliente.Listar(), "Nombre", "IdCliente");
            cargarCombobox(cboViajes, apiViajes.Listar(), "Destino", "IdViaje");
            cambiarComboBoxFiltrar();
            Limpiar();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (cboClientes.SelectedValue == null || cboViajes.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un cliente y un viaje");
                return;
            }

            try
            {
                int idCliente = (int)cboClientes.SelectedValue;
                int idViaje = (int)cboViajes.SelectedValue;

                apiReserva.Crear(idCliente, idViaje, dtpFecha.Value);

                MessageBox.Show("Reserva creada correctamente");
                Recargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow == null)
            {
                MessageBox.Show("Tienes que seleccionar una reserva para cancelar.");
            }
            else
            {
                int.TryParse(dgvReservas.CurrentRow.Cells[0].Value.ToString(), out int idReserva);
                try
                {
                    apiReserva.CancelarReserva(idReserva);

                    MessageBox.Show("Reserva cancelada correctamente.");
                    Recargar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        public void Limpiar()
        {
            if (cboClientes.Items.Count > 0)
            {
                cboClientes.SelectedIndex = 0;
            }

            if (cboViajes.Items.Count > 0)
            {
                cboViajes.SelectedIndex = 0;
            }

            if (cmbElementos.Items.Count > 0)
            {
                cmbElementos.SelectedIndex = 0;
            }

            dtpFecha.Value = DateTime.Today;
        }


        //combobox Filtrar
        public void cargarCombobox<T>(ComboBox cmb, List<T> lista, string mostrar, string valorVuelta)
        {
            cmb.DataSource = null;
            cmb.DataSource = lista;
            cmb.DisplayMember = mostrar;
            cmb.ValueMember = valorVuelta;
        }

        private void rdbViaje_CheckedChanged(object sender, EventArgs e)
        {
            cambiarComboBoxFiltrar();
        }

        public void cambiarComboBoxFiltrar()
        {
            if (rdbViaje.Checked)
            {
                cargarCombobox(cmbElementos ,  apiViajes.Listar(), "Destino", "IdViaje");
            }
            else
            {
                cargarCombobox(cmbElementos ,apiCliente.Listar(), "Nombre", "IdCliente");
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (cmbElementos.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un elemento antes de filtrar.");
            }
            else
            {
                int id = (int)cmbElementos.SelectedValue;

                try
                {
                    if (rdbCliente.Checked)
                    {
                        dgvReservas.DataSource = apiReserva.ListarPorCliente(id);
                    }
                    else 
                    {
                        dgvReservas.DataSource = apiReserva.ListarPorViaje(id);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
