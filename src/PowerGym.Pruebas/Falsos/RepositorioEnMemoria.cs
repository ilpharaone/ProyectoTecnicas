using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PowerGym.Repositorios;

namespace PowerGym.Pruebas.Falsos
{
    /// <summary>
    /// Repositorio falso que guarda todo en una lista. Permite probar servicios
    /// y controladores sin archivos ni base de datos.
    /// </summary>
    public class RepositorioEnMemoria<T> : IRepositorio<T> where T : class
    {
        private readonly List<T> _elementos = new List<T>();
        private readonly Func<T, int> _obtenerId;
        private readonly Action<T, int> _asignarId;

        // Las dos funciones le enseñan cómo leer y escribir el Id de cada tipo.
        public RepositorioEnMemoria(Func<T, int> obtenerId, Action<T, int> asignarId)
        {
            _obtenerId = obtenerId;
            _asignarId = asignarId;
        }

        public List<T> ObtenerTodos() => new List<T>(_elementos);

        public T ObtenerPorId(int id) => _elementos.FirstOrDefault(e => _obtenerId(e) == id);

        public void Agregar(T elemento)
        {
            _asignarId(elemento, _elementos.Count == 0 ? 1 : _elementos.Max(_obtenerId) + 1);
            _elementos.Add(elemento);
        }

        public void Actualizar(T elemento)
        {
            int posicion = _elementos.FindIndex(e => _obtenerId(e) == _obtenerId(elemento));
            if (posicion < 0)
                throw new KeyNotFoundException("No existe un registro con ese id.");
            _elementos[posicion] = elemento;
        }

        public void Eliminar(int id)
        {
            T existente = ObtenerPorId(id);
            if (existente == null)
                throw new KeyNotFoundException("No existe un registro con ese id.");
            _elementos.Remove(existente);
        }
    }
}
    
