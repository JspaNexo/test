namespace FarmacorpTest.Entidades;

/// <summary>
/// Asignación de una categoría a un producto (tabla ProductosCategorias).
/// </summary>
public class ProductoCategoria
{
    public int Id { get; set; }

    public DateTime FechaCreacion { get; set; }

    public int IdProducto { get; set; }

    public int IdCategoria { get; set; }

    public ExpProducto? Producto { get; set; }

    public Categoria? Categoria { get; set; }
}
