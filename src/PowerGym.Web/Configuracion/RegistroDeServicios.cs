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
using Microsoft.AspNetCore.Components.Authorization;
using PowerGym.Web.Seguridad;

namespace PowerGym.Web.Configuracion
{
    /// <summary>
    /// Registra en el contenedorde dependencias todas las piezas de PowerGym.
    /// </summary>
    public static class RegistroDeServicios
    {
        public static IServiceCollection AgregarPowerGym(this IServiceCollection servicios)
        {
            // Repositorios de base de datos (reemplazan a los CSV).
            servicios.AddSingleton<IRepositorio<Usuario>, RepositorioEf<Usuario>>();
            servicios.AddSingleton<IRepositorio<Entrenador>, RepositorioEf<Entrenador>>();
            servicios.AddSingleton<IRepositorio<Rutina>, RepositorioRutinasEf>();
            servicios.AddSingleton<IRepositorio<Visitas>, RepositorioEf<Visitas>>();
            servicios.AddSingleton<IRepositorio<Medicion>, RepositorioEf<Medicion>>();
            servicios.AddSingleton<IRepositorio<ClasesGimnasio>, RepositorioEf<ClasesGimnasio>>();
            servicios.AddSingleton<IRepositorio<Insignia>, RepositorioEf<Insignia>>();
            servicios.AddSingleton<IRepositorio<Notificacion>, RepositorioEf<Notificacion>>();
            servicios.AddSingleton<IRepositorio<Persona>, RepositorioEf<Persona>>();
            servicios.AddSingleton<ServicioContrasenas>();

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
        public static IServiceCollection AgregarSeguridad(this IServiceCollection servicios)
        {
            servicios.AddScoped<ServicioSesion>();
            servicios.AddScoped<ProveedorAutenticacion>();
            servicios.AddScoped<AuthenticationStateProvider>(p => p.GetRequiredService<ProveedorAutenticacion>());
            servicios.AddAuthorizationCore();
            return servicios;
        }

        public static void CrearBaseDeDatos(this IServiceProvider proveedor)
        {
            var fabrica = proveedor.GetRequiredService<IDbContextFactory<PowerGymContexto>>();
            using (PowerGymContexto contexto = fabrica.CreateDbContext())
                contexto.Database.Migrate();                

            ImportadorDatos.ImportarSiEstaVacia(fabrica);
            InicializadorSeguridad.Inicializar(fabrica, proveedor.GetRequiredService<ServicioContrasena>());
        }


    }
}
