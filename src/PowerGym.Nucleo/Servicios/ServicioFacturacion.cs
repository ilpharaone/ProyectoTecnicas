using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Nucleo.Modelos;
using PowerGym.Modelos;
using PowerGym.Repositorios;

namespace PowerGym.Nucleo.Servicios
{
    /// <summary>Registra el cobro de una mensualidad y genera su factura.</summary>

    public class ServicioFacturacion
    {
        private readonly IRepositorio<Pago> _pagos;
        private readonly IRepositorio<Factura> _facturas;
        private readonly IRepositorio<Usuario> _usuarios;

        public ServicioFacturacion(IRepositorio<Pago> pagos, IRepositorio<Factura> facturas,
                                   IRepositorio<Usuario> usuarios)
        {
            _pagos = pagos;
            _facturas = facturas;
            _usuarios = usuarios;
        }

        public Factura Cobrar(int idPago, DateTime ahora)
        {
            Pago pago = _pagos.ObtenerPorId(idPago);
            if (pago == null)
                throw new KeyNotFoundException("El pago no existe.");
            if (pago.Estado == EstadoPago.Pagado)
                throw new ArgumentException("Este pago ya fue cobrado.");

            pago.Estado = EstadoPago.Pagado;
            _pagos.Actualizar(pago);

      
            int numero = _facturas.ObtenerTodos().Select(f => f.Numero).DefaultIfEmpty(0).Max() + 1;
            var factura = new Factura(0, pago.Id, numero, ahora, pago.Monto, $"Mensualidad {pago.Periodo}");
            _facturas.Agregar(factura);
            return factura;
        }

        public FacturaDetalle ObtenerFactura(int idPago, Persona solicitante)
        {
            Factura factura = _facturas.ObtenerTodos().FirstOrDefault(f => f.IdPago == idPago);
            if (factura == null)
                throw new KeyNotFoundException("Este pago todavía no tiene factura.");

            Pago pago = _pagos.ObtenerPorId(idPago);


            if (solicitante is Usuario && pago.IdUsuario != solicitante.Id)
                throw new UnauthorizedAccessException("No puede ver esta factura.");

            Usuario cliente = _usuarios.ObtenerPorId(pago.IdUsuario);
            return new FacturaDetalle(factura, cliente != null ? cliente.Nombre : "Usuario eliminado",
                                      cliente != null ? cliente.NombreUsuario : "", pago.Periodo);
        }
    }
}
