using FarmacorpTest.Negocio.Modelos;

namespace FarmacorpTest.Negocio.Interfaces;

/// <summary>
/// Transacción 2: asignación de códigos de barras.
/// </summary>
public interface ICodigoBarraServicio
{
    Task<CodigoBarraAsignado> AsignarCodigoBarraAsync(int idProducto, CancellationToken cancelacion = default);
}
