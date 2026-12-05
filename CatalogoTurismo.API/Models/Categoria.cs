namespace CatalogoTurismo.API.Models;

public partial class Categoria
{
    public int IdCategoria { get; set; }
    public string Nome { get; set; } = null!;
    public virtual ICollection<PontoTuristico> IdPontoTuristico { get; set; } = new List<PontoTuristico>();
}
