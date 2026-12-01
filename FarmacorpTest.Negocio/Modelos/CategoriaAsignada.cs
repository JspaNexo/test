namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Resultado de asignar una categoría a un producto.
/// </summary>
public sealed class CategoriaAsignada
{
    public int IdDetalle { get; init; }

    public string Producto { get; init; } = string.Empty;

    public string Categoria { get; init; } = string.Empty;

    public int TotalCategoriasProducto { get; init; }

    public bool TieneDescuento { get; init; }
}
