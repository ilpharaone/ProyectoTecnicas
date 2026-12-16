using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using PowerGym.Modelos;
using PowerGym.Servicios;
using PowerGym.Nucleo.Servicios;

namespace PowerGym.Nucleo.Controladores
{
    public class MedicionesControlador: IMedicionesControlador
    {
        private readonly ServicioMediciones _servicio;

        public MedicionesControlador(ServicioMediciones servicio)
        {
            _servicio = servicio;
        }

        public Medicion Registrar(int idUsuario, DateTime fecha, string peso, string grasa, string masa)
        {
            return _servicio.Registrar(idUsuario, fecha,
                Convertir(peso, "peso"), Convertir(grasa, "porcentaje de grasa"), Convertir(masa, "masa muscular"));
        }

      
        private static double Convertir(string texto, string campo)
        {
            if (!double.TryParse((texto ?? "").Trim().Replace(',', '.'), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double valor))
                throw new ArgumentException($"El {campo} debe ser un número.");
            return valor;
        }
    }
}
