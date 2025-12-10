using AgenciaMVC.Controller.APIs;
using System;
using System.Windows.Forms;

namespace AgenciaMVC.View
{
    public partial class frmViajes : Form
    {
        ViajesAPI apiViajes = new ViajesAPI();

        public frmViajes()
        {
            InitializeComponent();
            Recargar();
        }

        public void Recargar()
        {
            dgvViajes.DataSource = null;
            dgvViajes.DataSource = apiViajes.Listar();
            Limpiar();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            string destino = txtDestino.Text;
            string precioTxt = txtPrecio.Text;
            string plazasTxt = txtPlazas.Text;

            if (string.IsNullOrWhiteSpace(destino) || string.IsNullOrWhiteSpace(precioTxt) ||  string.IsNullOrWhiteSpace(plazasTxt))
            {
                MessageBox.Show("Rellena todos los campos");
            }
            else
            {
                bool precioOk = decimal.TryParse(precioTxt, out decimal precio);
                bool plazasOk = int.TryParse(plazasTxt, out int plazas);
                 
                if (!precioOk)
                {
                    MessageBox.Show("Precio introducido no valido");
                }
                else if (!plazasOk)
                {
                    MessageBox.Show("Las plazas tienen que ser un numero entero y >= 0");
                }
                else
                {
                    try
                    {
                        apiViajes.Crear(destino, precio, plazas);

                        MessageBox.Show("Viaje creado correctamente");
                        Recargar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }


       
     

     



        public void Limpiar()
        {
            txtDestino.Clear();
            txtPrecio.Clear();
            txtPlazas.Clear();
        }

        private void dgvViajes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvViajes.RowCount != 0)
            {

                txtDestino.Text = dgvViajes.CurrentRow.Cells[1].Value.ToString();
                txtPrecio.Text = dgvViajes.CurrentRow.Cells[2].Value.ToString();
                txtPlazas.Text = dgvViajes.CurrentRow.Cells[3].Value.ToString();
            }
        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            string destino = txtDestino.Text;
            string precioTxt = txtPrecio.Text;
            string plazasTxt = txtPlazas.Text;

            if (string.IsNullOrWhiteSpace(destino) || string.IsNullOrWhiteSpace(precioTxt) || string.IsNullOrWhiteSpace(plazasTxt))
            {
                MessageBox.Show("Rellena todos los campos");
            }
            else
            {
                bool precioOk = decimal.TryParse(precioTxt, out decimal precio);
                bool plazasOk = int.TryParse(plazasTxt, out int plazas);

                if (!precioOk)
                {
                    MessageBox.Show("Precio introducido no valido");
                }
                else if (!plazasOk)
                {
                    MessageBox.Show("Las plazas tienen que ser un numero entero y >= 0");
                }
                else
                {
                    int idViaje = (int)dgvViajes.CurrentRow.Cells[0].Value;
                    try
                    {
                        apiViajes.Editar(idViaje, destino, precio, plazas);

                        MessageBox.Show("Viaje creado correctamente");
                        Recargar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvViajes.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un viaje para eliminar");
            }
            else
            {
                int idViaje = (int)dgvViajes.CurrentRow.Cells[0].Value;

                try
                {
                    apiViajes.Eliminar(idViaje);

                    MessageBox.Show("Viaje eliminado correctamente");
                    Recargar();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
