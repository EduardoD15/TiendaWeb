using MiApi.Models;

namespace MiApi.Services
{
    public interface IRegistroService
    {
    Task<PersonaResponseDto> RegistrarPersonaAsync(RegistroDto registroDto, string confirmarContrasena);
    }
}