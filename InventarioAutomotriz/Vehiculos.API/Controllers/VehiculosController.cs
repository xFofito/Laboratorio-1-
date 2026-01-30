using Microsoft.AspNetCore.Mvc;
using Vehiculos.BL;
using Vehiculos.Models;

namespace Vehiculos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiculosController : ControllerBase
    {
        private readonly VehiculoLogic _logic;

        public VehiculosController(VehiculoLogic logic)
        {
            _logic = logic;
        }

        [cite_start]
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_logic.ObtenerInventario());
        }

        [cite_start]// C - Create (Crear vehículo) [cite: 24, 40]
        [HttpPost]
        public IActionResult Create([FromBody] Vehiculo vehiculo)
        {
            _logic.AgregarNuevoVehiculo(vehiculo);
            return StatusCode(201, "Vehículo creado con éxito"); // Código de estado 201 
        }

        [cite_start]// U - Update (Actualizar) [cite: 27, 40]
        [HttpPut]
        public IActionResult Update([FromBody] Vehiculo vehiculo)
        {
            _logic.EditarVehiculo(vehiculo);
            return Ok("Vehículo actualizado");
        }

        [cite_start]// D - Delete (Eliminar) [cite: 28, 40]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _logic.RemoverVehiculo(id);
            return Ok("Vehículo eliminado");
        }
    }
}