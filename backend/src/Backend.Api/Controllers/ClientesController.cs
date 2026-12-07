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
[Route("api/clientes")]
public class ClientesController(TiendaContext db) : ControllerBase
{
    private static ClienteDto ToDto(Cliente c) => new(c.Id, c.Nombre, c.Email, c.Telefono, c.Ciudad);

    [HttpGet]
    public async Task<IEnumerable<ClienteDto>> GetAll() =>
        (await db.Clientes.AsNoTracking().OrderBy(c => c.Id).ToListAsync()).Select(ToDto);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDto>> Get(int id) =>
        await db.Clientes.FindAsync(id) is { } c ? ToDto(c) : NotFound();

    [HttpPost]

    [ValidateCsrf]
    public async Task<ActionResult<ClienteDto>> Create(ClienteDto dto)
    {
        if (await db.Clientes.AnyAsync(c => c.Email == dto.Email)) return Conflict(new { error = "El email ya está registrado." });
        var c = new Cliente { Nombre = dto.Nombre, Email = dto.Email, Telefono = dto.Telefono, Ciudad = dto.Ciudad };
        db.Clientes.Add(c);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = c.Id }, ToDto(c));
    }

    [HttpPut("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Update(int id, ClienteDto dto)
    {
        if (await db.Clientes.FindAsync(id) is not { } c) return NotFound();
        if (await db.Clientes.AnyAsync(x => x.Email == dto.Email && x.Id != id)) return Conflict(new { error = "El email ya está registrado." });
        c.Nombre = dto.Nombre; c.Email = dto.Email; c.Telefono = dto.Telefono; c.Ciudad = dto.Ciudad;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]

    [ValidateCsrf]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.Clientes.FindAsync(id) is not { } c) return NotFound();
        if (await db.Pedidos.AnyAsync(p => p.ClienteId == id))
            return Conflict(new { error = "El cliente tiene pedidos." });
        db.Clientes.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
