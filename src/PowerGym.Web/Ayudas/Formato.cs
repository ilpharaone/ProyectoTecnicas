using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;

namespace PowerGym.Web.Ayudas
{
    /// <summary>Formato común para mostrar cambios de peso, series, etc.</summary>
    public static class Formato
    {
        public static string Signo(double valor)
        {
            return valor.ToString("+0.##;-0.##;0", CultureInfo.InvariantCulture);
        }


        public static string ClaseDeCambio(double valor)
        {
            if (valor > 0) return "text-success";
            if (valor < 0) return "text-danger";
            return string.Empty;
        }

    }
}
