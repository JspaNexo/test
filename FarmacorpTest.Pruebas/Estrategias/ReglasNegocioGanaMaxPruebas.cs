using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;

namespace FarmacorpTest.Pruebas.Estrategias;

public class ReglasNegocioGanaMaxPruebas
{
    private readonly ReglasNegocioGanaMax _reglas = new();

    [Fact]
    public void CalcularPrecio_AplicaMargenDelOchentaPorCiento()
    {
        Assert.Equal(18m, _reglas.CalcularPrecio(10m));
    }

    [Fact]
    public void CalcularDescuento_ConUnaCategoria_AplicaDiezPorCiento()
    {
        Assert.Equal(10.50m, _reglas.CalcularDescuento(105m, 1));
    }

    [Fact]
    public void CalcularDescuento_ConVariasCategorias_NoAplicaDescuento()
    {
        Assert.Equal(0m, _reglas.CalcularDescuento(105m, 3));
    }

    [Fact]
    public void ValidarStock_StockRemanenteMayorADiez_PermiteLaVenta()
    {
        Exception? excepcion = Record.Exception(() => _reglas.ValidarStock(20, 9));

        Assert.Null(excepcion);
    }

    [Fact]
    public void ValidarStock_StockRemanenteIgualADiez_RechazaLaVenta()
    {
        Assert.Throws<NegocioException>(() => _reglas.ValidarStock(20, 10));
    }

    [Fact]
    public void ValidarStock_SinStockDisponible_RechazaLaVenta()
    {
        Assert.Throws<NegocioException>(() => _reglas.ValidarStock(5, 6));
    }
}
