using System.ComponentModel.DataAnnotations;
namespace CatalogoTurismo.API.DTO;

public class LoginRequestDTO
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Senha { get; set; } = string.Empty;
}

public class LoginResponseDTO
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiracaoUtc { get; set; }
    public UsuarioResponseDTO Usuario { get; set; } = null!;
}
