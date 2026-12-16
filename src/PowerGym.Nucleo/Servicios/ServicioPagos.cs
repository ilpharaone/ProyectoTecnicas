using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using PowerGym.Modelos;
using PowerGym.Repositorios;
using PowerGym.Nucleo.Modelos;
using PowerGym.Nucleo.Repositorios;
using PowerGym.Servicios;

namespace PowerGym.Nucleo.Servicios
{
    /// <summary>Genera las mensualidades, marca las vencidas y avisa antes del cobro.</summary>

    public class ServicioPagos
    {
        private readonly IRepositorio<Pago> _pagos;
        private readonly IRepositorio<Usuario> _usuarios;
        private readonly ServicioConfiguracion _config;
        private readonly ServicioNotificaciones _notificaciones;

        public ServicioPagos(IRepositorio<Pago> pagos, IRepositorio<Usuario> usuarios,
                             ServicioConfiguracion config, ServicioNotificaciones notificaciones)
        {
            _pagos = pagos;
            _usuarios = usuarios;
            _config = config;
            _notificaciones = notificaciones;
        }

        // Se ejecuta al iniciar la aplicación.
        public void ProcesarAlCargar(DateTime hoy)
        {
            GenerarMensualidades(hoy);
            ActualizarVencidos(hoy);
            GenerarAvisosDeCobro(hoy);
        }

        // Una mensualidad por usuario ACTIVO y por mes. Devuelve cuántas creó.
        public int GenerarMensualidades(DateTime hoy)
        {
            string periodo = hoy.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            DateTime vencimiento = CalcularVencimiento(hoy);

            var yaCobrados = new HashSet<int>(
                _pagos.ObtenerTodos().Where(p => p.Periodo == periodo).Select(p => p.IdUsuario));

            int creados = 0;
            foreach (Usuario usuario in _usuarios.ObtenerTodos().Where(u => u.Activo))
            {
                if (yaCobrados.Contains(usuario.Id))
                    continue;   // sin duplicados

                _pagos.Agregar(new Pago(0, usuario.Id, periodo, _config.MontoMensual, vencimiento));
                creados++;
            }
            return creados;
        }

        public void ActualizarVencidos(DateTime hoy)
        {
            List<Pago> atrasados = _pagos.ObtenerTodos()
                .Where(p => p.Estado == EstadoPago.Pendiente && p.FechaVencimiento.Date < hoy.Date)
                .ToList();

            foreach (Pago pago in atrasados)
            {
                pago.Estado = EstadoPago.Vencido;
                _pagos.Actualizar(pago);
            }
        }

        // Avisa a los usuarios cuya mensualidad vence dentro de la anticipación (mínimo 5 días).
        public int GenerarAvisosDeCobro(DateTime hoy)
        {
            DateTime limite = hoy.Date.AddDays(_config.DiasAviso);
            int avisos = 0;

            foreach (Pago pago in _pagos.ObtenerTodos().Where(p => p.Estado == EstadoPago.Pendiente
                     && p.FechaVencimiento.Date >= hoy.Date && p.FechaVencimiento.Date <= limite))
            {
                string mensaje = $"Su mensualidad de {pago.Periodo} vence el " +
                                 $"{pago.FechaVencimiento:dd/MM/yyyy}. Monto: " +
                                 pago.Monto.ToString("N0", CultureInfo.InvariantCulture);

                // Crear devuelve false si el aviso ya existía: una sola vez por pago.
                if (_notificaciones.Crear(pago.IdUsuario, false, TipoNotificacion.PagoProximo, mensaje))
                    avisos++;
            }
            return avisos;
        }

        public List<PagoDetalle> ObtenerPagos(EstadoPago? estado = null, string periodo = null)
        {
            Dictionary<int, Usuario> usuarios = _usuarios.ObtenerTodos().ToDictionary(u => u.Id);

            return _pagos.ObtenerTodos()
                .Where(p => estado == null || p.Estado == estado)
                .Where(p => string.IsNullOrEmpty(periodo) || p.Periodo == periodo)
                .OrderByDescending(p => p.FechaVencimiento).ThenBy(p => p.IdUsuario)
                .Select(p => new PagoDetalle(p, usuarios.TryGetValue(p.IdUsuario, out Usuario u)
                                                 ? u.Nombre : "Usuario eliminado"))
                .ToList();
        }

        public List<Pago> ObtenerPagosDeUsuario(int idUsuario)
        {
            return _pagos.ObtenerTodos().Where(p => p.IdUsuario == idUsuario)
                         .OrderByDescending(p => p.FechaVencimiento).ToList();
        }

        public List<string> ObtenerPeriodos()
        {
            return _pagos.ObtenerTodos().Select(p => p.Periodo).Distinct()
                         .OrderByDescending(p => p).ToList();
        }

        private DateTime CalcularVencimiento(DateTime hoy)
        {
            // Si el mes tiene menos días que el configurado (ejemplo 30 en febrero), usa el último.
            int dia = Math.Min(_config.DiaVencimiento, DateTime.DaysInMonth(hoy.Year, hoy.Month));
            return new DateTime(hoy.Year, hoy.Month, dia);
        }
    }
}
