using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services
{
    public class KardexService : IKardexService
    {
        private readonly IRepository<Producto> _productoRepository;
        private readonly IRepository<MovimientoDet> _movimientoDetRepository;
        private readonly IRepository<MovimientoCab> _movimientoCabRepository;

        public KardexService(
            IRepository<Producto> productoRepository,
            IRepository<MovimientoDet> movimientoDetRepository,
            IRepository<MovimientoCab> movimientoCabRepository)
        {
            _productoRepository = productoRepository;
            _movimientoDetRepository = movimientoDetRepository;
            _movimientoCabRepository = movimientoCabRepository;
        }

        public async Task<IEnumerable<KardexDto>> GetAllKardexAsync()
        {
            try
            {
                var productos = await _productoRepository.GetAllAsync();
                var kardexList = new List<KardexDto>();

                foreach (var producto in productos)
                {
                    // Calcular stock actual: sum(entradas) - sum(salidas) de MovimientoDets
                    var movimientos = await _movimientoDetRepository.FindAsync(md => md.IdProducto == producto.Id);
                    int stockActual = 0;

                    foreach (var movimiento in movimientos)
                    {
                        var movimientoCab = await _movimientoCabRepository.GetByIdAsync(movimiento.IdMovimientoCab);
                        
                        if (movimientoCab.IdTipoMovimiento == TipoMovimiento.Entrada)
                        {
                            stockActual += movimiento.Cantidad;
                        }
                        else if (movimientoCab.IdTipoMovimiento == TipoMovimiento.Salida)
                        {
                            stockActual -= movimiento.Cantidad;
                        }
                    }

                    kardexList.Add(new KardexDto
                    {
                        IdProducto = producto.Id,
                        NombreProducto = producto.NombreProducto,
                        StockActual = stockActual,
                        Costo = producto.Costo,
                        PrecioVenta = producto.PrecioVenta
                    });
                }

                return kardexList;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el kardex: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<MovimientoDto>> GetMovimientosByProductoAsync(int idProducto)
        {
            try
            {
                // Validar que el producto existe
                var producto = await _productoRepository.GetByIdAsync(idProducto);
                if (producto == null)
                {
                    throw new KeyNotFoundException($"Producto con ID {idProducto} no encontrado");
                }

                // Obtener todos los movimientos del producto
                var movimientosDetalle = await _movimientoDetRepository.FindAsync(md => md.IdProducto == idProducto);
                var movimientosDto = new List<MovimientoDto>();

                foreach (var movimientoDet in movimientosDetalle)
                {
                    var movimientoCab = await _movimientoCabRepository.GetByIdAsync(movimientoDet.IdMovimientoCab);
                    
                    string tipoMovimiento = movimientoCab.IdTipoMovimiento == TipoMovimiento.Entrada 
                        ? "Entrada" 
                        : "Salida";

                    movimientosDto.Add(new MovimientoDto
                    {
                        FechaRegistro = movimientoCab.FecRegistro,
                        TipoMovimiento = tipoMovimiento,
                        Cantidad = movimientoDet.Cantidad
                    });
                }

                // Ordenar por fecha de registro
                return movimientosDto.OrderBy(m => m.FechaRegistro);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener los movimientos del producto: {ex.Message}", ex);
            }
        }
    }
}
