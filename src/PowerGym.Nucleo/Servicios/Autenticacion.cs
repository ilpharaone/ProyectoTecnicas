using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Repositorios;
using PowerGym.Nucleo.Servicios;

namespace PowerGym.Servicios
{
    /// <summary>
    /// Verifica usuario y contraseña de cualquier rol (usuario, entrenador o administrador).
    /// </summary>
    public class Autenticacion
    {
        private readonly IRepositorio<Persona> _personas;
        private readonly ServicioContrasena _contrasenas;

        public Autenticacion(IRepositorio<Persona> personas, ServicioContrasena contrasenas)
        {
            _personas = personas;
            _contrasenas = contrasenas;
        }

        // Devuelve la persona si usuario y contraseña coinciden; si no, null.
        public Persona Autenticar(string nombreUsuario, string contrasena)
        {
            string buscado = nombreUsuario.Trim();

            Persona persona = _personas.ObtenerTodos().FirstOrDefault(
                p => string.Equals(p.NombreUsuario, buscado, StringComparison.OrdinalIgnoreCase));

            if (persona == null)
                return null;

            return _contrasenas.Verificar(contrasena, persona.Hash) ? persona : null;
        }

    }
}
