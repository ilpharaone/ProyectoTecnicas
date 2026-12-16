using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Modelos
{
    public class Factura
    {
        public int Id { get; set; }
        public int IdPago { get; set; }
        public int Numero { get; set; }          // consecutivo
        public DateTime FechaEmision { get; set; }
        public decimal Monto { get; set; }
        public string Concepto { get; set; }

        public Factura(int id, int idPago, int numero, DateTime fechaEmision, decimal monto, string concepto)
        {
            Id = id;
            IdPago = idPago;
            Numero = numero;
            FechaEmision = fechaEmision;
            Monto = monto;
            Concepto = concepto;
        }
    }
}
