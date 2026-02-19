using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Application.Interfaces
{
    public interface IVentaService
    {
        Task<IEnumerable<VentaDto>> GetAllAsync();
        Task<VentaDto> GetByIdAsync(int id);
        Task<VentaDto> CreateAsync(CreateVentaDto dto);
    }
}
