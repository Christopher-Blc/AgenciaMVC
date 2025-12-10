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
            bool emailDuplicado = false;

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

            //foreach para comprobar duplicado de email
            foreach (var item in repo.Seleccionar())
            {
                if (item.Email.ToLower() == email.ToLower())
                {
                    emailDuplicado = true;
                }
            }


            if (emailDuplicado)
            {
                valido = false;
                throw new Exception("Ya existe un cliente con este correo.");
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
            bool emailDuplicado = false;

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

            //foreach para comprobar duplicado de email
            foreach (var item in repo.Seleccionar())
            {
                // Si encuentra un email igual PERO de otro cliente → duplicado
                if (item.Email.ToLower() == email.ToLower()
                    && item.IdCliente != idCliente)
                {
                    emailDuplicado = true;
                    break;
                }
            }



            if (emailDuplicado)
            {
                valido = false;
                throw new Exception("Ya existe un cliente con este correo.");
            }

            //si todo se ha podido validar , creamos el usuario y lo guardamos
            if (valido)
            {
                Clientes clienteEditado = new Clientes
                {
                    //pasar id!!!
                    IdCliente = idCliente,
                    Apellidos = apellidos,
                    Nombre = nombre,
                    Email = email
                };

                repo.Editar(clienteEditado);
            }
        }

        //Eliminar
        public void Eliminar(int idClienteEliminar)
        {
            repo.Eliminar(idClienteEliminar);
        }
    }
}
