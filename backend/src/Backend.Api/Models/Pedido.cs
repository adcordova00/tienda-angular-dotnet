using System;
using System.Collections.Generic;

namespace Backend.Api.Models;

public partial class Pedido
{
    public int Id { get; set; }

    public DateOnly Fecha { get; set; }

    public string Estado { get; set; } = null!;

    public double Total { get; set; }

    public int ClienteId { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();
}
