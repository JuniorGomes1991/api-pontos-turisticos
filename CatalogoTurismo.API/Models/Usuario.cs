namespace CatalogoTurismo.API.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }
    public string Nome { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Senha { get; set; } = null!;
    public string TipoUsuario { get; set; } = null!;
    public bool Ativo { get; set; }
    public string? FotoPerfil { get; set; }
}
