using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.DTOs;

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controlador para la gestión del kardex de inventario
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class KardexController : ControllerBase
    {
        private readonly IKardexService _kardexService;
        private readonly ILogger<KardexController> _logger;

        /// <summary>
        /// Constructor del controlador de kardex
        /// </summary>
        /// <param name="kardexService">Servicio de kardex</param>
        /// <param name="logger">Logger para registro de eventos</param>
        public KardexController(IKardexService kardexService, ILogger<KardexController> logger)
        {
            _kardexService = kardexService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene la lista de todos los productos con su stock actual
        /// </summary>
        /// <returns>Lista de productos con stock</returns>
        /// <response code="200">Lista de kardex obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<KardexDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllKardex()
        {
            try
            {
                var kardex = await _kardexService.GetAllKardexAsync();
                _logger.LogInformation("Se obtuvieron {Count} registros de kardex", kardex.Count());
                return Ok(kardex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener kardex");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene el historial de movimientos de un producto específico
        /// </summary>
        /// <param name="idProducto">ID del producto</param>
        /// <returns>Lista de movimientos del producto</returns>
        /// <response code="200">Movimientos obtenidos exitosamente</response>
        /// <response code="404">Producto no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{idProducto}/movimientos")]
        [ProducesResponseType(typeof(IEnumerable<MovimientoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetMovimientos(int idProducto)
        {
            try
            {
                var movimientos = await _kardexService.GetMovimientosByProductoAsync(idProducto);
                
                if (movimientos == null || !movimientos.Any())
                {
                    _logger.LogWarning("No se encontraron movimientos para el producto con ID {Id}", idProducto);
                    return NotFound(new { message = $"No se encontraron movimientos para el producto con ID {idProducto}" });
                }

                _logger.LogInformation("Se obtuvieron {Count} movimientos para el producto con ID {Id}", 
                    movimientos.Count(), idProducto);
                return Ok(movimientos);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Producto con ID {Id} no encontrado", idProducto);
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener movimientos del producto con ID {Id}", idProducto);
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}
