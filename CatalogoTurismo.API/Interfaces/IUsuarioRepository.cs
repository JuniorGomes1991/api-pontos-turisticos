using CatalogoTurismo.API.Models;
namespace CatalogoTurismo.API.Interfaces;

public interface IUsuarioRepository
{
    Task<List<Usuario>> ListarTodosAsync();
    Task<Usuario?> BuscarPorIdAsync(int id);
    Task<Usuario?> BuscarPorEmailAsync(string email);
    Task<bool> EmailExisteAsync(string email, int? ignorarId = null);
    Task<Usuario> CriarAsync(Usuario usuario);
    Task AtualizarAsync(Usuario usuario);
    Task RemoverLogicoAsync(Usuario usuario);
}
