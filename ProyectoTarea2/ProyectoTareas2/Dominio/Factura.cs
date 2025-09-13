using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTareas2.Dominio
{
    public class Factura
    {
        public int NroFactura { get; set; }
        public DateTime Fecha { get; set; }
        public Cliente Cliente { get; set; }
        public FormaPago FormaPago { get; set; }
        public List<DetalleFactura> Detalles { get; set; }

        public Factura()
        {
            Detalles = new List<DetalleFactura>();
        }

        public decimal Total
        {
            get
            {
                decimal total = 0;
                foreach (var d in Detalles)
                    total += d.Subtotal;
                return total;
            }
        }

        public override string ToString()
        {
            return $"Factura {NroFactura} - {Fecha.ToShortDateString()} - Cliente: {Cliente?.Nombre} - Total: ${Total}";
        }
    }
}
