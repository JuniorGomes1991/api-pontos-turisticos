using CatalogoTurismo.API.DTO;
using CatalogoTurismo.API.Interfaces;
using CatalogoTurismo.API.Utils;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoTurismo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController : ControllerBase
{
    private readonly IUsuarioRepository _usuarioRepo;
    private readonly IConfiguration _config;

    public LoginController(IUsuarioRepository usuarioRepo, IConfiguration config)
    {
        _usuarioRepo = usuarioRepo;
        _config = config;
    }

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var usuario = await _usuarioRepo.BuscarPorEmailAsync(dto.Email);
        if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha))
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

        if (!usuario.Ativo)
            return StatusCode(403, new { mensagem = "Usuário inativo. Acesso negado." });

        var (token, expiracaoUtc) = JwtHelper.GerarToken(usuario, _config);

        return Ok(new LoginResponseDTO
        {
            Token = token,
            ExpiracaoUtc = expiracaoUtc,
            Usuario = new UsuarioResponseDTO
            {
                IdUsuario = usuario.IdUsuario,
                Nome = usuario.Nome,
                Email = usuario.Email,
                TipoUsuario = usuario.TipoUsuario,
                Ativo = usuario.Ativo,
                FotoPerfil = usuario.FotoPerfil
            }
        });
    }
}
