using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PowerGym.Controladores;
using PowerGym.Modelos;
using PowerGym.Pruebas.Falsos;
using PowerGym.Servicios;
using System.Threading.Tasks;
using Xunit;

namespace PowerGym.Pruebas
{
    public class ServicioRegistroPruebas
    {
        private static readonly ServicioContrasena Contrasenas = new ServicioContrasena();

        // Arma el servicio con un entrenador (id 1) y, si se pide, un usuario "sotoe" ya existente.
        private static Registro CrearServicio(bool conUsuarioExistente = false)
        {
            var usuarios = new RepositorioEnMemoria<Usuario>(u => u.Id, (u, id) => u.Id = id);
            var entrenadores = new RepositorioEnMemoria<Entrenador>(e => e.Id, (e, id) => e.Id = id);
            var personas = new RepositorioEnMemoria<Persona>(p => p.Id, (p, id) => p.Id = id);

            entrenadores.Agregar(new Entrenador(0, "moraa", "Ana Mora", 30, "Crossfit", TipoEntrenador.Gimnasio));

            if (conUsuarioExistente)
                personas.Agregar(new Usuario(0, "sotoe", "Emanuel Soto", 25, 70, 1.75));

            return new Registro(usuarios, entrenadores, personas, Contrasenas);
        }

        [Fact]
        public void Registrar_DatosValidos_GuardaElUsuarioConContrasenaConHash()
        {
            Usuario nuevo = CrearServicio().Registrar("Pedro Alvarez", "alvarezp", 30, 80, 1.78, 1, "clave1234");

            Assert.NotEqual("clave1234", nuevo.Hash);                  // no se guarda en texto plano
            Assert.True(Contrasenas.Verificar("clave1234", nuevo.Hash));
            Assert.Equal(1, nuevo.IdEntrenador);
        }

        [Fact]
        public void Registrar_UsuarioRepetido_LanzaArgumentException()
        {
            Registro servicio = CrearServicio(conUsuarioExistente: true);

            Assert.Throws<ArgumentException>(() =>
                servicio.Registrar("Otro Soto", "SOTOE", 30, 80, 1.78, 1, "clave1234"));
        }

        [Fact]
        public void Registrar_ContrasenaCorta_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CrearServicio().Registrar("Pedro Alvarez", "alvarezp", 30, 80, 1.78, 1, "123"));
        }

        [Fact]
        public void Registrar_SinEntrenador_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CrearServicio().Registrar("Pedro Alvarez", "alvarezp", 30, 80, 1.78, null, "clave1234"));
        }

        [Fact]
        public void Registrar_EntrenadorInexistente_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CrearServicio().Registrar("Pedro Alvarez", "alvarezp", 30, 80, 1.78, 99, "clave1234"));
        }

        [Fact]
        public void SugerirNombreUsuario_UsaApellidoMasInicial()
        {
            Assert.Equal("sotoe", CrearServicio().SugerirNombreUsuario("Emanuel Soto"));
        }

        [Fact]
        public void SugerirNombreUsuario_QuitaTildes()
        {
            Assert.Equal("jimenezm", CrearServicio().SugerirNombreUsuario("María Jiménez"));
        }

        [Fact]
        public void SugerirNombreUsuario_SiYaExisteAgregaUnNumero()
        {
            Assert.Equal("sotoe2", CrearServicio(conUsuarioExistente: true).SugerirNombreUsuario("Emanuel Soto"));
        }
    }

    public class RegistroControladorPruebas
    {
        private static RegistroControlador CrearControlador()
        {
            var entrenadores = new RepositorioEnMemoria<Entrenador>(e => e.Id, (e, id) => e.Id = id);
            entrenadores.Agregar(new Entrenador(0, "moraa", "Ana Mora", 30, "Crossfit", TipoEntrenador.Gimnasio));

            var servicio = new Registro(
                new RepositorioEnMemoria<Usuario>(u => u.Id, (u, id) => u.Id = id),
                entrenadores,
                new RepositorioEnMemoria<Persona>(p => p.Id, (p, id) => p.Id = id),
                new ServicioContrasena());

            return new RegistroControlador(servicio);
        }

        [Fact]
        public void Registrar_EdadQueNoEsNumero_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CrearControlador().Registrar("Pedro Alvarez", "alvarezp", "abc", "80", "1.78", 1, "clave1234", "clave1234"));
        }

        [Fact]
        public void Registrar_ContrasenasDistintas_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CrearControlador().Registrar("Pedro Alvarez", "alvarezp", "30", "80", "1.78", 1, "clave1234", "otraClave"));
        }

        [Fact]
        public void Registrar_AceptaComaDecimalEnLaEstatura()
        {
            Usuario nuevo = CrearControlador()
                .Registrar("Pedro Alvarez", "alvarezp", "30", "80", "1,78", 1, "clave1234", "clave1234");

            Assert.Equal(1.78, nuevo.Estatura, 5);
        }
    }
}
