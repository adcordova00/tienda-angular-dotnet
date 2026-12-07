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
[Route("api/productos")]
public class ProductosController(TiendaContext db) : ControllerBase
{
    private static ProductoDto ToDto(Producto p) => new(p.Id, p.Nombre, p.Precio, p.Stock, p.CategoriaId, p.Categoria?.Nombre);

    [HttpGet]
    public async Task<IEnumerable<ProductoDto>> GetAll() =>
        (await db.Productos.AsNoTracking().Include(p => p.Categoria).OrderBy(p => p.Id).ToListAsync()).Select(ToDto);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductoDto>> Get(int id) =>
        await db.Productos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id) is { } p ? ToDto(p) : NotFound();

    [HttpPost]

    [ValidateCsrf]
    public async Task<ActionResult<ProductoDto>> Create(ProductoDto dto)
    {
        if (!await db.Categorias.AnyAsync(c => c.Id == dto.CategoriaId)) return BadRequest(new { error = "La categoría no existe." });
        var p = new Producto { Nombre = dto.Nombre, Precio = dto.Precio, Stock = dto.Stock, CategoriaId = dto.CategoriaId };
        db.Productos.Add(p);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = p.Id }, ToDto(p));
    }

    [HttpPut("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Update(int id, ProductoDto dto)
    {
        if (await db.Productos.FindAsync(id) is not { } p) return NotFound();
        if (!await db.Categorias.AnyAsync(c => c.Id == dto.CategoriaId)) return BadRequest(new { error = "La categoría no existe." });
        p.Nombre = dto.Nombre; p.Precio = dto.Precio; p.Stock = dto.Stock; p.CategoriaId = dto.CategoriaId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.Productos.FindAsync(id) is not { } p) return NotFound();
        if (await db.DetallePedidos.AnyAsync(d => d.ProductoId == id))
            return Conflict(new { error = "El producto está en pedidos." });
        db.Productos.Remove(p);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
