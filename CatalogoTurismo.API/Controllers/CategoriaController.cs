using CatalogoTurismo.API.DTO;
using CatalogoTurismo.API.Interfaces;
using CatalogoTurismo.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoTurismo.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaRepository _repo;
    public CategoriaController(ICategoriaRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok((await _repo.ListarTodasAsync()).Select(c => new CategoriaResponseDTO { IdCategoria = c.IdCategoria, Nome = c.Nome }));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var categoria = await _repo.BuscarPorIdAsync(id);
        return categoria == null ? NotFound() : Ok(new CategoriaResponseDTO { IdCategoria = categoria.IdCategoria, Nome = categoria.Nome });
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CategoriaRequestDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (await _repo.NomeExisteAsync(dto.Nome)) return Conflict(new { mensagem = "Já existe uma categoria com este nome." });

        var nova = new Categoria { Nome = dto.Nome.Trim() };
        await _repo.CriarAsync(nova);
        return CreatedAtAction(nameof(GetById), new { id = nova.IdCategoria }, new CategoriaResponseDTO { IdCategoria = nova.IdCategoria, Nome = nova.Nome });
    }

    [HttpPut("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] CategoriaRequestDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var categoria = await _repo.BuscarPorIdAsync(id);
        if (categoria == null) return NotFound();
        if (await _repo.NomeExisteAsync(dto.Nome, id)) return Conflict(new { mensagem = "Já existe outra categoria com este nome." });

        categoria.Nome = dto.Nome.Trim();
        await _repo.AtualizarAsync(categoria);
        return NoContent();
    }

    [HttpDelete("{id}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await _repo.BuscarPorIdAsync(id);
        if (categoria == null) return NotFound();
        await _repo.RemoverAsync(categoria);
        return NoContent();
    }
}
