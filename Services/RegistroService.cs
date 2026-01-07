
using Supabase;
using MiApi.Models;

namespace MiApi.Services
{

    public class RegistroService : IRegistroService
    {
        private readonly Client _supabaseClient;

        public RegistroService(Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<PersonaResponseDto> RegistrarPersonaAsync(RegistroDto registroDto, string confirmarContrasena)
        {
            // 1. VALIDAR QUE LAS CONTRASEÑAS COINCIDAN
            if (registroDto.Contrasena != confirmarContrasena)
            {
                throw new ArgumentException("Las contraseñas no coinciden");
            }

            // 2. VALIDAR LONGITUD MÍNIMA DE CONTRASEÑA
            if (registroDto.Contrasena.Length < 6)
            {
                throw new ArgumentException("La contraseña debe tener al menos 6 caracteres");
            }

            // 3. VERIFICAR QUE NO EXISTA UN USUARIO CON EL MISMO CORREO
            var usuarioExistente = await _supabaseClient
                .From<Persona>()
                .Where(p => p.CorreoElectronico == registroDto.CorreoElectronico)
                .Get();

            if (usuarioExistente.Models.Count > 0)
            {
                throw new InvalidOperationException("Ya existe un usuario registrado con este correo electrónico");
            }

            // 4. HASHEAR LA CONTRASEÑA CON BCRYPT
            string contrasenaHasheada = BCrypt.Net.BCrypt.HashPassword(registroDto.Contrasena);

            // 5. CREAR LA NUEVA PERSONA
            var nuevaPersona = new Persona
            {
                Nombre = registroDto.Nombre,
                PrimerApellido = registroDto.PrimerApellido,
                SegundoApellido = registroDto.SegundoApellido,
                CorreoElectronico = registroDto.CorreoElectronico,
                Contrasena = contrasenaHasheada,
                FechaRegistro = DateTime.UtcNow,
                Rol = "cliente" // Por defecto
            };

            // 6. GUARDAR EN LA BASE DE DATOS (SUPABASE)
            var resultado = await _supabaseClient
                .From<Persona>()
                .Insert(nuevaPersona);

            var personaCreada = resultado.Models.FirstOrDefault();

            if (personaCreada == null)
            {
                throw new Exception("Error al registrar la persona en la base de datos");
            }

            // 7. RETORNAR EL DTO DE RESPUESTA (SIN CONTRASEÑA)
            return new PersonaResponseDto
            {
                IdUsuario = personaCreada.IdUsuario,
                Nombre = personaCreada.Nombre,
                PrimerApellido = personaCreada.PrimerApellido,
                SegundoApellido = personaCreada.SegundoApellido,
                Nick = personaCreada.Nick=null!,
                CorreoElectronico = personaCreada.CorreoElectronico,
                Rol = personaCreada.Rol,
                FechaRegistro = personaCreada.FechaRegistro
            };
        }
    }
}
