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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_Design
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void btn_Clientes_Click(object sender, RoutedEventArgs e)
        {
            Window_Clientes ventanaClientes = new Window_Clientes();
            ventanaClientes.ShowDialog();
            ventanaClientes.Close();
        }

        private void btn_Reservas_Click(object sender, RoutedEventArgs e)
        {
            Window_Reservas ventanaReservas = new Window_Reservas();
            ventanaReservas.ShowDialog();
            ventanaReservas.Close();
        }

        private void btn_Viajes_Click(object sender, RoutedEventArgs e)
        {
            Window_Viajes ventanaViajes = new Window_Viajes();
            ventanaViajes.ShowDialog();
            ventanaViajes.Close();
        }

        private void btn_Salir_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
