using TiendaApi.Models;

namespace TiendaApi.Bussiness.Interfaces
{
    public interface IProductService
    {
        /// Es para obtener todos los registros
        Task<List<Producto>> GetAll();
        /// Esta es para poder obtener un solo datos (funciona para tomar accion de updateo eliminacion)
        Task<Producto> GetById(int id);
        /// Par ahacer un insert
        Task<int> Create(Producto producto); // regresa Id nuevo
        /// Accion para modificar
        Task<int> Update(Producto producto); // regresa filas afectadas
        // Accion para eliminacion
        Task<int> Delete(int id);  // regresa filas afectadas
    }
}
