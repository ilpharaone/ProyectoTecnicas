using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Repositorios;

namespace PowerGym.Nucleo.Datos
{
    /// <summary>
    /// Herramienta de una sola vez: copia los CSV de la iteración 1 a la base de datos.
    /// Solo actúa si la base está vacía y los CSV existen.
    /// </summary>

    public static class ImportarDatos
    {
        private const int DesplazamientoUsuarios = 40;

        public static void ImportarSiEstaVacia(IDbContextFactory<PowerGymContexto> fabrica)
        {
            using PowerGymContexto contexto = fabrica.CreateDbContext();

            if (contexto.Personas.Any())
                return;   // ya hay datos: no se importa dos veces

            if (!File.Exists(Path.Combine(RutaDatos.Carpeta(), "usuarios.csv")))
                return;   // los CSV ya se retiraron

            var entrenadores = new RepositorioEntrenadores().ObtenerTodos();
            var usuarios = new RepositorioUsuarios().ObtenerTodos();
            var rutinas = new RepositorioRutinas().ObtenerTodos();
            var visitas = new RepositorioVisitas().ObtenerTodos();
            var mediciones = new RepositorioMediciones().ObtenerTodos();
            var clases = new RepositorioClases().ObtenerTodos();
            var insignias = new RepositorioInsignias().ObtenerTodos();
            var notificaciones = new RepositorioNotificaciones().ObtenerTodos();

            // Se ajustan los ids de usuario en todo lo que los referencia.
            foreach (var u in usuarios) u.Id += DesplazamientoUsuarios;
            foreach (var r in rutinas) r.IdUsuario += DesplazamientoUsuarios;
            foreach (var v in visitas) v.IdUsuario += DesplazamientoUsuarios;
            foreach (var m in mediciones) m.IdUsuario += DesplazamientoUsuarios;
            foreach (var i in insignias) i.IdUsuario += DesplazamientoUsuarios;
            foreach (var n in notificaciones)
            {
                // Los avisos de entrenadores conservan su id; los de usuarios se desplazan.
                if (!n.DestinatarioEsEntrenador)
                    n.IdDestinatario += DesplazamientoUsuarios;
            }

            contexto.AddRange(entrenadores);
            contexto.AddRange(usuarios);
            contexto.AddRange(clases);
            contexto.AddRange(rutinas);
            contexto.AddRange(visitas);
            contexto.AddRange(mediciones);
            contexto.AddRange(insignias);
            contexto.AddRange(notificaciones);

            // Un solo SaveChanges = una sola transacción: o entra todo o no entra nada.
            contexto.SaveChanges();
        }
    }
}
