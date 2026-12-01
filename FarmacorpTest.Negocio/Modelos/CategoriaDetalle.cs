namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Vista de una categoría con la descripción de su categoría padre.
/// </summary>
public sealed class CategoriaDetalle
{
    public int Id { get; init; }

    public string Descripcion { get; init; } = string.Empty;

    public string? CategoriaPadre { get; init; }

    public bool EsActiva { get; init; }
}
