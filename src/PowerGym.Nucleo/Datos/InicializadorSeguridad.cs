using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PowerGym.Nucleo.Modelos;
using PowerGym.Modelos;
using PowerGym.Servicios;

namespace PowerGym.Nucleo.Datos
{
    public static class InicializadorSeguridad
    {
        public const string ContrasenaInicial = "PowerGym2026";      // todas las cuentas de ejemplo
        public const string ContrasenaAdministrador = "Admin2026";   // usuario: admin

        public static void Inicializar(IDbContextFactory<PowerGymContexto> fabrica, ServicioContrasenas contrasenas)
        {
            using PowerGymContexto contexto = fabrica.CreateDbContext();

            
            List<Persona> sinClave = contexto.Personas.Where(p => p.PasswordHash == null).ToList();
            foreach (Persona persona in sinClave)
                persona.Hash = contrasenas.Hash(ContrasenaInicial);

            
            if (!contexto.Set<Administrador>().Any())
            {
                var admin = new Administrador(0, "admin", "Administrador PowerGym", 40);
                admin.Hash = contrasenas.Hash(ContrasenaAdministrador);
                contexto.Add(admin);
            }

            contexto.SaveChanges();
        }
    }
}
