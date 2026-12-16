using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Modelos
{
    /// <summary>Parámetro del sistema (clave y valor), ejemplo MontoMensual.</summary>

    public class Configuracion
    {
        public int Id { get; set; }
        public string Clave { get; set; }
        public string Valor { get; set; }

        public Configuracion(int id, string clave, string valor)
        {
            Id = id;
            Clave = clave;
            Valor = valor;
        }
    }
}
