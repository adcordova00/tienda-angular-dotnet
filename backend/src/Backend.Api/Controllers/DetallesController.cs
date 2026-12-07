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
[Route("api/detalles")]
public class DetallesController(TiendaContext db) : ControllerBase
{
    private static DetallePedidoDto ToDto(DetallePedido d) => new(d.Id, d.PedidoId, d.ProductoId, d.Cantidad, d.PrecioUnitario, d.Producto?.Nombre);

    [HttpGet]
    public async Task<IEnumerable<DetallePedidoDto>> GetAll() =>
        (await db.DetallePedidos.AsNoTracking().Include(d => d.Producto).OrderBy(d => d.Id).ToListAsync()).Select(ToDto);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DetallePedidoDto>> Get(int id) =>
        await db.DetallePedidos.Include(d => d.Producto).FirstOrDefaultAsync(d => d.Id == id) is { } d ? ToDto(d) : NotFound();

    private async Task<string?> ValidarRelaciones(DetallePedidoDto dto) =>
        !await db.Pedidos.AnyAsync(p => p.Id == dto.PedidoId) ? "El pedido no existe."
        : !await db.Productos.AnyAsync(p => p.Id == dto.ProductoId) ? "El producto no existe."
        : null;

    [HttpPost]

    [ValidateCsrf]
    public async Task<ActionResult<DetallePedidoDto>> Create(DetallePedidoDto dto)
    {
        if (await ValidarRelaciones(dto) is { } error) return BadRequest(new { error });
        var d = new DetallePedido { PedidoId = dto.PedidoId, ProductoId = dto.ProductoId, Cantidad = dto.Cantidad, PrecioUnitario = dto.PrecioUnitario };
        db.DetallePedidos.Add(d);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = d.Id }, ToDto(d));
    }

    [HttpPut("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Update(int id, DetallePedidoDto dto)
    {
        if (await db.DetallePedidos.FindAsync(id) is not { } d) return NotFound();
        if (await ValidarRelaciones(dto) is { } error) return BadRequest(new { error });
        d.PedidoId = dto.PedidoId; d.ProductoId = dto.ProductoId; d.Cantidad = dto.Cantidad; d.PrecioUnitario = dto.PrecioUnitario;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.DetallePedidos.FindAsync(id) is not { } d) return NotFound();
        db.DetallePedidos.Remove(d);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
