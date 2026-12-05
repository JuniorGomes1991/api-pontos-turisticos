using System.Security.Claims;
using CatalogoTurismo.API.DTO;
using CatalogoTurismo.API.Interfaces;
using CatalogoTurismo.API.Models;
using CatalogoTurismo.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoTurismo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioRepository _repo;
    private readonly CloudinaryService _cloudinary;

    public UsuarioController(IUsuarioRepository repo, CloudinaryService cloudinary)
    {
        _repo = repo;
        _cloudinary = cloudinary;
    }

    [HttpGet, Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll() =>
        Ok((await _repo.ListarTodosAsync()).Select(MapearParaDTO));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (!EhAdminOuProprioUsuario(id)) return Forbid();
        var usuario = await _repo.BuscarPorIdAsync(id);
        return usuario == null ? NotFound() : Ok(MapearParaDTO(usuario));
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromForm] UsuarioFormDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (string.IsNullOrWhiteSpace(dto.Senha) || dto.Senha.Length < 8)
            return BadRequest(new { mensagem = "A senha é obrigatória e deve ter pelo menos 8 caracteres." });
        if (dto.ArquivoImagem != null && !string.IsNullOrWhiteSpace(dto.FotoPerfil))
            return BadRequest(new { mensagem = "Informe apenas ArquivoImagem ou FotoPerfil, nunca ambos." });

        var tipo = string.IsNullOrWhiteSpace(dto.TipoUsuario) ? "Usuario" : dto.TipoUsuario.Trim();
        if (tipo != "Admin" && tipo != "Usuario")
            return BadRequest(new { mensagem = "TipoUsuario deve ser 'Admin' ou 'Usuario'." });
        if (await _repo.EmailExisteAsync(dto.Email))
            return Conflict(new { mensagem = "Este e-mail já está em uso." });

        string? urlNovaFoto = null;
        try
        {
            if (dto.ArquivoImagem != null)
                urlNovaFoto = await _cloudinary.UploadImagemAsync(dto.ArquivoImagem, "usuarios");
            else if (!string.IsNullOrWhiteSpace(dto.FotoPerfil))
                urlNovaFoto = dto.FotoPerfil.Trim();

            var novoUsuario = new Usuario
            {
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim(),
                Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
                TipoUsuario = tipo,
                Ativo = dto.Ativo ?? true,
                FotoPerfil = urlNovaFoto
            };

            await _repo.CriarAsync(novoUsuario);
            return CreatedAtAction(nameof(GetById), new { id = novoUsuario.IdUsuario }, MapearParaDTO(novoUsuario));
        }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch
        {
            if (dto.ArquivoImagem != null && urlNovaFoto != null)
                await _cloudinary.RemoverImagemSePertencerAsync(urlNovaFoto);
            throw;
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UsuarioFormDTO dto)
    {
        if (!EhAdminOuProprioUsuario(id)) return Forbid();
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var usuario = await _repo.BuscarPorIdAsync(id);
        if (usuario == null) return NotFound();
        if (!string.IsNullOrWhiteSpace(dto.Senha) && dto.Senha.Length < 8)
            return BadRequest(new { mensagem = "A nova senha deve ter pelo menos 8 caracteres." });
        if (dto.ArquivoImagem != null && !string.IsNullOrWhiteSpace(dto.FotoPerfil))
            return BadRequest(new { mensagem = "Informe apenas ArquivoImagem ou FotoPerfil, nunca ambos." });
        if (await _repo.EmailExisteAsync(dto.Email, id))
            return Conflict(new { mensagem = "Este e-mail já está em uso por outro usuário." });

        var ehAdmin = User.IsInRole("Admin");
        string? fotoAnterior = usuario.FotoPerfil;
        string? urlNovaFoto = null;

        try
        {
            if (dto.ArquivoImagem != null)
                urlNovaFoto = await _cloudinary.UploadImagemAsync(dto.ArquivoImagem, "usuarios");
            else if (!string.IsNullOrWhiteSpace(dto.FotoPerfil))
                urlNovaFoto = dto.FotoPerfil.Trim();

            usuario.Nome = dto.Nome.Trim();
            usuario.Email = dto.Email.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Senha))
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha);

            if (ehAdmin)
            {
                if (!string.IsNullOrWhiteSpace(dto.TipoUsuario))
                {
                    if (dto.TipoUsuario != "Admin" && dto.TipoUsuario != "Usuario")
                        return BadRequest(new { mensagem = "TipoUsuario deve ser 'Admin' ou 'Usuario'." });
                    usuario.TipoUsuario = dto.TipoUsuario;
                }
                if (dto.Ativo.HasValue) usuario.Ativo = dto.Ativo.Value;
            }

            if (urlNovaFoto != null) usuario.FotoPerfil = urlNovaFoto;

            await _repo.AtualizarAsync(usuario);
            if (urlNovaFoto != null && fotoAnterior != null && fotoAnterior != urlNovaFoto)
                await _cloudinary.RemoverImagemSePertencerAsync(fotoAnterior);

            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch
        {
            if (dto.ArquivoImagem != null && urlNovaFoto != null)
                await _cloudinary.RemoverImagemSePertencerAsync(urlNovaFoto);
            throw;
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!EhAdminOuProprioUsuario(id)) return Forbid();
        var usuario = await _repo.BuscarPorIdAsync(id);
        if (usuario == null) return NotFound();

        await _repo.RemoverLogicoAsync(usuario);
        return NoContent();
    }

    private bool EhAdminOuProprioUsuario(int idAlvo)
    {
        if (User.IsInRole("Admin")) return true;
        var idToken = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idToken, out var idLogado) && idLogado == idAlvo;
    }

    private static UsuarioResponseDTO MapearParaDTO(Usuario u) => new()
    {
        IdUsuario = u.IdUsuario,
        Nome = u.Nome,
        Email = u.Email,
        TipoUsuario = u.TipoUsuario,
        Ativo = u.Ativo,
        FotoPerfil = u.FotoPerfil
    };
}