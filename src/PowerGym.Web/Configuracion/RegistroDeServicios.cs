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
using PowerGym.Nucleo.Repositorios;
using Microsoft.AspNetCore.Components.Authorization;
using PowerGym.Web.Seguridad;
namespace PowerGym.Web.Configuracion
{
    /// <summary>
    /// Registra en el contenedor de dependencias todas las piezas de PowerGym.
    /// </summary>
    public static class RegistroDeServicios
    {
        public static IServiceCollection AgregarPowerGym(this IServiceCollection servicios)
        {
            servicios.AddSingleton<IRepositorio<Usuario>, RepositorioEf<Usuario>>();
            servicios.AddSingleton<IRepositorio<Entrenador>, RepositorioEf<Entrenador>>();
            servicios.AddSingleton<IRepositorio<Rutina>, RepositorioRutinasEf>();
            servicios.AddSingleton<IRepositorio<Visitas>, RepositorioEf<Visitas>>();
            servicios.AddSingleton<IRepositorio<Medicion>, RepositorioEf<Medicion>>();
            servicios.AddSingleton<IRepositorio<ClasesGimnasio>, RepositorioEf<ClasesGimnasio>>();
            servicios.AddSingleton<IRepositorio<Insignia>, RepositorioEf<Insignia>>();
            servicios.AddSingleton<IRepositorio<Notificacion>, RepositorioEf<Notificacion>>();
            servicios.AddSingleton<IRepositorio<Persona>, RepositorioEf<Persona>>();
            servicios.AddSingleton<IRepositorio<Pago>, RepositorioEf<Pago>>();
            servicios.AddSingleton<IRepositorio<Factura>, RepositorioEf<Factura>>();
            servicios.AddSingleton<IRepositorio<Configuracion>, RepositorioEf<Configuracion>>();

            servicios.AddSingleton<IReglaInsignia, ReglaVisitas>();
            servicios.AddSingleton<IReglaInsignia, ReglaMusculatura>();
            servicios.AddSingleton<IReglaInsignia, ReglaGrasa>();
            servicios.AddSingleton<IReglaInsignia, ReglaPocasVisitas>();
            servicios.AddSingleton<IReglaInsignia, ReglaSinProgreso>();
            servicios.AddSingleton<IReglaInsignia, ReglaObjetivosIncumplidos>();
            

            servicios.AddSingleton<Autenticacion>();
            servicios.AddSingleton<Registro>();
            servicios.AddSingleton<ServicioEntrenadores>();
            servicios.AddSingleton<ServicioRutinas>();
            servicios.AddSingleton<ServicioInsignias>();
            servicios.AddSingleton<ServicioNotificaciones>();
            servicios.AddSingleton<ServicioClases>();
            servicios.AddSingleton<Aumentos>();
            servicios.AddSingleton<ServicioInformacion>();
            servicios.AddSingleton<ServicioEstadisticas>();
            servicios.AddSingleton<ServicioConfiguracion>();
            servicios.AddSingleton<ServicioPagos>();
            servicios.AddSingleton<ServicioFacturacion>();
            servicios.AddSingleton<ServicioContrasena>();
            servicios.AddSingleton<ServicioMantenimiento>();

            servicios.AddSingleton<ILoginControlador, LoginControlador>();
            servicios.AddSingleton<IRegistroControlador, RegistroControlador>();
            servicios.AddSingleton<IMisUsuariosControlador, MisUsuariosControlador>();
            servicios.AddSingleton<IRutinasControlador, RutinasControlador>();
            servicios.AddSingleton<IAumentosControlador, AumentoControlador>();
            servicios.AddSingleton<IClasesControlador, ClasesControlador>();
            servicios.AddSingleton<IInsigniasControlador, InsigniasControlador>();
            servicios.AddSingleton<INotificacionesControlador, NotificacionesControlador>();
            servicios.AddSingleton<IInformacionControlador, InformacionControlador>();
            servicios.AddSingleton<IEstadisticasControlador, EstadisticasControlador>();
            servicios.AddSingleton<IPagosControlador, PagosControlador>();
            servicios.AddSingleton<IMantenimientoControlador, MantenimientoControlador>();
            return servicios;
        }

        public static void ConectarEventos(this IServiceProvider proveedor)
        {
            var insignias = proveedor.GetRequiredService<ServicioInsignias>();
            var notificaciones = proveedor.GetRequiredService<ServicioNotificaciones>();
            var rutinas = proveedor.GetRequiredService<ServicioRutinas>();

            proveedor.GetRequiredService<ServicioConfiguracion>().CrearPredeterminadas();
            proveedor.GetRequiredService<ServicioPagos>().ProcesarAlCargar(DateTime.Today);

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
            servicios.AddScoped<AvisoNoLeidas>();

            return servicios;
        }

        public static void CrearBaseDeDatos(this IServiceProvider proveedor)
        {
            var fabrica = proveedor.GetRequiredService<IDbContextFactory<PowerGymContexto>>();
            using (PowerGymContexto contexto = fabrica.CreateDbContext())
                contexto.Database.Migrate();
            InicializadorSeguridad.Inicializar(fabrica, proveedor.GetRequiredService<ServicioContrasena>());

            ImportadorDatos.ImportarSiEstaVacia(fabrica);
        }


    }
}
