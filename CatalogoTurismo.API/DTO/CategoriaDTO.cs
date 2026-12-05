using System.ComponentModel.DataAnnotations;
namespace CatalogoTurismo.API.DTO;

public class CategoriaRequestDTO
{
    [Required, StringLength(50)] public string Nome { get; set; } = string.Empty;
}

public class CategoriaResponseDTO
{
    public int IdCategoria { get; set; }
    public string Nome { get; set; } = string.Empty;
}
