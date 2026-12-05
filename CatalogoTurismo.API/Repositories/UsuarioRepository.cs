using CatalogoTurismo.API.Context;
using CatalogoTurismo.API.Interfaces;
using CatalogoTurismo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoTurismo.API.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly CatalogoTurismoContext _context;
    public UsuarioRepository(CatalogoTurismoContext context) => _context = context;

    public async Task<List<Usuario>> ListarTodosAsync() =>
        await _context.Usuario.OrderBy(u => u.Nome).ToListAsync();

    public async Task<Usuario?> BuscarPorIdAsync(int id) =>
        await _context.Usuario.FindAsync(id);

    public async Task<Usuario?> BuscarPorEmailAsync(string email) =>
        await _context.Usuario.FirstOrDefaultAsync(u => u.Email.ToLower() == email.Trim().ToLower());

    public async Task<bool> EmailExisteAsync(string email, int? ignorarId = null) =>
        await _context.Usuario.AnyAsync(u => u.Email.ToLower() == email.Trim().ToLower() && (!ignorarId.HasValue || u.IdUsuario != ignorarId.Value));

    public async Task<Usuario> CriarAsync(Usuario usuario)
    {
        _context.Usuario.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task AtualizarAsync(Usuario usuario)
    {
        _context.Usuario.Update(usuario);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverLogicoAsync(Usuario usuario)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM Usuario WHERE IdUsuario = {usuario.IdUsuario}");
        await _context.Entry(usuario).ReloadAsync();
    }
}
