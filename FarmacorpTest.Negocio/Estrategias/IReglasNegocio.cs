namespace FarmacorpTest.Negocio.Estrategias;

/// <summary>
/// Reglas de negocio intercambiables (patrón Strategy). Cada estrategia define
/// los valores de las reglas 1, 3 y 4; el resto se mantiene igual al negocio Base.
/// </summary>
public interface IReglasNegocio
{
    TiposEstrategia Estrategia { get; }

    string Descripcion { get; }

    decimal MargenGanancia { get; }

    decimal PorcentajeDescuento { get; }

    /// <summary>
    /// Regla de Negocio 1: precio del producto como margen sobre el costo.
    /// </summary>
    decimal CalcularPrecio(decimal costo);

    /// <summary>
    /// Regla de Negocio 3: el descuento aplica si y solo si el producto tiene una única categoría.
    /// </summary>
    bool PuedeAplicarDescuento(int cantidadCategorias);

    /// <summary>
    /// Regla de Negocio 3: monto del descuento sobre el subtotal de la venta.
    /// </summary>
    decimal CalcularDescuento(decimal subtotal, int cantidadCategorias);

    /// <summary>
    /// Regla de Negocio 4: valida que el stock permita realizar la venta.
    /// </summary>
    void ValidarStock(int stockDisponible, int cantidad);
}
