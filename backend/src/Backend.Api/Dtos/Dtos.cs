using System.ComponentModel.DataAnnotations;

namespace Backend.Api.Dtos;

public record CategoriaDto(
    int Id,
    [Required, StringLength(80)] string Nombre,
    [StringLength(200)] string? Descripcion,
    [Range(0, 1)] int Activa,
    DateOnly FechaCreacion);

public record ProductoDto(
    int Id,
    [Required, StringLength(100)] string Nombre,
    [Range(0, 100000)] double Precio,
    [Range(0, 1000000)] int Stock,
    int CategoriaId,
    string? CategoriaNombre);

public record ClienteDto(
    int Id,
    [Required, StringLength(100)] string Nombre,
    [Required, EmailAddress, StringLength(120)] string Email,
    [StringLength(20)] string? Telefono,
    [StringLength(60)] string? Ciudad);

public record PedidoDto(
    int Id,
    DateOnly Fecha,
    [Required, StringLength(20)] string Estado,
    [Range(0, 1000000)] double Total,
    int ClienteId,
    string? ClienteNombre);

public record DetallePedidoDto(
    int Id,
    int PedidoId,
    int ProductoId,
    [Range(1, 100000)] int Cantidad,
    [Range(0, 100000)] double PrecioUnitario,
    string? ProductoNombre);
