using AgenciaMVC.Model.Properties;
using AgenciaMVC.Model.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenciaMVC.Controller.APIs
{
    public class ClientesAPI
    {

        //o Listar clientes OK
        //o Crear clientes OK
        //o Editar clientes OK
        //o Eliminar clientes OK

        public ClientesRepositorio repo = new ClientesRepositorio();

        //validar email 
        private bool EmailValido(string email)
        {
            //si el email contiene un aroba y un punto se considera ya un formato valido
            return email.Contains("@") && email.Contains(".");
        }

        //Listar
        public List<Clientes> Listar()
        {
            return repo.Seleccionar();
        }

        //Crear
        public void Crear(String nombre, String apellidos, String email)
        {
            bool valido = true;

            //comprobar campos vacios
            if (String.IsNullOrWhiteSpace(nombre) || String.IsNullOrWhiteSpace(apellidos) || String.IsNullOrWhiteSpace(email))
            {
                valido = false;
                throw new Exception("Por favor , rellene todos los campos.");

            }

            //validar email
            if (!(EmailValido(email)))
            {
                valido = false;
                throw new Exception("Formato de Email incorrecto");
            }

            //si todo se ha podido validar , creamos el usuario y lo guardamos
            if (valido)
            {
                Clientes nuevoCliente = new Clientes
                {
                    Apellidos = apellidos,
                    Nombre = nombre,
                    Email = email
                };

                repo.Guardar(nuevoCliente);
 
            }

        }

        public void Editar(int idCliente , String nombre, String apellidos, String email)
        {
            bool valido = true;

            //comprobar campos vacios
            if (String.IsNullOrWhiteSpace(nombre) || String.IsNullOrWhiteSpace(apellidos) || String.IsNullOrWhiteSpace(email))
            {
                valido = false;
                throw new Exception("Por favor , rellene todos los campos.");

            }

            //validar email
            if (!(EmailValido(email)))
            {
                valido = false;
                throw new Exception("Formato de Email incorrecto");
            }

            //si todo se ha podido validar , creamos el usuario y lo guardamos
            if (valido)
            {
                Clientes nuevoCliente = new Clientes
                {
                    //pasar id!!!
                    IdCliente = idCliente,
                    Apellidos = apellidos,
                    Nombre = nombre,
                    Email = email
                };

                repo.Editar(nuevoCliente);
            }
        }

        //Eliminar
        public void Eliminar(int idClienteEliminar)
        {
            repo.Eliminar(idClienteEliminar);
        }
    }
}
