using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Controladores;
using PowerGym.Pruebas.Falsos;
using PowerGym.Servicios;
using PowerGym.Modelos;
using Xunit;

namespace PowerGym.Pruebas
{
    public class ServicioEstadisticasPruebas
    {
        private readonly DateTime _hoy = DateTime.Today;
        private readonly RepositorioEnMemoria<Rutina> _rutinas =
            new RepositorioEnMemoria<Rutina>(r => r.Id, (r, id) => r.Id = id);
        private readonly RepositorioEnMemoria<Medicion> _mediciones =
            new RepositorioEnMemoria<Medicion>(m => m.Id, (m, id) => m.Id = id);
        private readonly RepositorioEnMemoria<Visitas> _visitas =
            new RepositorioEnMemoria<Visitas>(v => v.Id, (v, id) => v.Id = id);
        private readonly RepositorioEnMemoria<Usuario> _usuarios =
            new RepositorioEnMemoria<Usuario>(u => u.Id, (u, id) => u.Id = id);
        private readonly ServicioEstadisticas _servicio;

        
        public ServicioEstadisticasPruebas()
        {
            _usuarios.Agregar(new Usuario(0, "aaa", "Ana A", 25, 60, 1.65));
            _usuarios.Agregar(new Usuario(0, "bbb", "Beto B", 25, 70, 1.75));
            _usuarios.Agregar(new Usuario(0, "ccc", "Carla C", 25, 55, 1.60));

            for (int i = 1; i <= 3; i++)
                _visitas.Agregar(new Visitas(0, 1, _hoy.AddDays(-i)));
            _visitas.Agregar(new Visitas(0, 2, _hoy.AddDays(-1)));
            _visitas.Agregar(new Visitas(0, 3, _hoy.AddDays(-40)));   // fuera del rango: no debe contar

            _servicio = new ServicioEstadisticas(_rutinas, _mediciones, _visitas, _usuarios);
        }

        [Fact]
        public void ObtenerTopVisitantes_OrdenaPorVisitasDentroDelRango()
        {
            List<PosicionRanking> top = _servicio.ObtenerTopVisitantes(_hoy.AddDays(-10), _hoy);

            Assert.Equal(1, top[0].IdUsuario);
            Assert.Equal(3, top[0].Visitas);
            Assert.Equal(1, top[0].Posicion);
        }

        [Fact]
        public void ObtenerTopAusentes_IncluyeAQuienNoTieneVisitasEnElRango()
        {
            List<PosicionRanking> ausentes = _servicio.ObtenerTopAusentes(_hoy.AddDays(-10), _hoy);

            Assert.Equal(3, ausentes[0].IdUsuario);   // su única visita quedó fuera del rango
            Assert.Equal(0, ausentes[0].Visitas);
        }

        [Fact]
        public void ObtenerResumenMediciones_ConUnaSolaMedicion_DevuelveNull()
        {
            _mediciones.Agregar(new Medicion(0, 1, _hoy.AddDays(-5), 70, 20, 30));

            Assert.Null(_servicio.ObtenerResumenMediciones(1, _hoy.AddDays(-10), _hoy));
        }

        [Fact]
        public void ObtenerResumenMediciones_ConDosMediciones_CalculaLosCambios()
        {
            _mediciones.Agregar(new Medicion(0, 1, _hoy.AddDays(-5), 70, 20, 30));
            _mediciones.Agregar(new Medicion(0, 1, _hoy.AddDays(-1), 68, 18, 31));

            ResumenMediciones resumen = _servicio.ObtenerResumenMediciones(1, _hoy.AddDays(-10), _hoy);

            Assert.Equal(-2.0, resumen.CambioPeso, 5);
            Assert.Equal(-2.0, resumen.CambioGrasa, 5);
            Assert.Equal(1.0, resumen.CambioMasaMuscular, 5);
        }

        [Fact]
        public void ObtenerAumentos_ComparaLaPrimeraYLaUltimaAparicionDelEjercicio()
        {
            var r1 = new Rutina(0, 1, 10, "R1", _hoy.AddDays(-20), _hoy.AddDays(-10));
            r1.Agregar(new Ejercicio("Sentadilla", 3, 10, 40));
            var r2 = new Rutina(0, 1, 10, "R2", _hoy.AddDays(-9), _hoy.AddDays(-1));
            r2.Agregar(new Ejercicio("Sentadilla", 3, 10, 45));
            _rutinas.Agregar(r1);
            _rutinas.Agregar(r2);

            List<AumentoEjercicio> aumentos = _servicio.ObtenerAumentos(1, _hoy.AddDays(-30), _hoy);

            AumentoEjercicio aumento = Assert.Single(aumentos);
            Assert.Equal(5.0, aumento.Aumento, 5);
        }

        [Fact]
        public void Controlador_FechaInicioPosteriorALaFin_LanzaArgumentException()
        {
            var controlador = new EstadisticasControlador(_servicio);

            Assert.Throws<ArgumentException>(() => controlador.ObtenerTopVisitantes(_hoy, _hoy.AddDays(-1)));
        }

        [Fact]
        public void Controlador_FechaFinFutura_LanzaArgumentException()
        {
            var controlador = new EstadisticasControlador(_servicio);

            Assert.Throws<ArgumentException>(() => controlador.ObtenerTopVisitantes(_hoy.AddDays(-5), _hoy.AddDays(3)));
        }
    }
}
