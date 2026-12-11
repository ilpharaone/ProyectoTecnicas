using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Repositorios;

namespace PowerGym.Servicios
{
    /// <summary>
    /// Verifica usuario y contraseña de cualquier rol (usuario, entrenador o administrador).
    public class Autenticacion
    {
        private readonly IRepositorio<Persona> _personas;
        private readonly ServicioContrasena _contrasena;

        public Autenticacion(IRepositorio<Persona> personas,
                                         ServicioContrasena contrasena)
        {
            _personas = personas;
            _contrasena = contrasena;
        }

        public Persona Autenticar(string nombreUsuario, string contrasena)
        {
            string buscado = nombreUsuario.Trim();

            Persona persona = _personas.ObtenerTodos().FirstOrDefault(
                p => string.Equals(p.NombreUsuario, buscado, StringComparison.OrdinalIgnoreCase));

            if (persona == null)
                return null;

            return _contrasena.Verificar(contrasena, persona.Hash) ? persona : null;
        }
    }
}
