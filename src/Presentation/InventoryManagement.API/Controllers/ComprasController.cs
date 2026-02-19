using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.DTOs;

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controlador para la gestión de compras
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ComprasController : ControllerBase
    {
        private readonly ICompraService _compraService;
        private readonly ILogger<ComprasController> _logger;

        /// <summary>
        /// Constructor del controlador de compras
        /// </summary>
        /// <param name="compraService">Servicio de compras</param>
        /// <param name="logger">Logger para registro de eventos</param>
        public ComprasController(ICompraService compraService, ILogger<ComprasController> logger)
        {
            _compraService = compraService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las compras
        /// </summary>
        /// <returns>Lista de compras</returns>
        /// <response code="200">Lista de compras obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CompraDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var compras = await _compraService.GetAllAsync();
                _logger.LogInformation("Se obtuvieron {Count} compras", compras.Count());
                return Ok(compras);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener compras");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene una compra por su ID
        /// </summary>
        /// <param name="id">ID de la compra</param>
        /// <returns>Compra encontrada</returns>
        /// <response code="200">Compra encontrada</response>
        /// <response code="404">Compra no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CompraDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var compra = await _compraService.GetByIdAsync(id);
                
                if (compra == null)
                {
                    _logger.LogWarning("Compra con ID {Id} no encontrada", id);
                    return NotFound(new { message = $"Compra con ID {id} no encontrada" });
                }

                _logger.LogInformation("Compra con ID {Id} obtenida exitosamente", id);
                return Ok(compra);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener compra con ID {Id}", id);
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Registra una nueva compra
        /// </summary>
        /// <param name="compraDto">Datos de la compra a registrar</param>
        /// <returns>Compra registrada</returns>
        /// <response code="201">Compra registrada exitosamente</response>
        /// <response code="400">Datos inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(CompraDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateCompraDto compraDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Intento de registrar compra con datos inválidos");
                    return BadRequest(ModelState);
                }

                var compra = await _compraService.CreateAsync(compraDto);
                _logger.LogInformation("Compra registrada exitosamente con ID {Id}", compra.Id);
                
                return CreatedAtAction(nameof(GetById), new { id = compra.Id }, compra);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al registrar compra");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar compra");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}
