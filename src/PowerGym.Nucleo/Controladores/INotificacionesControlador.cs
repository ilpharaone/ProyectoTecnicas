using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;

namespace PowerGym.Controladores
{
    public interface INotificacionesControlador
    {

        List<Notificacion> ObtenerTimeline(Persona persona);
        void MarcarComoLeida(int idNotificacion);
        int ContarNoLeidas(Persona persona);
    }
}
