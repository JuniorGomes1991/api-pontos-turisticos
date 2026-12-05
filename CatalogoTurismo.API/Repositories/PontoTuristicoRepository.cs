using CatalogoTurismo.API.Context;
using CatalogoTurismo.API.Interfaces;
using CatalogoTurismo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoTurismo.API.Repositories;

public class PontoTuristicoRepository : IPontoTuristicoRepository
{
    private readonly CatalogoTurismoContext _context;
    public PontoTuristicoRepository(CatalogoTurismoContext context) => _context = context;

    public async Task<(List<PontoTuristico> Items, int Total)> ListarPaginadoAsync(int pagina, int tamanhoPagina, string? busca)
    {
        var query = _context.PontoTuristico.Include(p => p.IdCategoria).AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(p => p.Nome.Contains(busca.Trim()));

        var total = await query.CountAsync();
        var items = await query.OrderBy(p => p.Nome).Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToListAsync();
        return (items, total);
    }

    public async Task<PontoTuristico?> BuscarPorIdAsync(int id) =>
        await _context.PontoTuristico.Include(p => p.IdCategoria).FirstOrDefaultAsync(p => p.IdPontoTuristico == id);

    public async Task<List<Categoria>> BuscarCategoriasPorIdsAsync(List<int> ids) =>
        await _context.Categoria.Where(c => ids.Contains(c.IdCategoria)).ToListAsync();

    public async Task<PontoTuristico> CriarAsync(PontoTuristico ponto)
    {
        _context.PontoTuristico.Add(ponto);
        await _context.SaveChangesAsync();
        return ponto;
    }

    public async Task AtualizarAsync(PontoTuristico ponto)
    {
        _context.PontoTuristico.Update(ponto);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(PontoTuristico ponto)
    {
        _context.PontoTuristico.Remove(ponto);
        await _context.SaveChangesAsync();
    }
}
