using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace MiApi.Models
{
    [Table("personas")]
    public class Persona : BaseModel
    {
        // SERIAL PRIMARY KEY
        [PrimaryKey("id_usuario", false)]
        public int IdUsuario { get; set; }

        // NOT NULL
        [Column("nombre")]
        public string Nombre { get; set; } = null!;

        // NOT NULL
        [Column("primer_apellido")]
        public string PrimerApellido { get; set; } = null!;

        // NULL permitido
        [Column("segundo_apellido")]
        public string? SegundoApellido { get; set; }

        // GENERADO AUTOMÁTICAMENTE POR TRIGGER
        // NO se envía al insertar
        [Column("nick")]
        public string? Nick { get; set; }

        // NOT NULL + UNIQUE
        [Column("correo_electronico")]
        public string CorreoElectronico { get; set; } = null!;

        // NOT NULL
        [Column("contrasena")]
        public string Contrasena { get; set; } = null!;

        // DEFAULT CURRENT_TIMESTAMP
        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; }

        // DEFAULT 'cliente'
        [Column("rol")]
        public string Rol { get; set; } = "cliente";
    }
}
