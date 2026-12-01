using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;

namespace FarmacorpTest.Pruebas.Estrategias;

public class ReglasNegocioBasePruebas
{
    private readonly ReglasNegocioBase _reglas = new();

    public static TheoryData<decimal, decimal> PreciosEsperados => new()
    {
        { 10m, 15m },
        { 8.50m, 12.75m },
        { 0.99m, 1.49m }
    };

    [Theory]
    [MemberData(nameof(PreciosEsperados))]
    public void CalcularPrecio_AplicaMargenDelCincuentaPorCiento(decimal costo, decimal precioEsperado)
    {
        Assert.Equal(precioEsperado, _reglas.CalcularPrecio(costo));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public void PuedeAplicarDescuento_SoloConUnaUnicaCategoria(int cantidadCategorias, bool resultadoEsperado)
    {
        Assert.Equal(resultadoEsperado, _reglas.PuedeAplicarDescuento(cantidadCategorias));
    }

    [Fact]
    public void CalcularDescuento_ConUnaCategoria_AplicaTreintaPorCiento()
    {
        Assert.Equal(9m, _reglas.CalcularDescuento(30m, 1));
    }

    [Fact]
    public void CalcularDescuento_ConVariasCategorias_NoAplicaDescuento()
    {
        Assert.Equal(0m, _reglas.CalcularDescuento(30m, 2));
    }

    [Fact]
    public void ValidarStock_CantidadIgualAlStock_PermiteLaVenta()
    {
        Exception? excepcion = Record.Exception(() => _reglas.ValidarStock(5, 5));

        Assert.Null(excepcion);
    }

    [Fact]
    public void ValidarStock_CantidadMayorAlStock_RechazaLaVenta()
    {
        Assert.Throws<NegocioException>(() => _reglas.ValidarStock(5, 6));
    }
}
