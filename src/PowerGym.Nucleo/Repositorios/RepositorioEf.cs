using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PowerGym.Nucleo.Datos;
using PowerGym.Repositorios;

namespace PowerGym.Nucleo.Repositorios
{
    /// <summary>
    /// Repositorio genérico sobre la base de datos. Reemplaza a RepositorioCsv<T>:
    /// cumple el mismo contrato IRepositorio<T>, así que servicios y controladores no cambian.
    /// Cada operación abre y cierra su propio contexto (lo recomendado en Blazor Server).
    /// </summary>
    public class RepositorioEf<T> : IRepositorio<T> where T: class
    {
        protected readonly IDbContextFactory<PowerGymContexto> Fabrica;

        public RepositorioEf(IDbContextFactory<PowerGymContexto> fabrica)
        {
            Fabrica = fabrica;
        }

        public List<T> ObtenerTodos()
        {
            using PowerGymContexto contexto = Fabrica.CreateDbContext();
            // AsNoTracking: solo se lee, así EF no vigila los objetos y va más rápido.
            return contexto.Set<T>().AsNoTracking().ToList();
        }

        public T ObtenerPorId(int id)
        {
            using PowerGymContexto contexto = Fabrica.CreateDbContext();
            return contexto.Set<T>().Find(id);   // null si no existe
        }

        public virtual void Agregar(T elemento)
        {
            ValidarNoNulo(elemento);
            using PowerGymContexto contexto = Fabrica.CreateDbContext();
            contexto.Set<T>().Add(elemento);
            GuardarCambios(contexto);   // EF escribe el Id nuevo dentro del objeto
        }

        public virtual void Actualizar(T elemento)
        {
            ValidarNoNulo(elemento);
            using PowerGymContexto contexto = Fabrica.CreateDbContext();
            // Update marca el objeto completo como modificado y genera el UPDATE.
            contexto.Set<T>().Update(elemento);
            GuardarCambios(contexto);
        }

        public virtual void Eliminar(int id)
        {
            using PowerGymContexto contexto = Fabrica.CreateDbContext();
            T existente = contexto.Set<T>().Find(id);
            if (existente == null)
                throw new KeyNotFoundException("No existe un registro con ese id.");

            contexto.Set<T>().Remove(existente);
            GuardarCambios(contexto);
        }

        protected static void ValidarNoNulo(T elemento)
        {
            if (elemento == null)
                throw new ArgumentNullException(nameof(elemento));
        }

        // Traduce los errores de EF a los mismos que lanzaba el repositorio CSV.
        protected static void GuardarCambios(PowerGymContexto contexto)
        {
            try
            {
                contexto.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Se intentó actualizar o borrar una fila que ya no existe.
                throw new KeyNotFoundException("No existe un registro con ese id.");
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("No se pudo guardar en la base de datos.", ex);
            }
        }
    }
}
