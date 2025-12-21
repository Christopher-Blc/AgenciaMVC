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
    /// Interaction logic for Window_Reservas.xaml
    /// </summary>
    public partial class Window_Reservas : Window
    {
        public Window_Reservas()
        {
            InitializeComponent();
            rdbViaje.IsChecked = true;
            Recargar();
        }


        ReservasAPI apiReserva = new ReservasAPI();
        ClientesAPI apiCliente = new ClientesAPI();
        ViajesAPI apiViajes = new ViajesAPI();

        public void Recargar()
        {
            dgvReservas.ItemsSource = null;
            dgvReservas.ItemsSource = apiReserva.Listar();
            cargarCombobox(cboClientes, apiCliente.Listar(), "Nombre", "IdCliente");
            cargarCombobox(cboViajes, apiViajes.Listar(), "Destino", "IdViaje");
            cambiarComboBoxFiltrar();
            Limpiar();
        }

        private void btnCrear_Click(object sender, RoutedEventArgs e)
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

                apiReserva.Crear(idCliente, idViaje, dtpFecha.SelectedDate ?? DateTime.Today);

                MessageBox.Show("Reserva creada correctamente");
                Recargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            if (dgvReservas.SelectedItem == null)
            {
                MessageBox.Show("Tienes que seleccionar una reserva para cancelar.");
            }
            else
            {
                Reservas reservaNueva = (Reservas)dgvReservas.SelectedItem;
                int idReserva = reservaNueva.IdReserva;

                try
                {
                    apiReserva.CancelarReserva(idReserva);

                    MessageBox.Show("Reserva cancelada correctamente.");
                    Recargar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }

        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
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

            dtpFecha.SelectedDate = DateTime.Today;
        }


        //combobox Filtrar
        public void cargarCombobox<T>(ComboBox cmb, List<T> lista, string mostrar, string valorVuelta)
        {
            cmb.ItemsSource = null;
            cmb.ItemsSource = lista;
            cmb.DisplayMemberPath = mostrar;
            cmb.SelectedValuePath = valorVuelta;
        }


        public void cambiarComboBoxFiltrar()
        {
            if (rdbViaje.IsChecked == true)
            {
                cargarCombobox(cmbElementos, apiViajes.Listar(), "Destino", "IdViaje");
            }
            else
            {
                cargarCombobox(cmbElementos, apiCliente.Listar(), "Nombre", "IdCliente");
            }
        }

        private void btnFiltrar_Click(object sender, RoutedEventArgs e)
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
                    if (rdbCliente.IsChecked == true)
                    {
                        dgvReservas.ItemsSource = apiReserva.ListarPorCliente(id);
                    }
                    else
                    {
                        dgvReservas.ItemsSource = apiReserva.ListarPorViaje(id);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void rdbViaje_Checked(object sender, RoutedEventArgs e)
        {
            cambiarComboBoxFiltrar();
        }


        private void rdbCliente_Checked(object sender, RoutedEventArgs e)
        {
            cambiarComboBoxFiltrar();

        }

        private void dgvClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}

