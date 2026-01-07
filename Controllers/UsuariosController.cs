using Microsoft.AspNetCore.Mvc;
using MiApi.Models;
using MiApi.Services;

namespace MiApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(
            IUsuarioService usuarioService,
            ILogger<UsuariosController> logger)
        {
            _usuarioService = usuarioService;
            _logger = logger;
        }

        // GET: api/usuarios
        [HttpGet]
        public async Task<ActionResult<List<UsuarioDto>>> ObtenerTodos()
        {
            try
            {
                var usuarios = await _usuarioService.ObtenerTodosAsync();

                var result = usuarios
                    .Select(u => new UsuarioDto { Id = u.Id, Nombre = u.Nombre, Apellido = u.Apellido })
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // GET: api/usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioDto?>> ObtenerPorId(long id)
        {
            try
            {
                var usuario = await _usuarioService.ObtenerPorIdAsync(id);

                if (usuario == null)
                    return NotFound($"Usuario con ID {id} no encontrado");

                var dto = new UsuarioDto { Id = usuario.Id, Nombre = usuario.Nombre, Apellido = usuario.Apellido };
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // POST: api/usuarios
        [HttpPost]
        public async Task<ActionResult> Crear([FromBody] Usuario usuario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario.Nombre) ||
                    string.IsNullOrWhiteSpace(usuario.Apellido))
                {
                    return BadRequest("Nombre y apellido son requeridos");
                }

                var nuevoUsuario = await _usuarioService.CrearAsync(usuario);
                var dto = new UsuarioDto { Id = nuevoUsuario.Id, Nombre = nuevoUsuario.Nombre, Apellido = nuevoUsuario.Apellido };
                return CreatedAtAction(
                    nameof(ObtenerPorId), 
                    new { id = dto.Id }, 
                    dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear usuario");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // PUT: api/usuarios/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Actualizar(long id, [FromBody] Usuario usuario)
        {
            try
            {
                usuario.Id = id;
                var usuarioActualizado = await _usuarioService.ActualizarAsync(usuario);
                var dto = new UsuarioDto { Id = usuarioActualizado.Id, Nombre = usuarioActualizado.Nombre, Apellido = usuarioActualizado.Apellido };
                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar usuario {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        // DELETE: api/usuarios/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Eliminar(long id)
        {
            try
            {
                var resultado = await _usuarioService.EliminarAsync(id);

                if (!resultado)
                    return NotFound($"Usuario con ID {id} no encontrado");

                return Ok(new { mensaje = "Usuario eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar usuario {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}