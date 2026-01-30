using Vehiculos.Models;

namespace Vehiculos.DataAccess.Interfaces
{
    public interface IVehiculoRepository
    {
        void Crear (Vehiculo vehiculo);
        IEnumerable<Vehiculo> ListarTodos();
        void Actualizar (Vehiculo vehiculo);
        void Eliminar (int id);

    }
}
