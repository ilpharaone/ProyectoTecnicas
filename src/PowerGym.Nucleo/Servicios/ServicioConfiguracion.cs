using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using PowerGym.Modelos;
using PowerGym.Repositorios;

namespace PowerGym.Nucleo.Servicios
{
    /// <summary>Lee los parámetros de la tabla Configuracion, con valores por defecto.</summary>

    public class ServicioConfiguracion
    {
        private static readonly Dictionary<string, string> Predeterminados = new Dictionary<string, string>
        {
            { "MontoMensual", "25000" },
            { "DiasAviso", "7" },
            { "DiaVencimiento", "20" }
        };

        private readonly IRepositorio<Configuracion> _repositorio;

        public ServicioConfiguracion(IRepositorio<Configuracion> repositorio)
        {
            _repositorio = repositorio;
        }

        public decimal MontoMensual =>
            decimal.Parse(Obtener("MontoMensual"), CultureInfo.InvariantCulture);

        
        public int DiasAviso => Math.Max(5, int.Parse(Obtener("DiasAviso")));

        public int DiaVencimiento => int.Parse(Obtener("DiaVencimiento"));

   
        public void CrearPredeterminadas()
        {
            List<Configuracion> existentes = _repositorio.ObtenerTodos();
            foreach (KeyValuePair<string, string> par in Predeterminados)
            {
                if (!existentes.Any(c => c.Clave == par.Key))
                    _repositorio.Agregar(new Configuracion(0, par.Key, par.Value));
            }
        }

        private string Obtener(string clave)
        {
            Configuracion fila = _repositorio.ObtenerTodos().FirstOrDefault(c => c.Clave == clave);
            return fila != null ? fila.Valor : Predeterminados[clave];
        }
    }
}
