namespace FarmacorpTest.Negocio.Interfaces;

/// <summary>
/// Genera los valores únicos (UniqueCodigo) de productos y códigos de barras.
/// </summary>
public interface IGeneradorCodigoUnico
{
    Guid Generar();
}
