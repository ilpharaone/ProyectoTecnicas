using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Repositorios;
using PowerGym.Servicios;
namespace PowerGym.Nucleo.Servicios
{
    public class ServicioMediciones
    {
        private readonly IRepositorio<Medicion> _mediciones;
        private readonly IRepositorio<Usuario> _usuarios;
        private readonly ServicioInsignias _insignias;

        public ServicioMediciones(IRepositorio<Medicion> mediciones, IRepositorio<Usuario> usuarios,
                                  ServicioInsignias insignias)
        {
            _mediciones = mediciones;
            _usuarios = usuarios;
            _insignias = insignias;
        }

        public Medicion Registrar(int idUsuario, DateTime fecha, double peso, double grasa, double masa)
        {
            if (fecha.Date > DateTime.Today)
                throw new ArgumentException("La fecha de la medición no puede ser futura.");

            Usuario usuario = _usuarios.ObtenerPorId(idUsuario);
            if (usuario == null)
                throw new KeyNotFoundException("El usuario no existe.");

            
            var medicion = new Medicion(0, idUsuario, fecha.Date, peso, grasa, masa);
            _mediciones.Agregar(medicion);

           
            bool esLaUltima = !_mediciones.ObtenerTodos()
                .Any(m => m.IdUsuario == idUsuario && m.Fecha.Date > fecha.Date);
            if (esLaUltima)
            {
                usuario.Peso = peso;
                _usuarios.Actualizar(usuario);
            }

            _insignias.EvaluarUsuario(idUsuario);   // puede ganar logros o perder "Sin rastro"
            return medicion;
        }

    }
}
