using CatalogoTurismo.API.Models;
namespace CatalogoTurismo.API.Interfaces;

public interface IPontoTuristicoRepository
{
    Task<(List<PontoTuristico> Items, int Total)> ListarPaginadoAsync(int pagina, int tamanhoPagina, string? busca);
    Task<PontoTuristico?> BuscarPorIdAsync(int id);
    Task<List<Categoria>> BuscarCategoriasPorIdsAsync(List<int> ids);
    Task<PontoTuristico> CriarAsync(PontoTuristico ponto);
    Task AtualizarAsync(PontoTuristico ponto);
    Task RemoverAsync(PontoTuristico ponto);
}
