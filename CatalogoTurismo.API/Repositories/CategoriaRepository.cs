using CatalogoTurismo.API.Context;
using CatalogoTurismo.API.Interfaces;
using CatalogoTurismo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoTurismo.API.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly CatalogoTurismoContext _context;
    public CategoriaRepository(CatalogoTurismoContext context) => _context = context;

    public async Task<List<Categoria>> ListarTodasAsync() =>
        await _context.Categoria.OrderBy(c => c.Nome).ToListAsync();

    public async Task<Categoria?> BuscarPorIdAsync(int id) =>
        await _context.Categoria.FindAsync(id);

    public async Task<bool> NomeExisteAsync(string nome, int? ignorarId = null) =>
        await _context.Categoria.AnyAsync(c => c.Nome.ToLower() == nome.Trim().ToLower() && (!ignorarId.HasValue || c.IdCategoria != ignorarId.Value));

    public async Task<Categoria> CriarAsync(Categoria categoria)
    {
        _context.Categoria.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task AtualizarAsync(Categoria categoria)
    {
        _context.Categoria.Update(categoria);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Categoria categoria)
    {
        _context.Categoria.Remove(categoria);
        await _context.SaveChangesAsync();
    }
}
