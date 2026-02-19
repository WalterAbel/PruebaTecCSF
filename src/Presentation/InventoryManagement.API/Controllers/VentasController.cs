using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.DTOs;

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controlador para la gestión de ventas
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VentasController : ControllerBase
    {
        private readonly IVentaService _ventaService;
        private readonly ILogger<VentasController> _logger;

        /// <summary>
        /// Constructor del controlador de ventas
        /// </summary>
        /// <param name="ventaService">Servicio de ventas</param>
        /// <param name="logger">Logger para registro de eventos</param>
        public VentasController(IVentaService ventaService, ILogger<VentasController> logger)
        {
            _ventaService = ventaService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las ventas
        /// </summary>
        /// <returns>Lista de ventas</returns>
        /// <response code="200">Lista de ventas obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<VentaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var ventas = await _ventaService.GetAllAsync();
                _logger.LogInformation("Se obtuvieron {Count} ventas", ventas.Count());
                return Ok(ventas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener ventas");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene una venta por su ID
        /// </summary>
        /// <param name="id">ID de la venta</param>
        /// <returns>Venta encontrada</returns>
        /// <response code="200">Venta encontrada</response>
        /// <response code="404">Venta no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(VentaDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var venta = await _ventaService.GetByIdAsync(id);
                
                if (venta == null)
                {
                    _logger.LogWarning("Venta con ID {Id} no encontrada", id);
                    return NotFound(new { message = $"Venta con ID {id} no encontrada" });
                }

                _logger.LogInformation("Venta con ID {Id} obtenida exitosamente", id);
                return Ok(venta);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener venta con ID {Id}", id);
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Registra una nueva venta
        /// </summary>
        /// <param name="ventaDto">Datos de la venta a registrar</param>
        /// <returns>Venta registrada</returns>
        /// <response code="201">Venta registrada exitosamente</response>
        /// <response code="400">Datos inválidos o stock insuficiente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(VentaDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateVentaDto ventaDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Intento de registrar venta con datos inválidos");
                    return BadRequest(ModelState);
                }

                var venta = await _ventaService.CreateAsync(ventaDto);
                _logger.LogInformation("Venta registrada exitosamente con ID {Id}", venta.Id);
                
                return CreatedAtAction(nameof(GetById), new { id = venta.Id }, venta);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al registrar venta");
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Stock insuficiente al registrar venta");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar venta");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}
