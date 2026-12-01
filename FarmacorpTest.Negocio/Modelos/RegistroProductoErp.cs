namespace FarmacorpTest.Negocio.Modelos;

/// <summary>
/// Datos de entrada para registrar un nuevo producto ERP.
/// </summary>
public sealed class RegistroProductoErp
{
    public string Nombre { get; init; } = string.Empty;

    public decimal Costo { get; init; }

    public int Stock { get; init; }

    public DateOnly FechaVencimiento { get; init; }

    public int IdTipoProducto { get; init; }

    public string? Observaciones { get; init; }
}
