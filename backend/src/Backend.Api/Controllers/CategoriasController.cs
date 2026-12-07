using Backend.Api.Data;
using Backend.Api.Dtos;
using Backend.Api.Models;
using Backend.Api.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Api.Controllers;

[ApiController]
[Authorize(AuthenticationSchemes = SessionDefaults.Scheme)]
[Route("api/categorias")]
public class CategoriasController(TiendaContext db) : ControllerBase
{
    private static CategoriaDto ToDto(Categoria c) => new(c.Id, c.Nombre, c.Descripcion, c.Activa, c.FechaCreacion);

    [HttpGet]
    public async Task<IEnumerable<CategoriaDto>> GetAll() =>
        (await db.Categorias.AsNoTracking().OrderBy(c => c.Id).ToListAsync()).Select(ToDto);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaDto>> Get(int id) =>
        await db.Categorias.FindAsync(id) is { } c ? ToDto(c) : NotFound();

    [HttpPost]

    [ValidateCsrf]
    public async Task<ActionResult<CategoriaDto>> Create(CategoriaDto dto)
    {
        var c = new Categoria { Nombre = dto.Nombre, Descripcion = dto.Descripcion, Activa = dto.Activa, FechaCreacion = DateOnly.FromDateTime(DateTime.Today) };
        db.Categorias.Add(c);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.Id }, ToDto(c));
    }

    [HttpPut("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Update(int id, CategoriaDto dto)
    {
        if (await db.Categorias.FindAsync(id) is not { } c) return NotFound();
        c.Nombre = dto.Nombre; c.Descripcion = dto.Descripcion; c.Activa = dto.Activa;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.Categorias.FindAsync(id) is not { } c) return NotFound();
        if (await db.Productos.AnyAsync(p => p.CategoriaId == id))
            return Conflict(new { error = "La categoría tiene productos asociados." });
        db.Categorias.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
