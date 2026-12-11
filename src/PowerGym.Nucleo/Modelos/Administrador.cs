using PowerGym.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Modelos
{
    /// <summary>
    /// Tercer rol del sistema: gestiona pagos y mantenimiento de usuarios.
    /// </summary>
    public class Administrador : Persona
    {
        public Administrador(int id, string nombreUsuario, string nombre, int edad)
            : base(id, nombreUsuario, nombre, edad)
        {
        }
    }
}
