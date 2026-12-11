using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PowerGym.Controladores;
using PowerGym.Modelos;
using PowerGym.Repositorios;
using PowerGym.Servicios;
using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using PowerGym.Nucleo.Datos;

namespace PowerGym.Web.Configuracion
{
    /// <summary>
    /// Registra en el contenedorde dependencias todas las piezas de PowerGym.
    /// </summary>
    public static class RegistroDeServicios
    {
        public static IServiceCollection AgregarPowerGym(this IServiceCollection servicios)
        {
            servicios.AddSingleton<IRepositorio<Usuario>, RepositorioUsuarios>();
            servicios.AddSingleton<IRepositorio<Entrenador>, RepositorioEntrenadores>();
            servicios.AddSingleton<IRepositorio<Rutina>, RepositorioRutinas>();
            servicios.AddSingleton<IRepositorio<Visitas>, RepositorioVisitas>();
            servicios.AddSingleton<IRepositorio<Medicion>, RepositorioMediciones>();
            servicios.AddSingleton<IRepositorio<ClasesGimnasio>, RepositorioClases>();
            servicios.AddSingleton<IRepositorio<Insignia>, RepositorioInsignias>();
            servicios.AddSingleton<IRepositorio<Notificacion>, RepositorioNotificaciones>();

            servicios.AddSingleton<IReglaInsignia, ReglaVisitas>();
            servicios.AddSingleton<IReglaInsignia, ReglaMusculatura>();
            servicios.AddSingleton<IReglaInsignia, ReglaGrasa>();
            servicios.AddSingleton<IReglaInsignia, ReglaPocasVisitas>();
            servicios.AddSingleton<IReglaInsignia, ReglaSinProgreso>();
            servicios.AddSingleton<IReglaInsignia, ReglaObjetivosIncumplidos>();

            servicios.AddSingleton<ServicioAutenticacion>();
            servicios.AddSingleton<ServicioRegistro>();
            servicios.AddSingleton<ServicioEntrenadores>();
            servicios.AddSingleton<ServicioRutinas>();
            servicios.AddSingleton<ServicioInsignias>();
            servicios.AddSingleton<ServicioNotificaciones>();
            servicios.AddSingleton<ServicioClases>();
            servicios.AddSingleton<ServicioAumentos>();
            servicios.AddSingleton<ServicioInformacion>();
            servicios.AddSingleton<ServicioEstadisticas>();

            servicios.AddSingleton<ILoginControlador, LoginControlador>();
            servicios.AddSingleton<IRegistroControlador, RegistroControlador>();
            servicios.AddSingleton<IMisUsuariosControlador, MisUsuariosControlador>();
            servicios.AddSingleton<IRutinasControlador, RutinasControlador>();
            servicios.AddSingleton<IAumentosControlador, AumentosControlador>();
            servicios.AddSingleton<IClasesControlador, ClasesControlador>();
            servicios.AddSingleton<IInsigniasControlador, InsigniasControlador>();
            servicios.AddSingleton<INotificacionesControlador, NotificacionesControlador>();
            servicios.AddSingleton<IInformacionControlador, InformacionControlador>();
            servicios.AddSingleton<IEstadisticasControlador, EstadisticasControlador>();

            return servicios;
        }

        public static void ConectarEventos(this IServiceProvider proveedor)
        {
            var insignias = proveedor.GetRequiredService<ServicioInsignias>();
            var notificaciones = proveedor.GetRequiredService<ServicioNotificaciones>();
            var rutinas = proveedor.GetRequiredService<ServicioRutinas>();

            
            insignias.InsigniaOtorgada += notificaciones.AlOtorgarseInsignia;
            rutinas.RutinaAgregada += notificaciones.AlAgregarseRutina;

            notificaciones.GenerarAvisosAlCargar();
            insignias.EvaluarTodos();
        }

        public static IServiceCollection AgregarBaseDeDatos(this IServiceCollection servicios)
        {
            
            string ruta = Path.Combine(RutaDatos.Carpeta(), "powergym.db");

            
            servicios.AddDbContextFactory<PowerGymContexto>(o => o.UseSqlite($"Data Source={ruta}"));
            return servicios;
        }

        public static void CrearBaseDeDatos(this IServiceProvider proveedor)
        {
            var fabrica = proveedor.GetRequiredService<IDbContextFactory<PowerGymContexto>>();
            using var contexto = fabrica.CreateDbContext();
            contexto.Database.Migrate();   // crea las tablas si no existen
        }


    }
}
