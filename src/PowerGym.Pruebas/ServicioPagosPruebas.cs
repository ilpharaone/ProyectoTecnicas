using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Modelos;
using PowerGym.Nucleo.Modelos;
using PowerGym.Pruebas.Falsos;
using PowerGym.Servicios;
using PowerGym.Nucleo.Servicios;
using Xunit;

namespace PowerGym.Pruebas
{
    public class ServicioPagosPruebas
    {
        private static readonly DateTime Hoy = new DateTime(2026, 12, 13);   // vence el 20: faltan 7 días
        private readonly RepositorioEnMemoria<Pago> _pagos =
            new RepositorioEnMemoria<Pago>(p => p.Id, (p, id) => p.Id = id);
        private readonly RepositorioEnMemoria<Notificacion> _notificaciones =
            new RepositorioEnMemoria<Notificacion>(n => n.Id, (n, id) => n.Id = id);
        private readonly ServicioPagos _servicio;

        public ServicioPagosPruebas()
        {
            var usuarios = new RepositorioEnMemoria<Usuario>(u => u.Id, (u, id) => u.Id = id);
            usuarios.Agregar(new Usuario(0, "aaa", "Ana A", 25, 60, 1.65));
            usuarios.Agregar(new Usuario(0, "bbb", "Beto B", 25, 70, 1.75));
            usuarios.Agregar(new Usuario(0, "ccc", "Carla C", 25, 55, 1.60) { Activo = false });

            var config = new ServicioConfiguracion(
                new RepositorioEnMemoria<Configuracion>(c => c.Id, (c, id) => c.Id = id));
            config.CrearPredeterminadas();

            var notificaciones = new ServicioNotificaciones(_notificaciones, usuarios,
                new RepositorioEnMemoria<Rutina>(r => r.Id, (r, id) => r.Id = id),
                new RepositorioEnMemoria<Medicion>(m => m.Id, (m, id) => m.Id = id),
                new RepositorioEnMemoria<Visitas>(v => v.Id, (v, id) => v.Id = id));

            _servicio = new ServicioPagos(_pagos, usuarios, config, notificaciones);
        }

        [Fact]
        public void GenerarMensualidades_CreaUnPagoPorUsuarioActivo()
        {
            Assert.Equal(2, _servicio.GenerarMensualidades(Hoy));   // la desactivada no se cobra
            Assert.All(_pagos.ObtenerTodos(), p => Assert.Equal("2026-12", p.Periodo));
        }

        [Fact]
        public void GenerarMensualidades_DosVeces_NoDuplica()
        {
            _servicio.GenerarMensualidades(Hoy);

            Assert.Equal(0, _servicio.GenerarMensualidades(Hoy));
            Assert.Equal(2, _pagos.ObtenerTodos().Count);
        }

        [Fact]
        public void ActualizarVencidos_PagoAtrasado_PasaAVencido()
        {
            _servicio.GenerarMensualidades(Hoy);

            _servicio.ActualizarVencidos(new DateTime(2026, 12, 21));

            Assert.All(_pagos.ObtenerTodos(), p => Assert.Equal(EstadoPago.Vencido, p.Estado));
        }

        [Fact]
        public void GenerarAvisosDeCobro_VenceEnSieteDias_AvisaUnaSolaVez()
        {
            _servicio.GenerarMensualidades(Hoy);

            Assert.Equal(2, _servicio.GenerarAvisosDeCobro(Hoy));
            Assert.Equal(0, _servicio.GenerarAvisosDeCobro(Hoy));   // no duplica
            Assert.Equal(TipoNotificacion.PagoProximo, _notificaciones.ObtenerTodos()[0].Tipo);
        }

        [Fact]
        public void GenerarAvisosDeCobro_FaltanMuchosDias_NoAvisa()
        {
            var primero = new DateTime(2026, 12, 1);   // faltan 19 días
            _servicio.GenerarMensualidades(primero);

            Assert.Equal(0, _servicio.GenerarAvisosDeCobro(primero));
        }

        [Fact]
        public void ObtenerPagos_FiltraPorEstado()
        {
            _servicio.GenerarMensualidades(Hoy);
            _servicio.ActualizarVencidos(new DateTime(2026, 12, 21));

            Assert.Empty(_servicio.ObtenerPagos(EstadoPago.Pendiente));
            Assert.Equal(2, _servicio.ObtenerPagos(EstadoPago.Vencido).Count);
        }
    }
}
