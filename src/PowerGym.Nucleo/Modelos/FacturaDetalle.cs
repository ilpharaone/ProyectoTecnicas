using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Modelos
{
    public class FacturaDetalle
    {
        public Factura Factura { get; }
        public string Cliente { get; }
        public string NombreUsuario { get; }
        public string Periodo { get; }

        public FacturaDetalle(Factura factura, string cliente, string nombreUsuario, string periodo)
        {
            Factura = factura;
            Cliente = cliente;
            NombreUsuario = nombreUsuario;
            Periodo = periodo;
        }
    }
}
