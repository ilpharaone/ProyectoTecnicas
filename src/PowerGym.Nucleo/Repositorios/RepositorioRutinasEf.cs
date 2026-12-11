using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PowerGym.Nucleo.Datos;
using PowerGym.Modelos;
using PowerGym.Repositorios;

namespace PowerGym.Nucleo.Repositorios
{
    /// <summary>
    /// Igual que RepositorioEf, pero sabe actualizar una rutina junto con sus ejercicios.
    /// </summary>
    public class RepositorioRutinasEf : RepositorioEf<Rutina>
    {
        public RepositorioRutinasEf(IDbContextFactory<PowerGymContexto> fabrica) : base(fabrica)
        {
        }

        public override void Actualizar(Rutina rutina)
        {
            ValidarNoNulo(rutina);
            using PowerGymContexto contexto = Fabrica.CreateDbContext();

            // Carga la rutina guardada (sus ejercicios vienen incluidos).
            Rutina guardada = contexto.Set<Rutina>().FirstOrDefault(r => r.Id == rutina.Id);
            if (guardada == null)
                throw new KeyNotFoundException("No existe un registro con ese id.");

            // Copia nombre, fechas y versión; luego cambia los ejercicios por los nuevos.
            contexto.Entry(guardada).CurrentValues.SetValues(rutina);
            guardada.Ejercicios.Clear();
            foreach (Ejercicio ejercicio in rutina.Ejercicios)
                guardada.Ejercicios.Add(ejercicio);

            GuardarCambios(contexto);
        }
    }
}
