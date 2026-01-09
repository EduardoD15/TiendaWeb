using Microsoft.AspNetCore.Mvc;
using MiApi.Models;
using MiApi.Services;

namespace MiApi.Controllers
{
 [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        /// <summary>
        /// Autentica un usuario y genera un token JWT
        /// </summary>
        /// <param name="loginDto">Credenciales del usuario (correo y contraseña)</param>
        /// <returns>Token JWT y datos del usuario autenticado</returns>
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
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

                // Llamar al servicio de login
                var resultado = await _loginService.LoginAsync(loginDto);

                // Retornar respuesta exitosa con el token
                return Ok(new
                {
                    mensaje = "Login exitoso",
                    data = resultado
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                // Credenciales inválidas
                return Unauthorized(new
                {
                    mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                // Error interno del servidor
                return StatusCode(500, new
                {
                    mensaje = "Error interno del servidor",
                    error = ex.Message
                });
            }
        }
    }
}