using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Nucleo.Modelos;
using PowerGym.Modelos;


namespace PowerGym.Nucleo.Controladores
{
    public interface IPagosControlador
    {
        List<PagoDetalle> ObtenerPagos(string estado, string periodo);
        List<string> ObtenerPeriodos();
        List<Pago> ObtenerPagosDeUsuario(Usuario usuario);
        Factura Cobrar(int idPago);
        FacturaDetalle ObtenerFactura(Persona solicitante, int idPago);
    }
}
