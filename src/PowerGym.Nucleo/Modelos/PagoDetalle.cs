using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Modelos
{
    public class PagoDetalle
    {
        public Pago Pago { get; }
        public string NombreUsuario { get; }

        public PagoDetalle(Pago pago, string nombreUsuario)
        {
            Pago = pago;
            NombreUsuario = nombreUsuario;
        }
    }
}
