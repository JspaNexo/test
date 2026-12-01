namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Datos de entrada para registrar una venta de un único producto.
/// </summary>
public sealed class RegistroVenta
{
    public int IdProducto { get; init; }

    public int Cantidad { get; init; }

    public string? Cliente { get; init; }
}
