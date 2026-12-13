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
    public class ServicioAutenticacionPruebas
    {
        private static Autenticacion CrearServicio()
        {
            var usuarios = new RepositorioEnMemoria<Usuario>(u => u.Id, (u, id) => u.Id = id);
            usuarios.Agregar(new Usuario(0, "sotoe", "Emanuel Soto", 25, 70, 1.75));

            var entrenadores = new RepositorioEnMemoria<Entrenador>(e => e.Id, (e, id) => e.Id = id);
            entrenadores.Agregar(new Entrenador(0, "moraa", "Ana Mora", 30, "Crossfit", TipoEntrenador.Gimnasio));

            return new Autenticacion(usuarios, entrenadores);
        }

        // Nombre: Metodo_Escenario_ResultadoEsperado
        [Fact]
        public void Autenticar_UsuarioExistente_DevuelveElUsuario()
        {
            Persona persona = CrearServicio().Autenticar("sotoe");

            Assert.NotNull(persona);
            Assert.IsType<Usuario>(persona);
        }

        [Fact]
        public void Autenticar_EntrenadorExistente_DevuelveEntrenador()
        {
            Assert.IsType<Entrenador>(CrearServicio().Autenticar("moraa"));
        }

        [Fact]
        public void Autenticar_NoDistingueMayusculas()
        {
            Assert.NotNull(CrearServicio().Autenticar("SOTOE"));
        }

        [Fact]
        public void Autenticar_UsuarioInexistente_DevuelveNull()
        {
            Assert.Null(CrearServicio().Autenticar("xxx"));
        }
    }
}
