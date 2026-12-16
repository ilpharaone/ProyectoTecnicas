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
    public class ServicioClasesPruebas
    {
        private readonly RepositorioEnMemoria<ClasesGimnasio> _clases =
            new RepositorioEnMemoria<ClasesGimnasio>(c => c.Id, (c, id) => c.Id = id);
        private readonly RepositorioEnMemoria<Visitas> _visitas =
            new RepositorioEnMemoria<Visitas>(v => v.Id, (v, id) => v.Id = id);
        private readonly ServicioClases _servicio;

        public ServicioClasesPruebas()
        {
            var entrenadores = new RepositorioEnMemoria<Entrenador>(e => e.Id, (e, id) => e.Id = id);
            _servicio = new ServicioClases(_clases, _visitas, entrenadores);
        }

        
        private int AgregarYoga(int cupo)
        {
            var yoga = new Yoga(0, 1, "Yoga", DateTime.Today.AddDays(1), cupo);
            _clases.Agregar(yoga);
            return yoga.Id;
        }

        [Fact]
        public void Inscribir_ClaseConCupo_RegistraLaVisitaYSumaUnInscrito()
        {
            int idClase = AgregarYoga(cupo: 5);

            _servicio.Inscribir(idUsuario: 10, idClase);

            Assert.Equal(1, _clases.ObtenerPorId(idClase).InscritosActuales);
            Visitas visita = Assert.Single(_visitas.ObtenerTodos());
            Assert.Equal(idClase, visita.IdClase);   // la asistencia cuenta como visita
        }

        [Fact]
        public void Inscribir_DosVeces_LanzaArgumentException()
        {
            int idClase = AgregarYoga(cupo: 5);
            _servicio.Inscribir(10, idClase);

            Assert.Throws<ArgumentException>(() => _servicio.Inscribir(10, idClase));
        }

        [Fact]
        public void Inscribir_ClaseLlena_LanzaArgumentException()
        {
            int idClase = AgregarYoga(cupo: 1);
            _servicio.Inscribir(10, idClase);

            Assert.Throws<ArgumentException>(() => _servicio.Inscribir(11, idClase));
        }

        [Fact]
        public void Inscribir_GimnasioLibre_LanzaArgumentException()
        {
            var libre = new GimnasioLibre(0, 1, "Gimnasio abierto", DateTime.Today.AddDays(1), 50);
            _clases.Agregar(libre);

            Assert.Throws<ArgumentException>(() => _servicio.Inscribir(10, libre.Id));
        }

        [Fact]
        public void Inscribir_ClaseInexistente_LanzaKeyNotFoundException()
        {
            Assert.Throws<KeyNotFoundException>(() => _servicio.Inscribir(10, 999));
        }

        [Fact]
        public void EstaInscrito_DespuesDeInscribirse_DevuelveTrue()
        {
            int idClase = AgregarYoga(cupo: 5);
            _servicio.Inscribir(10, idClase);

            Assert.True(_servicio.EstaInscrito(10, idClase));
            Assert.False(_servicio.EstaInscrito(11, idClase));
        }
    }
}
