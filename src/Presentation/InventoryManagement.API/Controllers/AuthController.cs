using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.DTOs;

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controlador para la autenticación de usuarios
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        /// <summary>
        /// Constructor del controlador de autenticación
        /// </summary>
        /// <param name="authService">Servicio de autenticación</param>
        /// <param name="logger">Logger para registro de eventos</param>
        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Inicia sesión de un usuario
        /// </summary>
        /// <param name="loginDto">Datos de inicio de sesión</param>
        /// <returns>Token de autenticación</returns>
        /// <response code="200">Login exitoso</response>
        /// <response code="400">Datos inválidos</response>
        /// <response code="401">Credenciales incorrectas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDto loginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Intento de login con datos inválidos");
                    return BadRequest(ModelState);
                }

                var result = await _authService.LoginAsync(loginDto);
                
                if (result == null)
                {
                    _logger.LogWarning("Intento de login fallido para usuario: {Username}", loginDto.Username);
                    return Unauthorized(new { message = "Credenciales incorrectas" });
                }

                _logger.LogInformation("Login exitoso para usuario: {Username}", loginDto.Username);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar login");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        /// <summary>
        /// Registra un nuevo usuario
        /// </summary>
        /// <param name="registerDto">Datos de registro</param>
        /// <returns>Usuario registrado</returns>
        /// <response code="201">Usuario creado exitosamente</response>
        /// <response code="400">Datos inválidos o usuario ya existe</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterDto registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Intento de registro con datos inválidos");
                    return BadRequest(ModelState);
                }

                var result = await _authService.RegisterAsync(registerDto);
                
                if (result == null)
                {
                    _logger.LogWarning("Intento de registro fallido para usuario: {Username}", registerDto.Username);
                    return BadRequest(new { message = "El usuario ya existe o los datos son inválidos" });
                }

                _logger.LogInformation("Registro exitoso para usuario: {Username}", registerDto.Username);
                return CreatedAtAction(nameof(RegisterAsync), new { username = registerDto.Username }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar registro");
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}
