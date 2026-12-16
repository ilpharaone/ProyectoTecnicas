using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;


namespace PowerGym.Nucleo.Controladores
{
    public interface IMedicionesControlador
    {
        Medicion Registrar(int idUsuario, DateTime fecha, string peso, string grasa, string masa);
    }
}
