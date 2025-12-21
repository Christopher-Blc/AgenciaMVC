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
    /// Interaction logic for Window_Clientes.xaml
    /// </summary>
    public partial class Window_Clientes : Window
    {

        ClientesAPI clientesApi = new ClientesAPI();
        public Window_Clientes()
        {
            InitializeComponent();
            Recargar();
        }

        private void btnCrear_Click(object sender, RoutedEventArgs e)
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
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);

            }
        }

        public void Recargar()
        {
            dgvClientes.ItemsSource = null;
            dgvClientes.ItemsSource = clientesApi.Listar();
        }

        public int ReturnIdCliente()
        {
            int idCliente = 0;

                try
                {

                    idCliente = ((Clientes)dgvClientes.SelectedItem).IdCliente;



                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                return idCliente;
           
            
        }

        public void Limpiar()
        {
            txtApellidos.Text = "";
            txtEmail.Text = "";
            txtNombre.Text = "";
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellidos.Text;
            string email = txtEmail.Text;

            
            if (dgvClientes.SelectedItem != null)
            {

                try
                {
                    if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || string.IsNullOrWhiteSpace(email))
                    {
                        MessageBox.Show("Por fvor , rellene todos los campos.");
                    }
                    else
                    {
                        int clienteId = ReturnIdCliente();
                        clientesApi.Editar(clienteId, nombre, apellido, email);
                        Recargar();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Selecciona un cliente.");
            }
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            Limpiar();
        }

        private void dgvClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvClientes.Items.Count != 0)
            {

                try
                {
                    var cliente = (Clientes)dgvClientes.SelectedItem;

                    txtNombre.Text = cliente.Nombre;
                    txtApellidos.Text = cliente.Apellidos;
                    txtEmail.Text = cliente.Email;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

       
    }
    
}
