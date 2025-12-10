using AgenciaMVC.Model.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgenciaMVC.Model.Repositories
{
    public class ReservasRepositorio
    {

        private readonly AgenciaViajesEntities _context = new AgenciaViajesEntities();


        //paralistar todos
        public List<Reservas> Seleccionar()
        {
            return _context.Reservas.ToList();

        }

        //guardar
        public void Guardar(Reservas reserva)
        {
            _context.Reservas.Add(reserva);
            _context.SaveChanges();
        }

        //Eliminar
        public void Eliminar(int id)
        {
            var reserva = _context.Reservas.Find(id);
            if (reserva != null)
            {
                _context.Reservas.Remove(reserva);
                _context.SaveChanges();
            }
        }

        //Editar
        public void Editar(Reservas reservaActualizada)
        {
            var reservaBD = _context.Reservas.Find(reservaActualizada.IdReserva);

            if (reservaBD != null)
            {
                reservaBD.IdCliente = reservaActualizada.IdCliente;
                reservaBD.IdViaje = reservaActualizada.IdViaje;
                reservaBD.FechaReserva = reservaActualizada.FechaReserva;

                _context.SaveChanges();
            }
        }

        //Buscar por id
        public Reservas BuscarPorId(int id)
        {
            return _context.Reservas.Find(id);
        }

        //Buscar por Cliente
        public List<Reservas> BuscarPorCliente(int idCliente)
        {
            return _context.Reservas.Where(r => r.IdCliente == idCliente).ToList();
        }

        //Buscar por Viaje
        public List<Reservas> BuscarPorViaje(int idViaje)
        {
            return _context.Reservas.Where(r => r.IdViaje == idViaje).ToList();
        }
    }
}
