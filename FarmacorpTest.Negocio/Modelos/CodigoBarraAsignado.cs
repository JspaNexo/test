namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Resultado de asignar un código de barras a un producto.
/// </summary>
public sealed class CodigoBarraAsignado
{
    public int IdCodigoBarra { get; init; }

    public Guid UniqueCodigo { get; init; }

    public string Producto { get; init; } = string.Empty;

    public int TotalCodigosProducto { get; init; }
}
