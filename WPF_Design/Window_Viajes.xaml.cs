using AgenciaMVC.Controller.APIs;
using AgenciaMVC.Model.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WPF_Design
{
    /// <summary>
    /// Interaction logic for Window_Viajes.xaml
    /// </summary>
    public partial class Window_Viajes : Window
    {
        public Window_Viajes()
        {
            InitializeComponent();
            Recargar();
        }

        ViajesAPI apiViajes = new ViajesAPI();


        public void Recargar()
        {
            dgvViajes.ItemsSource = null;
            dgvViajes.ItemsSource = apiViajes.Listar();
            Limpiar();
        }

        private void btnCrear_Click(object sender, EventArgs e)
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
                    try
                    {
                        apiViajes.Crear(destino, precio, plazas);

                        MessageBox.Show("Viaje creado correctamente");
                        Recargar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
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

        private void dgvViajes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvViajes.SelectedItem != null)
            {
                var viaje = (Viajes)dgvViajes.SelectedItem;
                txtDestino.Text = viaje.Destino;
                txtPrecio.Text = viaje.Precio.ToString();
                txtPlazas.Text = viaje.PlazasDisponibles.ToString();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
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
                    if (dgvViajes.SelectedItem == null)
                    {
                        MessageBox.Show("Selecciona un viaje");
                        return;
                    }
                    var viaje = (Viajes)dgvViajes.SelectedItem;
                    int idViaje = viaje.IdViaje;
                    try
                    {
                        apiViajes.Editar(idViaje, destino, precio, plazas);

                        MessageBox.Show("Viaje editado correctamente");
                        Recargar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvViajes.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un viaje para eliminar");
            }
            else
            {
                var viaje = (Viajes)dgvViajes.SelectedItem;
                int idViaje = viaje.IdViaje;

                try
                {
                    apiViajes.Eliminar(idViaje);

                    MessageBox.Show("Viaje eliminado correctamente");
                    Recargar();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvViajes.SelectedItem = null;  
            Limpiar();
        }

        
    }
}
