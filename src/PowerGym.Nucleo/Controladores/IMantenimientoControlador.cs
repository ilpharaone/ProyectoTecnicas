using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Nucleo.Modelos;

namespace PowerGym.Nucleo.Controladores
{
    public interface IMantenimientoControlador
    {
        List<Persona> Buscar(string filtro);
        string RestablecerContrasena(int idPersona);
        void CambiarEstado(int idPersona, bool activo, Persona quienPide);
        Persona CambiarContrasena(Persona persona, string nueva, string confirmacion)
    }
}
