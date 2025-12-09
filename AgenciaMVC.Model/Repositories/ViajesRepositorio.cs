using AgenciaMVC.Model.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenciaMVC.Model.Repositories
{
    public class ViajesRepositorio
    {

        private readonly AgenciaViajesEntities _context = new AgenciaViajesEntities();


        //paralistar todos
        public List<Viajes> Seleccionar()
        {
            return _context.Viajes.ToList();

        }

        //guardar
        public void Guardar(Viajes viaje)
        {
            _context.Viajes.Add(viaje);
            _context.SaveChanges();
        }

        //Eliminar
        public void Eliminar(int id)
        {
            var viaje = _context.Viajes.Find(id);
            if (viaje != null)
            {
                _context.Viajes.Remove(viaje);
                _context.SaveChanges();
            }
        }

        //Editar
        public void Editar(Viajes viajeAztualizado)
        {
            var viajeBD = _context.Viajes.Find(viajeAztualizado.IdViaje);

            if (viajeBD != null)
            {
                viajeBD.Destino = viajeAztualizado.Destino;
                viajeBD.Precio = viajeAztualizado.Precio;
                viajeBD.PlazasDisponibles = viajeAztualizado.PlazasDisponibles;

                _context.SaveChanges();
            }
        }

        //buscar con id
        public Viajes BuscarPorId(int id)
        {
            return _context.Viajes.Find(id);
        }

    }
}
