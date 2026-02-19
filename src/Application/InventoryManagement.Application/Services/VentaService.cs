using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services
{
    public class VentaService : IVentaService
    {
        private readonly IRepository<VentaCab> _ventaCabRepository;
        private readonly IRepository<VentaDet> _ventaDetRepository;
        private readonly IRepository<Producto> _productoRepository;
        private readonly IRepository<MovimientoCab> _movimientoCabRepository;
        private readonly IRepository<MovimientoDet> _movimientoDetRepository;

        public VentaService(
            IRepository<VentaCab> ventaCabRepository,
            IRepository<VentaDet> ventaDetRepository,
            IRepository<Producto> productoRepository,
            IRepository<MovimientoCab> movimientoCabRepository,
            IRepository<MovimientoDet> movimientoDetRepository)
        {
            _ventaCabRepository = ventaCabRepository;
            _ventaDetRepository = ventaDetRepository;
            _productoRepository = productoRepository;
            _movimientoCabRepository = movimientoCabRepository;
            _movimientoDetRepository = movimientoDetRepository;
        }

        public async Task<IEnumerable<VentaDto>> GetAllAsync()
        {
            try
            {
                var ventas = await _ventaCabRepository.GetAllAsync();
                
                var ventasDto = new List<VentaDto>();
                foreach (var venta in ventas)
                {
                    var detalles = (await _ventaDetRepository.FindAsync(vd => vd.IdVentaCab == venta.Id)).ToList();
                    
                    var detallesDto = new List<VentaDetalleDto>();
                    foreach (var detalle in detalles)
                    {
                        var producto = await _productoRepository.GetByIdAsync(detalle.IdProducto);
                        detallesDto.Add(new VentaDetalleDto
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

                    ventasDto.Add(new VentaDto
                    {
                        Id = venta.Id,
                        FecRegistro = venta.FecRegistro,
                        SubTotal = venta.SubTotal,
                        Igv = venta.Igv,
                        Total = venta.Total,
                        Detalles = detallesDto
                    });
                }

                return ventasDto;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las ventas: {ex.Message}", ex);
            }
        }

        public async Task<VentaDto> GetByIdAsync(int id)
        {
            try
            {
                var venta = await _ventaCabRepository.GetByIdAsync(id);
                if (venta == null)
                {
                    throw new KeyNotFoundException($"Venta con ID {id} no encontrada");
                }

                var detalles = (await _ventaDetRepository.FindAsync(vd => vd.IdVentaCab == venta.Id)).ToList();
                
                var detallesDto = new List<VentaDetalleDto>();
                foreach (var detalle in detalles)
                {
                    var producto = await _productoRepository.GetByIdAsync(detalle.IdProducto);
                    detallesDto.Add(new VentaDetalleDto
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

                return new VentaDto
                {
                    Id = venta.Id,
                    FecRegistro = venta.FecRegistro,
                    SubTotal = venta.SubTotal,
                    Igv = venta.Igv,
                    Total = venta.Total,
                    Detalles = detallesDto
                };
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la venta: {ex.Message}", ex);
            }
        }

        public async Task<VentaDto> CreateAsync(CreateVentaDto dto)
        {
            try
            {
                // Validaciones
                if (dto.Detalles == null || !dto.Detalles.Any())
                {
                    throw new ArgumentException("La venta debe tener al menos un detalle");
                }

                // Validar existencia de productos y stock disponible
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

                    // Calcular stock disponible consultando MovimientoDets
                    var movimientos = await _movimientoDetRepository.FindAsync(md => md.IdProducto == detalle.IdProducto);
                    int stockDisponible = 0;
                    
                    foreach (var movimiento in movimientos)
                    {
                        var movCab = await _movimientoCabRepository.GetByIdAsync(movimiento.IdMovimientoCab);
                        if (movCab.IdTipoMovimiento == TipoMovimiento.Entrada)
                        {
                            stockDisponible += movimiento.Cantidad;
                        }
                        else if (movCab.IdTipoMovimiento == TipoMovimiento.Salida)
                        {
                            stockDisponible -= movimiento.Cantidad;
                        }
                    }

                    if (detalle.Cantidad > stockDisponible)
                    {
                        throw new InvalidOperationException(
                            $"Stock insuficiente para el producto {producto.NombreProducto}. " +
                            $"Stock disponible: {stockDisponible}, cantidad solicitada: {detalle.Cantidad}");
                    }
                }

                // Crear VentaCab
                var ventaCab = new VentaCab
                {
                    FecRegistro = DateTime.UtcNow,
                    SubTotal = 0,
                    Igv = 0,
                    Total = 0
                };

                var ventaCabCreada = await _ventaCabRepository.AddAsync(ventaCab);
                await _ventaCabRepository.SaveChangesAsync();

                decimal subTotalCabecera = 0;
                var detallesDto = new List<VentaDetalleDto>();

                // Crear VentaDets
                foreach (var detalleDto in dto.Detalles)
                {
                    var producto = await _productoRepository.GetByIdAsync(detalleDto.IdProducto);
                    
                    // Usar el PrecioVenta del producto
                    decimal precio = producto.PrecioVenta;
                    decimal subTotalDetalle = detalleDto.Cantidad * precio;
                    decimal igvDetalle = subTotalDetalle * 0.18m;
                    decimal totalDetalle = subTotalDetalle + igvDetalle;

                    var ventaDet = new VentaDet
                    {
                        IdVentaCab = ventaCabCreada.Id,
                        IdProducto = detalleDto.IdProducto,
                        Cantidad = detalleDto.Cantidad,
                        Precio = precio,
                        SubTotal = subTotalDetalle,
                        Igv = igvDetalle,
                        Total = totalDetalle
                    };

                    var ventaDetCreada = await _ventaDetRepository.AddAsync(ventaDet);
                    await _ventaDetRepository.SaveChangesAsync();

                    subTotalCabecera += subTotalDetalle;

                    detallesDto.Add(new VentaDetalleDto
                    {
                        Id = ventaDetCreada.Id,
                        IdProducto = ventaDetCreada.IdProducto,
                        NombreProducto = producto.NombreProducto,
                        Cantidad = ventaDetCreada.Cantidad,
                        Precio = ventaDetCreada.Precio,
                        SubTotal = ventaDetCreada.SubTotal,
                        Igv = ventaDetCreada.Igv,
                        Total = ventaDetCreada.Total
                    });
                }

                // Actualizar totales de VentaCab
                ventaCabCreada.SubTotal = subTotalCabecera;
                ventaCabCreada.Igv = subTotalCabecera * 0.18m;
                ventaCabCreada.Total = ventaCabCreada.SubTotal + ventaCabCreada.Igv;
                await _ventaCabRepository.UpdateAsync(ventaCabCreada);
                await _ventaCabRepository.SaveChangesAsync();

                // Crear MovimientoCab tipo Salida
                var movimientoCab = new MovimientoCab
                {
                    FecRegistro = DateTime.UtcNow,
                    IdTipoMovimiento = TipoMovimiento.Salida,
                    IdDocumentoOrigen = ventaCabCreada.Id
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

                return new VentaDto
                {
                    Id = ventaCabCreada.Id,
                    FecRegistro = ventaCabCreada.FecRegistro,
                    SubTotal = ventaCabCreada.SubTotal,
                    Igv = ventaCabCreada.Igv,
                    Total = ventaCabCreada.Total,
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
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear la venta: {ex.Message}", ex);
            }
        }
    }
}
