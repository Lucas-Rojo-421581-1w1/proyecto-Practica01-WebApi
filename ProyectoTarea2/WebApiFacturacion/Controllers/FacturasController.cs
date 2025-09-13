using Microsoft.AspNetCore.Mvc;
using ProyectoTareas.Datos;
using ProyectoTareas.Dominio;   
using ProyectoTareas.Servicio; 
using System.Collections.Generic;

namespace WebApiFacturacion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturasController : ControllerBase
    {
        private readonly FacturaService _service;

        public FacturasController()
        {
         
            _service = new FacturaService(new FacturaRepository());
        }

        public FacturasController(FacturaService service)
        {
            _service = service;
        }


     
        [HttpGet]
        public ActionResult<IEnumerable<Factura>> GetAll()
        {
            var facturas = _service.GetAll();
            return Ok(facturas);
        }

        
        [HttpGet("{id}")]
        public ActionResult<Factura> GetById(int id)
        {
            var factura = _service.GetById(id);
            if (factura == null)
                return NotFound();
            return Ok(factura);
        }

        
        [HttpPost]
        public ActionResult Create([FromBody] Factura nuevaFactura)
        {
            if (nuevaFactura == null)
                return BadRequest();

            bool resultado = _service.Save(nuevaFactura);

            if (resultado)
                return CreatedAtAction(nameof(GetById), new { id = nuevaFactura.NroFactura }, nuevaFactura);

            return StatusCode(500, "No se pudo insertar la factura.");
        }

      
        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] Factura factura)
        {
            if (factura == null || factura.NroFactura != id)
                return BadRequest();

            bool resultado = _service.Update(factura);

            if (resultado)
                return NoContent();

            return NotFound();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            bool resultado = _service.Delete(id);

            if (resultado)
                return NoContent();

            return NotFound();
        }
    }
}