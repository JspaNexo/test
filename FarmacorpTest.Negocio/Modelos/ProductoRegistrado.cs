using FarmacorpTest.Negocio.Estrategias;

namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Resultado del registro de un nuevo producto ERP.
/// </summary>
public sealed class ProductoRegistrado
{
    public int IdProducto { get; init; }

    public string Nombre { get; init; } = string.Empty;

    public decimal Costo { get; init; }

    public decimal Precio { get; init; }

    public Guid UniqueCodigo { get; init; }

    public int Stock { get; init; }

    public TiposEstrategia Estrategia { get; init; }

    public decimal MargenGanancia { get; init; }
}
