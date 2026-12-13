using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Nucleo.Modelos;

namespace PowerGym.Web.Seguridad
{
    /// <summary>
    /// Guarda la persona que inició sesión. Es "scoped": hay una por pestaña del navegador.
    /// </summary>
    public class ServicioSesion
    {
        public Persona Persona { get; private set; }
        public bool HaIniciado => Persona != null;

        public string Rol => Persona switch
        {
            Administrador _ => "Administrador",
            Entrenador _ => "Entrenador",
            Usuario _ => "Usuario",
            _ => string.Empty
        };

        public void Iniciar(Persona persona) => Persona = persona;
        public void Cerrar() => Persona = null;

    }
}
