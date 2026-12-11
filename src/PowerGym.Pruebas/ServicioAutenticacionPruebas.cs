using PowerGym.Modelos;
using PowerGym.Pruebas.Falsos;
using PowerGym.Servicios;
using Xunit;

namespace PowerGym.Pruebas
{
    public class ServicioAutenticacionPruebas
    {
        private static readonly ServicioContrasenas Contrasenas = new ServicioContrasenas();

        // Un usuario (sotoe) y un entrenador (moraa), los dos con la contraseña "clave1234".
        private static ServicioAutenticacion CrearServicio()
        {
            var personas = new RepositorioEnMemoria<Persona>(p => p.Id, (p, id) => p.Id = id);

            var usuario = new Usuario(0, "sotoe", "Emanuel Soto", 25, 70, 1.75);
            usuario.PasswordHash = Contrasenas.Hash("clave1234");
            personas.Agregar(usuario);

            var entrenador = new Entrenador(0, "moraa", "Ana Mora", 30, "Crossfit", TipoEntrenador.Gimnasio);
            entrenador.PasswordHash = Contrasenas.Hash("clave1234");
            personas.Agregar(entrenador);

            return new ServicioAutenticacion(personas, Contrasenas);
        }

        [Fact]
        public void Autenticar_CredencialesCorrectas_DevuelveElUsuario()
        {
            Assert.IsType<Usuario>(CrearServicio().Autenticar("sotoe", "clave1234"));
        }

        [Fact]
        public void Autenticar_CredencialesDeEntrenador_DevuelveEntrenador()
        {
            Assert.IsType<Entrenador>(CrearServicio().Autenticar("moraa", "clave1234"));
        }

        [Fact]
        public void Autenticar_ContrasenaIncorrecta_DevuelveNull()
        {
            Assert.Null(CrearServicio().Autenticar("sotoe", "otraClave"));
        }

        [Fact]
        public void Autenticar_UsuarioInexistente_DevuelveNull()
        {
            Assert.Null(CrearServicio().Autenticar("xxx", "clave1234"));
        }

        [Fact]
        public void Autenticar_NoDistingueMayusculasEnElUsuario()
        {
            Assert.NotNull(CrearServicio().Autenticar("SOTOE", "clave1234"));
        }
    }

    public class ServicioContrasenasPruebas
    {
        private readonly ServicioContrasenas _servicio = new ServicioContrasenas();

        [Fact]
        public void Hash_DosVecesLaMismaContrasena_DaResultadosDistintos()
        {
            // Cada hash lleva una sal distinta.
            Assert.NotEqual(_servicio.Hash("clave1234"), _servicio.Hash("clave1234"));
        }

        [Fact]
        public void Verificar_ContrasenaCorrecta_DevuelveTrue()
        {
            Assert.True(_servicio.Verificar("clave1234", _servicio.Hash("clave1234")));
        }

        [Fact]
        public void Verificar_ContrasenaIncorrecta_DevuelveFalse()
        {
            Assert.False(_servicio.Verificar("otra", _servicio.Hash("clave1234")));
        }

        [Fact]
        public void Verificar_HashVacioOCorrupto_DevuelveFalse()
        {
            Assert.False(_servicio.Verificar("clave1234", null));
            Assert.False(_servicio.Verificar("clave1234", "esto-no-es-un-hash"));
        }
    }
}
