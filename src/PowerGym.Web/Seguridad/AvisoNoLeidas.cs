using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PowerGym.Web.Seguridad
{
    /// <summary>
    /// Avisa al menú que cambió algo en las notificaciones, para que actualice el contador.
    /// Es scoped: una por pestaña del navegador.
    /// </summary>
    public class AvisoNoLeidas
    {
        public event Action Cambio;

        public void Avisar() => Cambio?.Invoke();
    }
}
