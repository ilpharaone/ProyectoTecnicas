using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Servicios;

namespace PowerGym.Controladores
{
    public class LoginControlador : ILoginControlador
    {
        private readonly Autenticacion _servicio;

        public LoginControlador(Autenticacion servicio)
        {
            _servicio = servicio;
        }

        public Persona IniciarSesion(string nombreUsuario,string contrasena)
        {
            // Primera validación: no puede venir vacío.
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new ArgumentException("Escriba su nombre de usuario.");
            
            if (string.IsNullOrEmpty(contrasena))
                throw new ArgumentException("Escriba su contraseña.");

            Persona persona = _servicio.Autenticar(nombreUsuario,contrasena);


            if (persona == null)
                throw new ArgumentException("Usuario o contraseña incorrectos.");

            if (!persona.Activo)
                throw new ArgumentException("Su cuenta está desactivada. Contacte al administrador.");


            return persona;
        }
    }
}
