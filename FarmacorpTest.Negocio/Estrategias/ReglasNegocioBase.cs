using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Recursos;

namespace FarmacorpTest.Negocio.Estrategias;

/// <summary>
/// Reglas del negocio Base.
/// </summary>
public class ReglasNegocioBase : IReglasNegocio
{
    private const decimal MARGEN_GANANCIA = 0.50m;
    private const decimal PORCENTAJE_DESCUENTO = 0.30m;
    private const int CATEGORIAS_PARA_DESCUENTO = 1;
    private const int DECIMALES_MONEDA = 2;

    public virtual TiposEstrategia Estrategia => TiposEstrategia.Base;

    public virtual string Descripcion => string.Format(Mensajes.DescripcionReglasBase, MargenGanancia, PorcentajeDescuento);

    public virtual decimal MargenGanancia => MARGEN_GANANCIA;

    public virtual decimal PorcentajeDescuento => PORCENTAJE_DESCUENTO;

    public decimal CalcularPrecio(decimal costo)
    {
        return Redondear(costo * (1 + MargenGanancia));
    }

    public bool PuedeAplicarDescuento(int cantidadCategorias)
    {
        return cantidadCategorias == CATEGORIAS_PARA_DESCUENTO;
    }

    public decimal CalcularDescuento(decimal subtotal, int cantidadCategorias)
    {
        return PuedeAplicarDescuento(cantidadCategorias)
            ? Redondear(subtotal * PorcentajeDescuento)
            : decimal.Zero;
    }

    public virtual void ValidarStock(int stockDisponible, int cantidad)
    {
        if (cantidad > stockDisponible)
        {
            throw new NegocioException(string.Format(Mensajes.StockInsuficiente, stockDisponible, cantidad));
        }
    }

    protected static decimal Redondear(decimal monto)
    {
        return Math.Round(monto, DECIMALES_MONEDA, MidpointRounding.AwayFromZero);
    }
}
