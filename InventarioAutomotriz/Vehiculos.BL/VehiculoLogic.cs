
using Vehiculos.DataAccess.Interfaces;
using Vehiculos.Models;

namespace Vehiculos.BL
{
    public class VehiculoLogic
    {
        private readonly IVehiculoRepository _repository; 
        public VehiculoLogic(IVehiculoRepository repository)
        {
            _repository = repository;
        }
        public void AgregarNuevoVehiculo(Vehiculo v) => _repository.Crear(v);
        public IEnumerable<Vehiculo> ObtenerInventario() => _repository.ListarTodos();
        public void EditarVehiculo(Vehiculo v) => _repository.Actualizar(v);
        public void RemoverVehiculo(int id) => _repository.Eliminar(id);
    }
}
