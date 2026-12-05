namespace CatalogoTurismo.API.Models;

public partial class PontoTuristico
{
    public int IdPontoTuristico { get; set; }
    public string Nome { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public string Cidade { get; set; } = null!;
    public int TempoVisita { get; set; }
    public string? ImagemCapa { get; set; }
    public virtual ICollection<Categoria> IdCategoria { get; set; } = new List<Categoria>();
}
