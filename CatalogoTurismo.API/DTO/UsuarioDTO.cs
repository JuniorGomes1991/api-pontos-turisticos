using System.ComponentModel.DataAnnotations;
namespace CatalogoTurismo.API.DTO;

public class UsuarioFormDTO
{
    [Required, StringLength(100)] public string Nome { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(50)] public string Email { get; set; } = string.Empty;
    public string? Senha { get; set; }
    public string? TipoUsuario { get; set; }
    public bool? Ativo { get; set; }
    public IFormFile? ArquivoImagem { get; set; }
    public string? FotoPerfil { get; set; }
}

public class UsuarioResponseDTO
{
    public int IdUsuario { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TipoUsuario { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public string? FotoPerfil { get; set; }
}
