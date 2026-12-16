using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Servicios;

namespace PowerGym.Nucleo.Controladores
{
    public class MantenimientoControlador: IMantenimientoControlador
    {
        private readonly ServicioMantenimiento _servicio;

        public MantenimientoControlador(ServicioMantenimiento servicio)
        {
            _servicio = servicio;
        }

        public List<Persona> Buscar(string filtro) => _servicio.Buscar(filtro);

        public string RestablecerContrasena(int idPersona) => _servicio.RestablecerContrasena(idPersona);

        public void CambiarEstado(int idPersona, bool activo, Persona quienPide)
        {
            if (quienPide == null)
                throw new ArgumentNullException(nameof(quienPide));
            _servicio.CambiarEstado(idPersona, activo, quienPide.Id);
        }

        public Persona CambiarContrasena(Persona persona, string nueva, string confirmacion)
        {
            if (persona == null)
                throw new ArgumentNullException(nameof(persona));
            if (nueva != confirmacion)
                throw new ArgumentException("Las contraseñas no coinciden.");
            return _servicio.CambiarContrasena(persona.Id, nueva);
        }
    }
}
