using AgenciaMVC.Model.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenciaMVC.Model.Repositorios

{
    public class ClientesRepositorio
    {

        private readonly AgenciaViajesEntities _context = new AgenciaViajesEntities();


        //paralistar todos
        public List<Clientes> Seleccionar()
        {
            return _context.Clientes.ToList();

        }

        //guardar/añadir
        public void Guardar(Clientes cliente)
        {
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
        }

        //Eliminar
        public void Eliminar(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
            }
        }

        //Editar
        public void Editar(Clientes clienteActualizado)
        {
            var clienteBD = _context.Clientes.Find(clienteActualizado.IdCliente);

            if (clienteBD != null)
            {
                clienteBD.Nombre = clienteActualizado.Nombre;
                clienteBD.Apellidos = clienteActualizado.Apellidos;
                clienteBD.Email = clienteActualizado.Email;

                _context.SaveChanges();
            }
        }

        //Buscar por id
        public Clientes BuscarPorId(int id)
        {
            return _context.Clientes.Find(id);
        }



    }
}
