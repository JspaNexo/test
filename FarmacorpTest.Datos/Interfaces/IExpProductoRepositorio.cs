using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Interfaces;

/// <summary>
/// Repositorio de productos con consultas específicas que incluyen la información ERP.
/// </summary>
public interface IExpProductoRepositorio : IRepositorio<ExpProducto>
{
    Task<ExpProducto?> ObtenerConDatosErpAsync(int idProducto, CancellationToken cancelacion = default);

    Task<IReadOnlyList<ExpProducto>> ListarConDetalleAsync(CancellationToken cancelacion = default);
}
