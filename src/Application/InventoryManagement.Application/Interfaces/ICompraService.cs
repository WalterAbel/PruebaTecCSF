using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Application.Interfaces
{
    public interface ICompraService
    {
        Task<IEnumerable<CompraDto>> GetAllAsync();
        Task<CompraDto> GetByIdAsync(int id);
        Task<CompraDto> CreateAsync(CreateCompraDto dto);
    }
}
