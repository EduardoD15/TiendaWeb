
using Supabase;
using MiApi.Models;

namespace MiApi.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly Client _supabase;

        public UsuarioService(Client supabase)
        {
            _supabase = supabase;
        }

        public async Task<List<Usuario>> ObtenerTodosAsync()
        {
            var response = await _supabase
                .From<Usuario>()
                .Get();

            return response.Models;
        }

        public async Task<Usuario?> ObtenerPorIdAsync(long id)
        {
            var response = await _supabase
                .From<Usuario>()
                .Where(u => u.Id == id)
                .Single();

            return response;
        }

        public async Task<Usuario> CrearAsync(Usuario usuario)
        {
            var response = await _supabase
                .From<Usuario>()
                .Insert(usuario);

            return response.Models.First();
        }

        public async Task<Usuario> ActualizarAsync(Usuario usuario)
        {
            var response = await _supabase
                .From<Usuario>()
                .Update(usuario);

            return response.Models.First();
        }

        public async Task<bool> EliminarAsync(long id)
        {
            await _supabase
                .From<Usuario>()
                .Where(u => u.Id == id)
                .Delete();

            return true;
        }
    }
}