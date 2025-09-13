using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTareas2.Dominio
{
    public class Articulo
    {
        public int IdArticulo { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioUnitario { get; set; }

        public override string ToString()
        {
            return $"{IdArticulo} - {Nombre} (${PrecioUnitario})";
        }
    }
}
