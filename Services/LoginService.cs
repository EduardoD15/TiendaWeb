using Supabase;
using MiApi.Models;
using MiApi.Configuration;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace MiApi.Services
{
    public class LoginService : ILoginService
    {
        private readonly Client _supabaseClient;
        private readonly JwtSettings _jwtSettings;

        public LoginService(Client supabaseClient, JwtSettings jwtSettings)
        {
            _supabaseClient = supabaseClient;
            _jwtSettings = jwtSettings;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            // 1. BUSCAR USUARIO POR CORREO ELECTRÓNICO
            var resultado = await _supabaseClient
                .From<Persona>()
                .Where(p => p.CorreoElectronico == loginDto.CorreoElectronico)
                .Get();

            var usuario = resultado.Models.FirstOrDefault();

            // 2. VALIDAR QUE EL USUARIO EXISTA
            if (usuario == null)
            {
                throw new UnauthorizedAccessException("Credenciales inválidas");
            }

            // 3. VERIFICAR LA CONTRASEÑA CON BCRYPT
            bool contrasenaValida = BCrypt.Net.BCrypt.Verify(
                loginDto.Contrasena, 
                usuario.Contrasena
            );

            if (!contrasenaValida)
            {
                throw new UnauthorizedAccessException("Credenciales inválidas");
            }

            // 4. GENERAR EL TOKEN JWT
            var token = GenerarTokenJWT(usuario);

            // 5. CALCULAR FECHA DE EXPIRACIÓN
            var fechaExpiracion = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

            // 6. RETORNAR RESPUESTA CON TOKEN
            return new LoginResponseDto
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                PrimerApellido = usuario.PrimerApellido,
                SegundoApellido = usuario.SegundoApellido,
                Nick = usuario.Nick,
                CorreoElectronico = usuario.CorreoElectronico,
                Rol = usuario.Rol,
                Token = token,
                FechaExpiracion = fechaExpiracion
            };
        }

        // ============================================
        // MÉTODO PRIVADO PARA GENERAR TOKEN JWT
        // ============================================
        private string GenerarTokenJWT(Persona usuario)
        {
            // Claims del token (información del usuario)
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Email, usuario.CorreoElectronico),
                new Claim(ClaimTypes.Name, $"{usuario.Nombre} {usuario.PrimerApellido}"),
                new Claim(ClaimTypes.Role, usuario.Rol),
                new Claim("Nick", usuario.Nick ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Clave de seguridad
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)
            );

            // Credenciales de firma
            var credentials = new SigningCredentials(
                key, 
                SecurityAlgorithms.HmacSha256
            );

            // Crear el token
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: credentials
            );

            // Retornar el token como string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
       
}