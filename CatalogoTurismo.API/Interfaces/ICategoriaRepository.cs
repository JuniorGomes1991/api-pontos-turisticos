using CatalogoTurismo.API.Models;
namespace CatalogoTurismo.API.Interfaces;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ListarTodasAsync();
    Task<Categoria?> BuscarPorIdAsync(int id);
    Task<bool> NomeExisteAsync(string nome, int? ignorarId = null);
    Task<Categoria> CriarAsync(Categoria categoria);
    Task AtualizarAsync(Categoria categoria);
    Task RemoverAsync(Categoria categoria);
}
