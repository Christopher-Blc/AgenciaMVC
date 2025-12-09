using AgenciaMVC.Model.Properties;
using AgenciaMVC.Model.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace AgenciaMVC.Controller.APIs
{
    public class ViajesAPI
    {
        //o Listar viajes OK
        //o Crear viajes
        //o Modificar viaje
        //o Eliminar viaje

        public ViajesRepositorio repo = new ViajesRepositorio();

       
        //Listar
        public List<Viajes> Listar()
        {
            return repo.Seleccionar();
        }

        //Crear
        public void Crear(string destino , decimal precio ,int  plazasDisponibles)
        {
            bool valido = true;

            //comprobar campos vacios
            if (String.IsNullOrWhiteSpace(destino))
            {
                valido = false;
                throw new Exception("Por favor , rellene todos los campos.");

            }

            //comprobar precio valido
            if(precio <= 0)
            {
                valido = false;
                throw new Exception("El precio no puede ser negativo o 0");
            }

            //comprobar plazas
            if (plazasDisponibles < 0)
            {
                valido = false;
                throw new Exception("Las plazas no pueden ser inferiores a 0");
            }



            //si todo se ha podido validar , creamos el viaje y lo guardamos
            if (valido)
            {
                Viajes viajeNuevo = new Viajes
                {
                    Destino = destino,
                    Precio = precio,
                    PlazasDisponibles = plazasDisponibles
                };
                repo.Guardar(viajeNuevo);
            }

        }

        public void Editar(int idViaje , string destino, decimal precio, int plazasDisponibles)
        {
            bool valido = true;
            Viajes viaje = repo.BuscarPorId(idViaje);

            //comprobar que exista el viaje
            if (viaje == null)
            {
                valido = false;
                throw new Exception("El viaje no existe");
            }
            
            //comprobar campos vacios
            if (String.IsNullOrWhiteSpace(destino))
            {
                valido = false;
                throw new Exception("Por favor , rellene todos los campos.");

            }

            //comprobar precio valido
            if (precio <= 0)
            {
                valido = false;
                throw new Exception("El precio no puede ser negativo o 0");
            }

            //comprobar plazas
            if (plazasDisponibles < 0)
            {
                valido = false;
                throw new Exception("Las plazas no pueden ser inferiores a 0");
            }



            //si todo se ha podido validar , creamos el viaje y lo guardamos
            if (valido)
            {
                Viajes viajeNuevo = new Viajes
                {
                    IdViaje = idViaje,
                    Destino = destino,
                    Precio = precio,
                    PlazasDisponibles = plazasDisponibles
                };
                repo.Editar(viajeNuevo);
            }

        }

        //Eliminar
        public void Eliminar(int idViaje)
        {
            repo.Eliminar(idViaje);

        }

    }
}
