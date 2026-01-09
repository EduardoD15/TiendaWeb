namespace MiApi.Models
{
     public class PersonaResponseDto
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = null!;
        public string PrimerApellido { get; set; } = null!;
        public string? SegundoApellido { get; set; }
        public string Nick { get; set; } = null!;
        public string CorreoElectronico { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public DateTime FechaRegistro { get; set; }
    }

     public class LoginDto
    {
        public string CorreoElectronico { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
    }

    public class RegistroDto
    {
        public string Nombre { get; set; } = null!;
        public string PrimerApellido { get; set; } = null!;
        public string? SegundoApellido { get; set; }

        public string CorreoElectronico { get; set; } = null!;
        public string Contrasena { get; set; } = null!;
    }

        public class LoginResponseDto
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = null!;
        public string PrimerApellido { get; set; } = null!;
        public string? SegundoApellido { get; set; }
        public string? Nick { get; set; }
        public string CorreoElectronico { get; set; } = null!;
        public string Rol { get; set; } = null!;
        public string Token { get; set; } = null!;
        public DateTime FechaExpiracion { get; set; }
    }
}
