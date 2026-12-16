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
    public class ServicioRutinaPruebas
    {
        private readonly RepositorioEnMemoria<Rutina> _repositorio =
            new RepositorioEnMemoria<Rutina>(r => r.Id, (r, id) => r.Id = id);
        private readonly ServicioRutinas _servicio;

        public ServicioRutinaPruebas()
        {
            _servicio = new ServicioRutinas(_repositorio);
        }

        private static List<Ejercicio> UnEjercicio() =>
            new List<Ejercicio> { new Ejercicio("Sentadilla", 3, 10, 40) };

        [Fact]
        public void Crear_ConEjercicios_GuardaLaRutinaYDisparaElEvento()
        {
            Rutina avisada = null;
            _servicio.RutinaAgregada += r => avisada = r;   // Observer: alguien escucha el evento

            Rutina nueva = _servicio.Crear(10, 2, "Fuerza", DateTime.Today, DateTime.Today.AddDays(28), UnEjercicio());

            Assert.Single(_repositorio.ObtenerTodos());
            Assert.Same(nueva, avisada);
        }

        [Fact]
        public void Crear_SinEjercicios_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                _servicio.Crear(10, 2, "Fuerza", DateTime.Today, DateTime.Today.AddDays(28), new List<Ejercicio>()));
        }

        [Fact]
        public void Crear_FechaFinAnteriorAlInicio_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                _servicio.Crear(10, 2, "Fuerza", DateTime.Today, DateTime.Today.AddDays(-1), UnEjercicio()));
        }

        [Fact]
        public void Editar_CambiaElNombreYSubeLaVersion()
        {
            Rutina rutina = _servicio.Crear(10, 2, "Fuerza", DateTime.Today, DateTime.Today.AddDays(28), UnEjercicio());

            _servicio.Editar(rutina.Id, "Fuerza 2", DateTime.Today, DateTime.Today.AddDays(30), UnEjercicio());

            Rutina guardada = _repositorio.ObtenerPorId(rutina.Id);
            Assert.Equal("Fuerza 2", guardada.Nombre);
            Assert.Equal(2, guardada.Version);
        }

        [Fact]
        public void Editar_RutinaInexistente_LanzaKeyNotFoundException()
        {
            Assert.Throws<KeyNotFoundException>(() =>
                _servicio.Editar(999, "X", DateTime.Today, DateTime.Today.AddDays(1), UnEjercicio()));
        }

        [Fact]
        public void Eliminar_RutinaExistente_LaQuitaDelRepositorio()
        {
            Rutina rutina = _servicio.Crear(10, 2, "Fuerza", DateTime.Today, DateTime.Today.AddDays(28), UnEjercicio());

            _servicio.Eliminar(rutina.Id);

            Assert.Empty(_repositorio.ObtenerTodos());
        }

        [Fact]
        public void ObtenerRutinasDeUsuario_SoloDevuelveLasDeEseUsuario_LaMasRecientePrimero()
        {
            _servicio.Crear(10, 2, "Vieja", DateTime.Today.AddDays(-60), DateTime.Today.AddDays(-30), UnEjercicio());
            _servicio.Crear(10, 2, "Nueva", DateTime.Today, DateTime.Today.AddDays(28), UnEjercicio());
            _servicio.Crear(11, 2, "De otro usuario", DateTime.Today, DateTime.Today.AddDays(28), UnEjercicio());

            List<Rutina> resultado = _servicio.ObtenerRutinasDeUsuario(10);

            Assert.Equal(2, resultado.Count);
            Assert.Equal("Nueva", resultado[0].Nombre);
        }
    }
}
