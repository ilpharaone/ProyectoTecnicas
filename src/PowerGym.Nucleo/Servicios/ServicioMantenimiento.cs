using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using PowerGym.Nucleo.Modelos;
using PowerGym.Modelos;
using PowerGym.Repositorios;
using PowerGym.Nucleo.Servicios;

namespace PowerGym.Nucleo.Servicios
{
    /// <summary>Reset de contraseñas y activación o desactivación de cuentas.</summary>

    public class ServicioMantenimiento
    {
        private const string Alfabeto = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

        private readonly IRepositorio<Persona> _personas;
        private readonly ServicioContrasena _contrasenas;

        public ServicioMantenimiento(IRepositorio<Persona> personas, ServicioContrasena contrasenas)
        {
            _personas = personas;
            _contrasenas = contrasenas;
        }

        public List<Persona> Buscar(string filtro)
        {
            string texto = (filtro ?? "").Trim();
            return _personas.ObtenerTodos()
                .Where(p => texto.Length == 0
                    || p.Nombre.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0
                    || p.NombreUsuario.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(p => p.Nombre).ToList();
        }

        
        public string RestablecerContrasena(int idPersona)
        {
            Persona persona = Obtener(idPersona);
            string temporal = GenerarTemporal();

            persona.Hash = _contrasenas.Hash(temporal);
            persona.CambiarContrasena = true;   // la deberá cambiar al entrar
            _personas.Actualizar(persona);
            return temporal;
        }

        public Persona CambiarContrasena(int idPersona, string nueva)
        {
            if (string.IsNullOrEmpty(nueva) || nueva.Length < 8)
                throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");

            Persona persona = Obtener(idPersona);
            persona.Hash = _contrasenas.Hash(nueva);
            persona.CambiarContrasena= false;
            _personas.Actualizar(persona);
            return persona;
        }

        public void CambiarEstado(int idPersona, bool activo, int idQuienPide)
        {
            Persona persona = Obtener(idPersona);

            if (!activo)
            {
                if (idPersona == idQuienPide)
                    throw new ArgumentException("No puede desactivar su propia cuenta.");

                if (persona is Administrador
                    && _personas.ObtenerTodos().OfType<Administrador>().Count(a => a.Activo) <= 1)
                    throw new ArgumentException("Debe quedar al menos un administrador activo.");
            }

            persona.Activo = activo;
            _personas.Actualizar(persona);
        }

        private Persona Obtener(int idPersona)
        {
            Persona persona = _personas.ObtenerPorId(idPersona);
            if (persona == null)
                throw new KeyNotFoundException("La persona no existe.");
            return persona;
        }

        private static string GenerarTemporal()
        {
            var caracteres = new char[10];
            for (int i = 0; i < caracteres.Length; i++)
                caracteres[i] = Alfabeto[RandomNumberGenerator.GetInt32(Alfabeto.Length)];
            return new string(caracteres);
        }

    }
}
