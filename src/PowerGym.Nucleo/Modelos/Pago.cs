using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Modelos
{
    /// <summary>Mensualidad de un usuario para un período (ejemplo 2026-12).</summary>

    public class Pago
    {
        private decimal _monto;

        public int Id { get; set; }
        public int IdUsuario { get; set; }
        public string Periodo { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public EstadoPago Estado { get; set; }

        public decimal Monto
        {
            get { return _monto; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("El monto debe ser mayor que cero.");
                _monto = value;
            }
        }

        public Pago(int id, int idUsuario, string periodo, decimal monto, DateTime fechaVencimiento)
        {
            Id = id;
            IdUsuario = idUsuario;
            Periodo = periodo;
            Monto = monto;
            FechaVencimiento = fechaVencimiento;
            Estado = EstadoPago.Pendiente;
        }
    }
}
