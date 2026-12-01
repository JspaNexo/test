namespace FarmacorpTest.Entidades;

/// <summary>
/// Código de barras asignado a un producto en el módulo ERP (tabla CodigosBarras).
/// </summary>
public class CodigoBarra
{
    public int Id { get; set; }

    public Guid UniqueCodigo { get; set; }

    public bool EsActivo { get; set; }

    public int IdProducto { get; set; }

    public ExpProducto? Producto { get; set; }
}
