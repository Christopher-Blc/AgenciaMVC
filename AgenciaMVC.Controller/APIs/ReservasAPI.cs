using AgenciaMVC.Model.Properties;
using AgenciaMVC.Model.Repositories;
using AgenciaMVC.Model.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenciaMVC.Controller.APIs
{
    public class ReservasAPI
    {

        //o Crear reserva(validar plazas disponibles) OK
        //o Listar reservas OK
        //o Cancelar reserva OK
        //o Mostrar reservas por cliente OK
        //o Mostrar reservas por viaje OK

        public ReservasRepositorio repo = new ReservasRepositorio();
        public ViajesRepositorio repoViaje = new ViajesRepositorio();
        public ClientesRepositorio repoCliente = new ClientesRepositorio();


        //Validar plazas 
        public bool Disponible(Viajes viajeComprobar)
        {
            return viajeComprobar.PlazasDisponibles >= 1;
        }


        //Listar
        public List<Reservas> Listar()
        {
            return repo.Seleccionar();
        }



        


        //Crear
        public void Crear(int idCliente, int idViaje , DateTime fechaReserva)
        {
            bool valido = true;
            Viajes viaje = repoViaje.BuscarPorId(idViaje);
            Clientes cliente = repoCliente.BuscarPorId(idCliente);

            if (viaje == null)
            {
                valido = false;
                throw new Exception("El viaje no existe");
            }

            if (cliente == null)
            {
                valido = false;
                throw new Exception("El cliente no existe");
            }

            if (!(Disponible(viaje)))
            {
                valido = false;
                throw new Exception("No quedan plazas para este viaje");
            }

            if (fechaReserva < DateTime.Today)
            {
                valido = false;
                throw new Exception("La fecha de la reserva no puede ser anterior a hoy.");
            }


            //si todo se ha podido validar , creamos la reserva y la guardamos
            if (valido)
            {
                Reservas nuevaReserva = new Reservas
                {
                    IdCliente = idCliente,
                    IdViaje = idViaje,
                    FechaReserva = fechaReserva,
                };
                viaje.PlazasDisponibles--;
                repoViaje.Editar(viaje);
                repo.Guardar(nuevaReserva);

            }

        }

        //Cancelar reserva
        public void CancelarReserva(int idReserva)
        {
            bool valido = true;
            Reservas reserva = repo.BuscarPorId(idReserva);

            if (reserva == null)
            {
                valido = false;
                throw new Exception("La reserva no extiste");
            }

            Viajes viaje = repoViaje.BuscarPorId(reserva.IdViaje);

            if (viaje == null)
            {
                valido = false;
                throw new Exception("El viaje no extiste");
            }


            if (valido)
            {
                repo.Eliminar(idReserva);
                viaje.PlazasDisponibles++;
                repoViaje.Editar(viaje);
            }
        }

        //Mostrar por cliente
        public List<Reservas> ListarPorCliente(int idCliente)
        {
            bool valido = true;
            Clientes cliente = repoCliente.BuscarPorId(idCliente);

            if (cliente == null)
            {
                valido = false;
                throw new Exception("El Cliente no existe");
            }

            if (valido)
            {
               return repo.BuscarPorCliente(idCliente);
            }
            else
            {
                return null;
            }
        }

        //Mostrar por Viaje

        public List<Reservas> ListarPorViaje(int idViaje)
        {
            bool valido = true;
            Viajes viaje = repoViaje.BuscarPorId(idViaje);

            if (viaje == null)
            {
                valido = false;
                throw new Exception("El viaje no existe");
            }

            if (valido)
            {
                return repo.BuscarPorViaje(idViaje);
            }
            else
            {
                return null;
            }
        }

    }
}
