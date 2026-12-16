using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Pruebas.Falsos;
using PowerGym.Servicios;
using Xunit;

namespace PowerGym.Pruebas
{
    public class ServicioFacturacionPruebas
    {
        private readonly RepositorioEnMemoria<Pago> _pagos =
            new RepositorioEnMemoria<Pago>(p => p.Id, (p, id) => p.Id = id);
        private readonly ServicioFacturacion _servicio;
        private readonly Usuario _ana;

        public ServicioFacturacionPruebas()
        {
            var usuarios = new RepositorioEnMemoria<Usuario>(u => u.Id, (u, id) => u.Id = id);
            _ana = new Usuario(0, "aaa", "Ana A", 25, 60, 1.65);
            usuarios.Agregar(_ana);

            _pagos.Agregar(new Pago(0, _ana.Id, "2026-12", 25000, new DateTime(2026, 12, 20)));
            _pagos.Agregar(new Pago(0, _ana.Id, "2027-01", 25000, new DateTime(2027, 1, 20)));

            _servicio = new ServicioFacturacion(_pagos,
                new RepositorioEnMemoria<Factura>(f => f.Id, (f, id) => f.Id = id), usuarios);
        }

        [Fact]
        public void Cobrar_PagoPendiente_LoMarcaPagadoYCreaLaFactura()
        {
            Factura factura = _servicio.Cobrar(1, DateTime.Now);

            Assert.Equal(1, factura.Numero);
            Assert.Equal(EstadoPago.Pagado, _pagos.ObtenerPorId(1).Estado);
        }

        [Fact]
        public void Cobrar_DosPagos_NumeraConsecutivamente()
        {
            _servicio.Cobrar(1, DateTime.Now);

            Assert.Equal(2, _servicio.Cobrar(2, DateTime.Now).Numero);
        }

        [Fact]
        public void Cobrar_PagoYaCobrado_LanzaArgumentException()
        {
            _servicio.Cobrar(1, DateTime.Now);

            Assert.Throws<ArgumentException>(() => _servicio.Cobrar(1, DateTime.Now));
        }

        [Fact]
        public void Cobrar_PagoInexistente_LanzaKeyNotFoundException()
        {
            Assert.Throws<KeyNotFoundException>(() => _servicio.Cobrar(99, DateTime.Now));
        }

        [Fact]
        public void ObtenerFactura_DeOtroUsuario_LanzaUnauthorizedAccessException()
        {
            _servicio.Cobrar(1, DateTime.Now);
            var otro = new Usuario(50, "zzz", "Otro Usuario", 30, 70, 1.70);

            Assert.Throws<UnauthorizedAccessException>(() => _servicio.ObtenerFactura(1, otro));
        }

        [Fact]
        public void ObtenerFactura_SinCobrar_LanzaKeyNotFoundException()
        {
            Assert.Throws<KeyNotFoundException>(() => _servicio.ObtenerFactura(1, _ana));
        }
    }
}
