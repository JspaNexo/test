namespace FarmacorpTest.Entidades;

/// <summary>
/// Producto del módulo Express (tabla ExpProductos).
/// </summary>
public class ExpProducto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public bool EsActivo { get; set; }

    public DateOnly FechaVencimiento { get; set; }

    public string? Observaciones { get; set; }

    public int IdTipoProducto { get; set; }

    public TipoProducto? TipoProducto { get; set; }

    public ErpProducto? ErpProducto { get; set; }

    public ICollection<ProductoCategoria> ProductosCategorias { get; set; } = new List<ProductoCategoria>();

    public ICollection<CodigoBarra> CodigosBarras { get; set; } = new List<CodigoBarra>();
}
