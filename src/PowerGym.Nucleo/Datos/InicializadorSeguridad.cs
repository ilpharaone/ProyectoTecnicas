using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.Modelos;
using PowerGym.Servicios;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Datos
{
    public class InicializadorSeguridad
    {
        public const string ContrasenaInicial = "PowerGym2026";      // todas las cuentas de ejemplo
        public const string ContrasenaAdministrador = "Admin2026";   // usuario: admin

        public static void Inicializar(IDbContextFactory<PowerGymContexto> fabrica, ServicioContrasena contrasenas)
        {
            using PowerGymContexto contexto = fabrica.CreateDbContext();

            // 1) Quien no tiene contraseña recibe la inicial.
            List<Persona> sinClave = contexto.Personas.Where(p => p.Hash == null).ToList();
            foreach (Persona persona in sinClave)
                persona.Hash = contrasenas.Hash(ContrasenaInicial);

            // 2) Debe existir al menos un administrador.
            if (!contexto.Set<Administrador>().Any())
            {
                var admin = new Administrador(0, "admin", "Administrador PowerGym", 40);
                admin.PasswordHash = contrasenas.Hash(ContrasenaAdministrador);
                contexto.Add(admin);
            }

            contexto.SaveChanges();
        }
    }
}
