using ProyectoTareas2.Datos;
using ProyectoTareas2.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoTareas2.Servicio
{
    public class FacturaService : IFacturaService
    {
        private readonly IFacturaRepository _repo;

        public FacturaService(IFacturaRepository repo)
        {
            _repo = repo;
        }

        public List<Factura> GetAll()
        {
            return _repo.GetAll();
        }

        public Factura GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool Save(Factura factura)
        {
            return _repo.Save(factura);
        }

        public bool Update(Factura factura)
        {
            return _repo.Update(factura);
        }

        public bool Delete(int id)
        {
            return _repo.Delete(id);
        }
    }
}
