namespace FarmacorpTest.Entidades;

/// <summary>
/// Información de catálogo e inventario del producto en el módulo ERP (tabla ErpProductos).
/// Comparte la llave primaria con <see cref="ExpProducto"/> (relación uno a uno).
/// </summary>
public class ErpProducto
{
    public int IdProducto { get; set; }

    public decimal Costo { get; set; }

    public Guid UniqueCodigo { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int Stock { get; set; }

    public ExpProducto? Producto { get; set; }
}
