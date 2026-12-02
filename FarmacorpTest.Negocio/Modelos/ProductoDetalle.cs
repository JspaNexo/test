namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Vista de un producto con su información ERP, categorías y códigos de barras.
/// </summary>
public sealed class ProductoDetalle
{
    public int Id { get; init; }

    public string Nombre { get; init; } = string.Empty;

    public string TipoProducto { get; init; } = string.Empty;

    public decimal Precio { get; init; }

    public decimal? Costo { get; init; }

    public int? Stock { get; init; }

    public Guid? UniqueCodigo { get; init; }

    public bool EsActivo { get; init; }

    public DateTime FechaVencimiento { get; init; }

    public IReadOnlyList<string> Categorias { get; init; } = [];

    public int CantidadCategorias => Categorias.Count;

    public int CantidadCodigosBarras { get; init; }
}
