using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services
{
    public class CompraService : ICompraService
    {
        private readonly IRepository<CompraCab> _compraCabRepository;
        private readonly IRepository<CompraDet> _compraDetRepository;
        private readonly IRepository<Producto> _productoRepository;
        private readonly IRepository<MovimientoCab> _movimientoCabRepository;
        private readonly IRepository<MovimientoDet> _movimientoDetRepository;

        public CompraService(
            IRepository<CompraCab> compraCabRepository,
            IRepository<CompraDet> compraDetRepository,
            IRepository<Producto> productoRepository,
            IRepository<MovimientoCab> movimientoCabRepository,
            IRepository<MovimientoDet> movimientoDetRepository)
        {
            _compraCabRepository = compraCabRepository;
            _compraDetRepository = compraDetRepository;
            _productoRepository = productoRepository;
            _movimientoCabRepository = movimientoCabRepository;
            _movimientoDetRepository = movimientoDetRepository;
        }

        public async Task<IEnumerable<CompraDto>> GetAllAsync()
        {
            try
            {
                // Obtener todas las compras con sus detalles usando Include
                var compras = await _compraCabRepository.GetAllAsync();
                
                var comprasDto = new List<CompraDto>();
                foreach (var compra in compras)
                {
                    var detalles = (await _compraDetRepository.FindAsync(cd => cd.IdCompraCab == compra.Id)).ToList();
                    
                    var detallesDto = new List<CompraDetalleDto>();
                    foreach (var detalle in detalles)
                    {
                        var producto = await _productoRepository.GetByIdAsync(detalle.IdProducto);
                        detallesDto.Add(new CompraDetalleDto
                        {
                            Id = detalle.Id,
                            IdProducto = detalle.IdProducto,
                            NombreProducto = producto?.NombreProducto ?? "",
                            Cantidad = detalle.Cantidad,
                            Precio = detalle.Precio,
                            SubTotal = detalle.SubTotal,
                            Igv = detalle.Igv,
                            Total = detalle.Total
                        });
                    }

                    comprasDto.Add(new CompraDto
                    {
                        Id = compra.Id,
                        FecRegistro = compra.FecRegistro,
                        SubTotal = compra.SubTotal,
                        Igv = compra.Igv,
                        Total = compra.Total,
                        Detalles = detallesDto
                    });
                }

                return comprasDto;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las compras: {ex.Message}", ex);
            }
        }

        public async Task<CompraDto> GetByIdAsync(int id)
        {
            try
            {
                var compra = await _compraCabRepository.GetByIdAsync(id);
                if (compra == null)
                {
                    throw new KeyNotFoundException($"Compra con ID {id} no encontrada");
                }

                var detalles = (await _compraDetRepository.FindAsync(cd => cd.IdCompraCab == compra.Id)).ToList();
                
                var detallesDto = new List<CompraDetalleDto>();
                foreach (var detalle in detalles)
                {
                    var producto = await _productoRepository.GetByIdAsync(detalle.IdProducto);
                    detallesDto.Add(new CompraDetalleDto
                    {
                        Id = detalle.Id,
                        IdProducto = detalle.IdProducto,
                        NombreProducto = producto?.NombreProducto ?? "",
                        Cantidad = detalle.Cantidad,
                        Precio = detalle.Precio,
                        SubTotal = detalle.SubTotal,
                        Igv = detalle.Igv,
                        Total = detalle.Total
                    });
                }

                return new CompraDto
                {
                    Id = compra.Id,
                    FecRegistro = compra.FecRegistro,
                    SubTotal = compra.SubTotal,
                    Igv = compra.Igv,
                    Total = compra.Total,
                    Detalles = detallesDto
                };
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la compra: {ex.Message}", ex);
            }
        }

        public async Task<CompraDto> CreateAsync(CreateCompraDto dto)
        {
            try
            {
                // Validaciones
                if (dto.Detalles == null || !dto.Detalles.Any())
                {
                    throw new ArgumentException("La compra debe tener al menos un detalle");
                }

                // Validar que todos los productos existan
                foreach (var detalle in dto.Detalles)
                {
                    var producto = await _productoRepository.GetByIdAsync(detalle.IdProducto);
                    if (producto == null)
                    {
                        throw new KeyNotFoundException($"Producto con ID {detalle.IdProducto} no encontrado");
                    }

                    if (detalle.Cantidad <= 0)
                    {
                        throw new ArgumentException($"La cantidad debe ser mayor a cero para el producto {detalle.IdProducto}");
                    }

                    if (detalle.Precio <= 0)
                    {
                        throw new ArgumentException($"El precio debe ser mayor a cero para el producto {detalle.IdProducto}");
                    }
                }

                // Crear CompraCab
                var compraCab = new CompraCab
                {
                    FecRegistro = DateTime.UtcNow,
                    SubTotal = 0,
                    Igv = 0,
                    Total = 0
                };

                var compraCabCreada = await _compraCabRepository.AddAsync(compraCab);
                await _compraCabRepository.SaveChangesAsync();

                decimal subTotalCabecera = 0;
                var detallesDto = new List<CompraDetalleDto>();

                // Crear CompraDets y actualizar productos
                foreach (var detalleDto in dto.Detalles)
                {
                    // Calcular subtotal, IGV y total del detalle
                    decimal subTotalDetalle = detalleDto.Cantidad * detalleDto.Precio;
                    decimal igvDetalle = subTotalDetalle * 0.18m;
                    decimal totalDetalle = subTotalDetalle + igvDetalle;

                    var compraDet = new CompraDet
                    {
                        IdCompraCab = compraCabCreada.Id,
                        IdProducto = detalleDto.IdProducto,
                        Cantidad = detalleDto.Cantidad,
                        Precio = detalleDto.Precio,
                        SubTotal = subTotalDetalle,
                        Igv = igvDetalle,
                        Total = totalDetalle
                    };

                    var compraDetCreada = await _compraDetRepository.AddAsync(compraDet);
                    await _compraDetRepository.SaveChangesAsync();

                    subTotalCabecera += subTotalDetalle;

                    // Actualizar el producto: Costo y PrecioVenta
                    var producto = await _productoRepository.GetByIdAsync(detalleDto.IdProducto);
                    producto.Costo = detalleDto.Precio;
                    producto.PrecioVenta = detalleDto.Precio * 1.35m;
                    await _productoRepository.UpdateAsync(producto);
                    await _productoRepository.SaveChangesAsync();

                    detallesDto.Add(new CompraDetalleDto
                    {
                        Id = compraDetCreada.Id,
                        IdProducto = compraDetCreada.IdProducto,
                        NombreProducto = producto.NombreProducto,
                        Cantidad = compraDetCreada.Cantidad,
                        Precio = compraDetCreada.Precio,
                        SubTotal = compraDetCreada.SubTotal,
                        Igv = compraDetCreada.Igv,
                        Total = compraDetCreada.Total
                    });
                }

                // Actualizar totales de CompraCab
                compraCabCreada.SubTotal = subTotalCabecera;
                compraCabCreada.Igv = subTotalCabecera * 0.18m;
                compraCabCreada.Total = compraCabCreada.SubTotal + compraCabCreada.Igv;
                await _compraCabRepository.UpdateAsync(compraCabCreada);
                await _compraCabRepository.SaveChangesAsync();

                // Crear MovimientoCab tipo Entrada
                var movimientoCab = new MovimientoCab
                {
                    FecRegistro = DateTime.UtcNow,
                    IdTipoMovimiento = TipoMovimiento.Entrada,
                    IdDocumentoOrigen = compraCabCreada.Id
                };

                var movimientoCabCreado = await _movimientoCabRepository.AddAsync(movimientoCab);
                await _movimientoCabRepository.SaveChangesAsync();

                // Crear MovimientoDets
                foreach (var detalleDto in dto.Detalles)
                {
                    var movimientoDet = new MovimientoDet
                    {
                        IdMovimientoCab = movimientoCabCreado.Id,
                        IdProducto = detalleDto.IdProducto,
                        Cantidad = detalleDto.Cantidad
                    };

                    await _movimientoDetRepository.AddAsync(movimientoDet);
                }
                await _movimientoDetRepository.SaveChangesAsync();

                return new CompraDto
                {
                    Id = compraCabCreada.Id,
                    FecRegistro = compraCabCreada.FecRegistro,
                    SubTotal = compraCabCreada.SubTotal,
                    Igv = compraCabCreada.Igv,
                    Total = compraCabCreada.Total,
                    Detalles = detallesDto
                };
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
                throw new Exception($"Error al crear la compra: {ex.Message}", ex);
            }
        }
    }
}
