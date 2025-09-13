using ProyectoTareas2.Dominio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTareas2.Datos
{
    public class FacturaRepository : IFacturaRepository
    {
        public List<Factura> GetAll()
        {
            List<Factura> lista = new List<Factura>();

            // Recupera todas las facturas
            DataTable dt = DataHelper.GetInstance().ExecuteSPQuery("SP_Recuperar_Facturas");

            foreach (DataRow row in dt.Rows)
            {
                Factura f = new Factura
                {
                    NroFactura = (int)row["nroFactura"],
                    Fecha = (DateTime)row["fecha"],
                    FormaPago = (FormaPago)row["idFormaPago"],
                    Cliente = (Cliente)row["idCliente"]
                };

                // Cargar los detalles de esa factura
                f.Detalles = GetDetalles(f.NroFactura);

                lista.Add(f);
            }

            return lista;
        }

        public Factura GetById(int nroFactura)
        {
            DataTable dt = DataHelper.GetInstance().ExecuteSPQuery(
                "SP_Recuperar_Factura_PorId", nroFactura);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            Factura f = new Factura
            {
                NroFactura = (int)row["nroFactura"],
                Fecha = (DateTime)row["fecha"],
                FormaPago = (FormaPago)row["idFormaPago"],
                Cliente = (Cliente)row["idCliente"],
                Detalles = GetDetalles(nroFactura)
            };

            return f;
        }

        public bool Save(Factura factura)
        {
            // Si nroFactura = 0 → Insertar, si no → Actualizar
            if (factura.NroFactura == 0)
            {
                // Insertar factura (SP devuelve nroFactura generado)
                object nro = DataHelper.GetInstance().ExecuteScalar(
                    "SP_Insertar_Factura",
                    factura.Fecha,
                    factura.FormaPago,
                    factura.Cliente
                );

                factura.NroFactura = Convert.ToInt32(nro);

                // Insertar los detalles
                foreach (var d in factura.Detalles)
                {
                    DataHelper.GetInstance().ExecuteSPNonQuery(
                        "SP_Insertar_DetalleFactura",
                        factura.NroFactura,
                        d.Articulo,
                        d.Cantidad
                    );
                }

                return true;
            }
            else
            {
                // Acá podés armar SP para actualizar cabecera y detalles
                return DataHelper.GetInstance().ExecuteSPNonQuery(
                    "SP_Actualizar_Factura",
                    factura.NroFactura,
                    factura.Fecha,
                    factura.FormaPago,
                    factura.Cliente
                );
            }
        }

        public bool Delete(int nroFactura)
        {
            return DataHelper.GetInstance().ExecuteSPNonQuery(
                "SP_Eliminar_Factura", nroFactura
            );
        }

        private List<DetalleFactura> GetDetalles(int nroFactura)
        {
            List<DetalleFactura> detalles = new List<DetalleFactura>();

            DataTable dt = DataHelper.GetInstance().ExecuteSPQuery(
                "SP_Recuperar_Detalles_PorFactura", nroFactura);

            foreach (DataRow row in dt.Rows)
            {
                DetalleFactura d = new DetalleFactura
                {
                    IdDetalle = (int)row["idDetalle"],
                    NroFactura = (int)row["nroFactura"],
                    Articulo = (Articulo)row["idArticulo"],
                    Cantidad = (int)row["cantidad"]
                };
                detalles.Add(d);
            }

            return detalles;
        }



        public bool Update(Factura factura)
        {
            var existente = GetById(factura.NroFactura);
            if (existente == null) return false;

            // ejemplo de actualización simple
            existente.Fecha = factura.Fecha;
            existente.Cliente = factura.Cliente;
            existente.Detalles = factura.Detalles;

            return true;
        }
    }
}
