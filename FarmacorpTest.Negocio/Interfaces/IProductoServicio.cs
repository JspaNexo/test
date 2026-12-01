using FarmacorpTest.Negocio.Modelos;

namespace FarmacorpTest.Negocio.Interfaces;

/// <summary>
/// Transacción 1: registro de nuevos productos ERP y consultas de productos.
/// </summary>
public interface IProductoServicio
{
    Task<ProductoRegistrado> RegistrarProductoErpAsync(RegistroProductoErp registro, CancellationToken cancelacion = default);

    Task<IReadOnlyList<ProductoDetalle>> ListarProductosAsync(CancellationToken cancelacion = default);

    Task<IReadOnlyList<TipoProductoDetalle>> ListarTiposProductoAsync(CancellationToken cancelacion = default);
}
