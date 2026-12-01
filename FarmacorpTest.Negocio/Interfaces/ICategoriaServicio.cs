using FarmacorpTest.Negocio.Modelos;

namespace FarmacorpTest.Negocio.Interfaces;

/// <summary>
/// Transacción 3: asignación de categorías a productos.
/// </summary>
public interface ICategoriaServicio
{
    Task<CategoriaAsignada> AsignarCategoriaAsync(int idProducto, int idCategoria, CancellationToken cancelacion = default);

    Task<IReadOnlyList<CategoriaDetalle>> ListarCategoriasAsync(CancellationToken cancelacion = default);
}
