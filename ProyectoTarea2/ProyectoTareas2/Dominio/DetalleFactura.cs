using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTareas2.Dominio
{
    public class DetalleFactura
    {
        public int IdDetalle { get; set; }

        public int NroFactura { get; set; }
        public Articulo Articulo { get; set; }
        public int Cantidad { get; set; }

        public decimal Subtotal
        {
            get { return Articulo != null ? Articulo.PrecioUnitario * Cantidad : 0; }
        }

        public override string ToString()
        {
            return $"{Articulo?.Nombre} x {Cantidad} = ${Subtotal}";
        }
    }
}
