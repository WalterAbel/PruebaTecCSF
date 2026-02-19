using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Application.Interfaces
{
    public interface IKardexService
    {
        Task<IEnumerable<KardexDto>> GetAllKardexAsync();
        Task<IEnumerable<MovimientoDto>> GetMovimientosByProductoAsync(int idProducto);
    }
}
