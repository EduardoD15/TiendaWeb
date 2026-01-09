using MiApi.Models;

namespace MiApi.Services
{
     public interface ILoginService
    {
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    }
}