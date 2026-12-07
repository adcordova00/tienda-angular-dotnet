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
[Route("api/pedidos")]
public class PedidosController(TiendaContext db) : ControllerBase
{
    private static PedidoDto ToDto(Pedido p) => new(p.Id, p.Fecha, p.Estado, p.Total, p.ClienteId, p.Cliente?.Nombre);

    [HttpGet]
    public async Task<IEnumerable<PedidoDto>> GetAll() =>
        (await db.Pedidos.AsNoTracking().Include(p => p.Cliente).OrderBy(p => p.Id).ToListAsync()).Select(ToDto);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PedidoDto>> Get(int id) =>
        await db.Pedidos.Include(p => p.Cliente).FirstOrDefaultAsync(p => p.Id == id) is { } p ? ToDto(p) : NotFound();

    [HttpPost]

    [ValidateCsrf]
    public async Task<ActionResult<PedidoDto>> Create(PedidoDto dto)
    {
        if (!await db.Clientes.AnyAsync(c => c.Id == dto.ClienteId)) return BadRequest(new { error = "El cliente no existe." });
        var p = new Pedido { Fecha = dto.Fecha, Estado = dto.Estado, Total = dto.Total, ClienteId = dto.ClienteId };
        db.Pedidos.Add(p);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = p.Id }, ToDto(p));
    }

    [HttpPut("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Update(int id, PedidoDto dto)
    {
        if (await db.Pedidos.FindAsync(id) is not { } p) return NotFound();
        if (!await db.Clientes.AnyAsync(c => c.Id == dto.ClienteId)) return BadRequest(new { error = "El cliente no existe." });
        p.Fecha = dto.Fecha; p.Estado = dto.Estado; p.Total = dto.Total; p.ClienteId = dto.ClienteId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.Pedidos.FindAsync(id) is not { } p) return NotFound();
        db.Pedidos.Remove(p);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
