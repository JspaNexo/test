using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Recursos;

namespace FarmacorpTest.Negocio.Estrategias;

/// <summary>
/// Reglas de la estrategia GanaMax. Hereda del negocio Base y solo redefine
/// las reglas 1, 3 y 4; las reglas no especificadas se mantienen como en Base.
/// </summary>
public class ReglasNegocioGanaMax : ReglasNegocioBase
{
    private const decimal MARGEN_GANANCIA = 0.80m;
    private const decimal PORCENTAJE_DESCUENTO = 0.10m;
    private const int STOCK_MINIMO_REMANENTE = 10;

    public override TiposEstrategia Estrategia => TiposEstrategia.GanaMax;

    public override string Descripcion => string.Format(Mensajes.DescripcionReglasGanaMax, MargenGanancia, PorcentajeDescuento, STOCK_MINIMO_REMANENTE);

    public override decimal MargenGanancia => MARGEN_GANANCIA;

    public override decimal PorcentajeDescuento => PORCENTAJE_DESCUENTO;

    public override void ValidarStock(int stockDisponible, int cantidad)
    {
        base.ValidarStock(stockDisponible, cantidad);

        int stockRemanente = stockDisponible - cantidad;
        if (stockRemanente <= STOCK_MINIMO_REMANENTE)
        {
            throw new NegocioException(string.Format(Mensajes.StockRemanenteInsuficiente, stockRemanente, STOCK_MINIMO_REMANENTE));
        }
    }
}
