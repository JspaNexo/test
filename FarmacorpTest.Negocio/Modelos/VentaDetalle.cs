namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Vista de una venta registrada.
/// </summary>
public sealed class VentaDetalle
{
    public int Id { get; init; }

    public DateTime Fecha { get; init; }

    public string? Cliente { get; init; }

    public string Producto { get; init; } = string.Empty;

    public Guid? UniqueProducto { get; init; }

    public int Cantidad { get; init; }

    public decimal Precio { get; init; }

    public decimal Descuento { get; init; }

    public decimal Total { get; init; }
}
