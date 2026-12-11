using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PowerGym.Web.Configuracion;

namespace PowerGym.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                    builder.Services.AgregarBaseDeDatos();
                    builder.Services.AgregarPowerGym();          

                    var app = builder.Build();
                    app.services.CrearBaseDeDatos();
                    app.Services.ConectarEventos();
                });
    }
}
