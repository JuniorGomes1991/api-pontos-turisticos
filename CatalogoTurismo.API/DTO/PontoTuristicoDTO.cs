using System.ComponentModel.DataAnnotations;
namespace CatalogoTurismo.API.DTO;

public class PontoTuristicoFormDTO
{
    [Required, StringLength(100)] public string Nome { get; set; } = string.Empty;
    [Required] public string Descricao { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Cidade { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int TempoVisita { get; set; }
    public List<int>? IdCategorias { get; set; }
    public IFormFile? ArquivoImagem { get; set; }
    public string? ImagemCapa { get; set; }
}

public class PontoTuristicoResponseDTO
{
    public int IdPontoTuristico { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public int TempoVisita { get; set; }
    public string? ImagemCapa { get; set; }
    public List<CategoriaResponseDTO> IdCategoria { get; set; } = new();
}

public class PaginacaoResponseDTO<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
}
