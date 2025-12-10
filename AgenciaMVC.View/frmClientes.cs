using AgenciaMVC.Controller.APIs;
using AgenciaMVC.Model.Properties;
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
    public partial class frmClientes : Form
    {
        ClientesAPI clientesApi = new ClientesAPI();

        public frmClientes()
        {
            InitializeComponent();
            Recargar();
        }


        public void Recargar()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = clientesApi.Listar();
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.RowCount != 0)
            {

                try
                {
                    txtNombre.Text = dgvClientes.CurrentRow.Cells[1].Value.ToString();
                    txtApellidos.Text = dgvClientes.CurrentRow.Cells[2].Value.ToString();
                    txtEmail.Text = dgvClientes.CurrentRow.Cells[3].Value.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        //Devuelve el id del row seleccionado del dgv
        public int ReturnIdCliente()
        {
            int idCliente = 0;

            try
            {
                int.TryParse(dgvClientes.CurrentRow.Cells[0].Value.ToString(), out idCliente);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return idCliente;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellidos.Text;
            string email = txtEmail.Text;

            try
            {
                //En verdad esa comprobacion como tal no hace falta porque ya la hacemos en 
                //la api pero la dejamos por si acaso 
                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Por fvor , rellene todos los campos.");
                }
                else
                {
                    clientesApi.Crear(nombre, apellido, email);
                    Recargar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellidos.Text;
            string email = txtEmail.Text;
            int clienteId = ReturnIdCliente();

            try
            {
                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Por fvor , rellene todos los campos.");
                }
                else
                {
                    clientesApi.Editar(clienteId, nombre, apellido, email);
                    Recargar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                clientesApi.Eliminar(ReturnIdCliente());
                Recargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            try
            {
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void Limpiar()
        {
            txtApellidos.Text = "";
            txtEmail.Text = "";
            txtNombre.Text = "";
        }
    }
}
