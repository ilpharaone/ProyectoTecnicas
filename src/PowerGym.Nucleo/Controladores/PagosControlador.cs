using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Nucleo.Modelos;
using PowerGym.Nucleo.Servicios;
using PowerGym.Servicios;

namespace PowerGym.Nucleo.Controladores
{
    public class PagosControlador
    {
        private readonly ServicioPagos _pagos;
        private readonly ServicioFacturacion _facturacion;

        public PagosControlador(ServicioPagos pagos, ServicioFacturacion facturacion)
        {
            _pagos = pagos;
            _facturacion = facturacion;
        }

        public List<PagoDetalle> ObtenerPagos(string estado, string periodo)
        {
            EstadoPago? filtro = null;
            if (!string.IsNullOrEmpty(estado))
            {
                if (!Enum.TryParse(estado, out EstadoPago valor))
                    throw new ArgumentException("Estado de pago inválido.");
                filtro = valor;
            }
            return _pagos.ObtenerPagos(filtro, periodo);
        }

        public List<string> ObtenerPeriodos() => _pagos.ObtenerPeriodos();

        public List<Pago> ObtenerPagosDeUsuario(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));
            return _pagos.ObtenerPagosDeUsuario(usuario.Id);
        }

        public Factura Cobrar(int idPago) => _facturacion.Cobrar(idPago, DateTime.Now);

        public FacturaDetalle ObtenerFactura(Persona solicitante, int idPago)
        {
            if (solicitante == null)
                throw new ArgumentNullException(nameof(solicitante));
            return _facturacion.ObtenerFactura(idPago, solicitante);
        }
    }
}
