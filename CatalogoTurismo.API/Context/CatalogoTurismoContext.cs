using CatalogoTurismo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoTurismo.API.Context;

public partial class CatalogoTurismoContext : DbContext
{
    public CatalogoTurismoContext() { }
    public CatalogoTurismoContext(DbContextOptions<CatalogoTurismoContext> options) : base(options) { }

    public virtual DbSet<Categoria> Categoria { get; set; }
    public virtual DbSet<PontoTuristico> PontoTuristico { get; set; }
    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria);
            entity.HasIndex(e => e.Nome).IsUnique();
            entity.Property(e => e.Nome).HasMaxLength(50).IsUnicode(false);
        });

        modelBuilder.Entity<PontoTuristico>(entity =>
        {
            entity.HasKey(e => e.IdPontoTuristico);
            entity.Property(e => e.Cidade).HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.Descricao).IsUnicode(false);
            entity.Property(e => e.ImagemCapa).IsUnicode(false);
            entity.Property(e => e.Nome).HasMaxLength(100).IsUnicode(false);

            entity.HasMany(d => d.IdCategoria).WithMany(p => p.IdPontoTuristico)
                .UsingEntity<Dictionary<string, object>>(
                    "PontoTuristicoCategoria",
                    r => r.HasOne<Categoria>().WithMany().HasForeignKey("IdCategoria"),
                    l => l.HasOne<PontoTuristico>().WithMany().HasForeignKey("IdPontoTuristico"),
                    j =>
                    {
                        j.HasKey("IdPontoTuristico", "IdCategoria");
                        j.ToTable("PontoTuristicoCategoria");
                    });
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);
            entity.ToTable(tb => tb.HasTrigger("trg_SoftDeleteUsuario"));
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Ativo).HasDefaultValue(true);
            entity.Property(e => e.Email).HasMaxLength(50).IsUnicode(false);
            entity.Property(e => e.FotoPerfil).IsUnicode(false);
            entity.Property(e => e.Nome).HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.Senha).HasMaxLength(255).IsUnicode(false);
            entity.Property(e => e.TipoUsuario).HasMaxLength(20).IsUnicode(false);
        });
    }
}
