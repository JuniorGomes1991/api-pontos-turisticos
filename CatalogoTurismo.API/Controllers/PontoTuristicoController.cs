using CatalogoTurismo.API.DTO;
using CatalogoTurismo.API.Interfaces;
using CatalogoTurismo.API.Models;
using CatalogoTurismo.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoTurismo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PontoTuristicoController : ControllerBase
{
    private readonly IPontoTuristicoRepository _repo;
    private readonly CloudinaryService _cloudinary;

    public PontoTuristicoController(IPontoTuristicoRepository repo, CloudinaryService cloudinary)
    {
        _repo = repo;
        _cloudinary = cloudinary;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pagina = 1, [FromQuery] int tamanhoPagina = 10, [FromQuery] string? busca = null)
    {
        if (pagina < 1) pagina = 1;
        if (tamanhoPagina < 1 || tamanhoPagina > 100)
            return BadRequest(new { mensagem = "tamanhoPagina deve estar entre 1 e 100." });

        var (items, total) = await _repo.ListarPaginadoAsync(pagina, tamanhoPagina, busca);
        return Ok(new PaginacaoResponseDTO<PontoTuristicoResponseDTO>
        {
            Items = items.Select(MapearParaDTO).ToList(),
            Total = total,
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ponto = await _repo.BuscarPorIdAsync(id);
        return ponto == null ? NotFound() : Ok(MapearParaDTO(ponto));
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromForm] PontoTuristicoFormDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (dto.ArquivoImagem != null && !string.IsNullOrWhiteSpace(dto.ImagemCapa))
            return BadRequest(new { mensagem = "Informe apenas ArquivoImagem ou ImagemCapa, nunca ambos." });

        var categorias = new List<Categoria>();
        if (dto.IdCategorias != null && dto.IdCategorias.Any())
        {
            var idsUnicos = dto.IdCategorias.Distinct().ToList();
            if (idsUnicos.Count != dto.IdCategorias.Count)
                return BadRequest(new { mensagem = "Não são permitidos IDs de categoria repetidos." });

            categorias = await _repo.BuscarCategoriasPorIdsAsync(idsUnicos);
            if (categorias.Count != idsUnicos.Count)
                return BadRequest(new { mensagem = "Um ou mais IDs de categoria são inexistentes." });
        }

        string? urlNovaImagem = null;
        try
        {
            if (dto.ArquivoImagem != null)
                urlNovaImagem = await _cloudinary.UploadImagemAsync(dto.ArquivoImagem, "pontos");
            else if (!string.IsNullOrWhiteSpace(dto.ImagemCapa))
                urlNovaImagem = dto.ImagemCapa.Trim();

            var novoPonto = new PontoTuristico
            {
                Nome = dto.Nome.Trim(),
                Descricao = dto.Descricao.Trim(),
                Cidade = dto.Cidade.Trim(),
                TempoVisita = dto.TempoVisita,
                ImagemCapa = urlNovaImagem,
                IdCategoria = categorias
            };

            await _repo.CriarAsync(novoPonto);
            return CreatedAtAction(nameof(GetById), new { id = novoPonto.IdPontoTuristico }, MapearParaDTO(novoPonto));
        }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch
        {
            if (dto.ArquivoImagem != null && urlNovaImagem != null)
                await _cloudinary.RemoverImagemSePertencerAsync(urlNovaImagem);
            throw;
        }
    }

    [HttpPut("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromForm] PontoTuristicoFormDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var ponto = await _repo.BuscarPorIdAsync(id);
        if (ponto == null) return NotFound();

        if (dto.ArquivoImagem != null && !string.IsNullOrWhiteSpace(dto.ImagemCapa))
            return BadRequest(new { mensagem = "Informe apenas ArquivoImagem ou ImagemCapa, nunca ambos." });

        var categorias = new List<Categoria>();
        if (dto.IdCategorias != null && dto.IdCategorias.Any())
        {
            var idsUnicos = dto.IdCategorias.Distinct().ToList();
            if (idsUnicos.Count != dto.IdCategorias.Count)
                return BadRequest(new { mensagem = "Não são permitidos IDs de categoria repetidos." });

            categorias = await _repo.BuscarCategoriasPorIdsAsync(idsUnicos);
            if (categorias.Count != idsUnicos.Count)
                return BadRequest(new { mensagem = "Um ou mais IDs de categoria são inexistentes." });
        }

        string? imagemAnterior = ponto.ImagemCapa;
        string? urlNovaImagem = null;

        try
        {
            if (dto.ArquivoImagem != null)
                urlNovaImagem = await _cloudinary.UploadImagemAsync(dto.ArquivoImagem, "pontos");
            else if (!string.IsNullOrWhiteSpace(dto.ImagemCapa))
                urlNovaImagem = dto.ImagemCapa.Trim();

            ponto.Nome = dto.Nome.Trim();
            ponto.Descricao = dto.Descricao.Trim();
            ponto.Cidade = dto.Cidade.Trim();
            ponto.TempoVisita = dto.TempoVisita;
            if (urlNovaImagem != null) ponto.ImagemCapa = urlNovaImagem;

            ponto.IdCategoria.Clear();
            foreach (var cat in categorias) ponto.IdCategoria.Add(cat);

            await _repo.AtualizarAsync(ponto);

            if (urlNovaImagem != null && imagemAnterior != null && imagemAnterior != urlNovaImagem)
                await _cloudinary.RemoverImagemSePertencerAsync(imagemAnterior);

            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(new { mensagem = ex.Message }); }
        catch
        {
            if (dto.ArquivoImagem != null && urlNovaImagem != null)
                await _cloudinary.RemoverImagemSePertencerAsync(urlNovaImagem);
            throw;
        }
    }

    [HttpDelete("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ponto = await _repo.BuscarPorIdAsync(id);
        if (ponto == null) return NotFound();

        var imagemAnterior = ponto.ImagemCapa;
        await _repo.RemoverAsync(ponto);
        await _cloudinary.RemoverImagemSePertencerAsync(imagemAnterior);
        return NoContent();
    }

    private static PontoTuristicoResponseDTO MapearParaDTO(PontoTuristico p) => new()
    {
        IdPontoTuristico = p.IdPontoTuristico,
        Nome = p.Nome,
        Descricao = p.Descricao,
        Cidade = p.Cidade,
        TempoVisita = p.TempoVisita,
        ImagemCapa = p.ImagemCapa,
        IdCategoria = p.IdCategoria.OrderBy(c => c.Nome)
            .Select(c => new CategoriaResponseDTO { IdCategoria = c.IdCategoria, Nome = c.Nome }).ToList()
    };
}
