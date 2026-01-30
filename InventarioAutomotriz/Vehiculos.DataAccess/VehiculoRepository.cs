
using Vehiculos.DataAccess.Interfaces;
using Vehiculos.Models;

namespace Vehiculos.DataAccess
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private static List<Vehiculo> _datos = new List<Vehiculo> ();
        public void Crear (Vehiculo vehiculo) => _datos.Add (vehiculo);
        public IEnumerable<Vehiculo> ListarTodos() => _datos;
        public void Actualizar(Vehiculo vehiculo)
        {
            var index = _datos.FindIndex(v => v.Id == vehiculo.Id);
            if (index != -1) _datos[index] = vehiculo;
        }
        public void Eliminar(int id) => _datos.RemoveAll(v => v.Id == id);
    }
}
