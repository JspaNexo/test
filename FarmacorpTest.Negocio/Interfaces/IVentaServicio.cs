using FarmacorpTest.Negocio.Modelos;

namespace FarmacorpTest.Negocio.Interfaces;

/// <summary>
/// Transacción 4: registro de ventas.
/// </summary>
public interface IVentaServicio
{
    Task<VentaRegistrada> RegistrarVentaAsync(RegistroVenta registro, CancellationToken cancelacion = default);

    Task<IReadOnlyList<VentaDetalle>> ListarVentasAsync(CancellationToken cancelacion = default);
}
