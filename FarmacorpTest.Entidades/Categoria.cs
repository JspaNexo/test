namespace FarmacorpTest.Entidades;

/// <summary>
/// Categoría de productos del módulo Express (tabla Categorias).
/// Admite jerarquía mediante la categoría padre.
/// </summary>
public class Categoria
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public bool EsActiva { get; set; }

    public int? IdPadre { get; set; }

    public Categoria? Padre { get; set; }

    public ICollection<Categoria> Subcategorias { get; set; } = new List<Categoria>();

    public ICollection<ProductoCategoria> ProductosCategorias { get; set; } = new List<ProductoCategoria>();
}
