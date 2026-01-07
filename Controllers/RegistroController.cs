using Microsoft.AspNetCore.Mvc;
using MiApi.Models;
using MiApi.Services;

namespace MiApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistroController : ControllerBase
    {
        private readonly IRegistroService _registroService;

        public RegistroController(IRegistroService registroService)
        {
            _registroService = registroService;
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] RegistroRequestDto request)
        {
            try
            {
                // Validar que el modelo sea válido
                if (!ModelState.IsValid)
                {
                    return BadRequest(new
                    {
                        mensaje = "Datos inválidos",
                        errores = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                    });
                }

                // Llamar al servicio de registro
                var personaCreada = await _registroService.RegistrarPersonaAsync(
                    request.RegistroDto, 
                    request.ConfirmarContrasena
                );

                // Retornar respuesta exitosa con el usuario creado
                return CreatedAtAction(
                    nameof(Registrar),
                    new { id = personaCreada.IdUsuario },
                    new
                    {
                        mensaje = "Usuario registrado exitosamente",
                        data = personaCreada
                    }
                );
            }
            catch (ArgumentException ex)
            {
                // Errores de validación (contraseñas no coinciden, longitud, etc)
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                // Errores de negocio (correo ya existe)
                return Conflict(new
                {
                    mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                // Errores internos del servidor
                return StatusCode(500, new
                {
                    mensaje = "Error interno del servidor",
                    error = ex.Message
                });
            }
        }
    }

    // DTO para la petición que incluye confirmación de contraseña
    public class RegistroRequestDto
    {
        public RegistroDto RegistroDto { get; set; } = null!;
        public string ConfirmarContrasena { get; set; } = null!;
    }
}