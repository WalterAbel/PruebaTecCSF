using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IRepository<Producto> _productoRepository;

        public ProductoService(IRepository<Producto> productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public async Task<IEnumerable<ProductoDto>> GetAllAsync()
        {
            try
            {
                var productos = await _productoRepository.GetAllAsync();
                return productos.Select(p => new ProductoDto
                {
                    Id = p.Id,
                    NombreProducto = p.NombreProducto,
                    NroLote = p.NroLote,
                    FecRegistro = p.FecRegistro,
                    Costo = p.Costo,
                    PrecioVenta = p.PrecioVenta
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener los productos: {ex.Message}", ex);
            }
        }

        public async Task<ProductoDto> GetByIdAsync(int id)
        {
            try
            {
                var producto = await _productoRepository.GetByIdAsync(id);
                if (producto == null)
                {
                    throw new KeyNotFoundException($"Producto con ID {id} no encontrado");
                }

                return new ProductoDto
                {
                    Id = producto.Id,
                    NombreProducto = producto.NombreProducto,
                    NroLote = producto.NroLote,
                    FecRegistro = producto.FecRegistro,
                    Costo = producto.Costo,
                    PrecioVenta = producto.PrecioVenta
                };
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el producto: {ex.Message}", ex);
            }
        }

        public async Task<ProductoDto> CreateAsync(CreateProductoDto dto)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(dto.NombreProducto))
                {
                    throw new ArgumentException("El nombre del producto es requerido");
                }

                if (dto.Costo <= 0)
                {
                    throw new ArgumentException("El costo debe ser mayor a cero");
                }

                // Calcular PrecioVenta = Costo * 1.35
                var precioVenta = dto.Costo * 1.35m;

                var producto = new Producto
                {
                    NombreProducto = dto.NombreProducto,
                    NroLote = dto.NroLote,
                    FecRegistro = DateTime.UtcNow,
                    Costo = dto.Costo,
                    PrecioVenta = precioVenta
                };

                var productoCreado = await _productoRepository.AddAsync(producto);
                await _productoRepository.SaveChangesAsync();

                return new ProductoDto
                {
                    Id = productoCreado.Id,
                    NombreProducto = productoCreado.NombreProducto,
                    NroLote = productoCreado.NroLote,
                    FecRegistro = productoCreado.FecRegistro,
                    Costo = productoCreado.Costo,
                    PrecioVenta = productoCreado.PrecioVenta
                };
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el producto: {ex.Message}", ex);
            }
        }

        public async Task UpdateAsync(int id, UpdateProductoDto dto)
        {
            try
            {
                var producto = await _productoRepository.GetByIdAsync(id);
                if (producto == null)
                {
                    throw new KeyNotFoundException($"Producto con ID {id} no encontrado");
                }

                // Validaciones
                if (string.IsNullOrWhiteSpace(dto.NombreProducto))
                {
                    throw new ArgumentException("El nombre del producto es requerido");
                }

                if (dto.Costo <= 0)
                {
                    throw new ArgumentException("El costo debe ser mayor a cero");
                }

                // Actualizar campos
                producto.NombreProducto = dto.NombreProducto;
                producto.NroLote = dto.NroLote;
                producto.Costo = dto.Costo;
                
                // Actualizar PrecioVenta = Costo * 1.35
                producto.PrecioVenta = dto.Costo * 1.35m;

                await _productoRepository.UpdateAsync(producto);
                await _productoRepository.SaveChangesAsync();
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar el producto: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var producto = await _productoRepository.GetByIdAsync(id);
                if (producto == null)
                {
                    throw new KeyNotFoundException($"Producto con ID {id} no encontrado");
                }

                await _productoRepository.DeleteAsync(producto);
                await _productoRepository.SaveChangesAsync();
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el producto: {ex.Message}", ex);
            }
        }
    }
}
