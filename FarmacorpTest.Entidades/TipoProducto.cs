namespace FarmacorpTest.Entidades;

/// <summary>
/// Tipo de producto del módulo Express (tabla TiposProducto).
/// </summary>
public class TipoProducto
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public ICollection<ExpProducto> Productos { get; set; } = new List<ExpProducto>();
}
