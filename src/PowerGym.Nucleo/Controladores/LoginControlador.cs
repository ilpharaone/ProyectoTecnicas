using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Servicios;

namespace PowerGym.Controladores
{
    class LoginControlador : ILoginControlador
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
                throw new ArgumentException("Escriba su contraseña");
            Persona persona = _servicio.Autenticar(nombreUsuario,contrasena);

            // Segunda validación: tiene que existir.
            if (persona == null)
                throw new ArgumentException("El usuario no existe.");
            if (!persona.Activo)
                throw new ArgumentException("Su cuenta esta desactivada.Contacte el administrador");
            return persona;
        }
    }
}
