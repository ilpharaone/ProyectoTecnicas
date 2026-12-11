using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PowerGym.Nucleo.Datos
{
    /// <summary>Solo se usa al crear migraciones desde la terminal.</summary>
    public class PowerGymContextoFactory : IDesignTimeDbContextFactory<PowerGymContexto>
    {
        public PowerGymContexto CreateDbContext(string[] args)
        {
            var opciones = new DbContextOptionsBuilder<PowerGymContexto>()
                .UseSqlite("Data Source=diseno.db").Options;
            return new PowerGymContexto(opciones);
        }
    }
}
