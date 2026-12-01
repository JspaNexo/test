using FarmacorpTest.Negocio.Estrategias;

namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Resultado del registro de una venta.
/// </summary>
public sealed class VentaRegistrada
{
    public int IdVenta { get; init; }

    public string Producto { get; init; } = string.Empty;

    public Guid UniqueProducto { get; init; }

    public int Cantidad { get; init; }

    public decimal Precio { get; init; }

    public decimal Subtotal { get; init; }

    public decimal Descuento { get; init; }

    public decimal Total { get; init; }

    public int StockRestante { get; init; }

    public TiposEstrategia Estrategia { get; init; }
}
