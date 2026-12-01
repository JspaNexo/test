using FarmacorpTest.Entidades;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Pruebas.Utilidades;

namespace FarmacorpTest.Pruebas.Servicios;

public class ProductoServicioPruebas
{
    [Fact]
    public async Task RegistrarProductoErp_EstrategiaBase_CalculaPrecioYGeneraUniqueCodigo()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());

        ProductoRegistrado producto = await escenario.Productos.RegistrarProductoErpAsync(EscenarioPruebas.CrearRegistroProducto(10m, 20));

        ErpProducto datosErp = Assert.Single(escenario.Contexto.ErpProductos);
        Assert.Equal(15m, producto.Precio);
        Assert.NotEqual(Guid.Empty, producto.UniqueCodigo);
        Assert.Equal(producto.UniqueCodigo, datosErp.UniqueCodigo);
        Assert.Equal(20, datosErp.Stock);
    }

    [Fact]
    public async Task RegistrarProductoErp_EstrategiaGanaMax_CalculaPrecioConMargenDelOchenta()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioGanaMax());

        ProductoRegistrado producto = await escenario.Productos.RegistrarProductoErpAsync(EscenarioPruebas.CrearRegistroProducto(10m, 20));

        Assert.Equal(18m, producto.Precio);
        Assert.Equal(TiposEstrategia.GanaMax, producto.Estrategia);
    }

    [Fact]
    public async Task RegistrarProductoErp_GeneraUniqueCodigoDistintoPorProducto()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());

        ProductoRegistrado primero = await escenario.Productos.RegistrarProductoErpAsync(EscenarioPruebas.CrearRegistroProducto(10m, 5));
        ProductoRegistrado segundo = await escenario.Productos.RegistrarProductoErpAsync(EscenarioPruebas.CrearRegistroProducto(10m, 5));

        Assert.NotEqual(primero.UniqueCodigo, segundo.UniqueCodigo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task RegistrarProductoErp_CostoNoPositivo_LanzaNegocioException(int costo)
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());

        await Assert.ThrowsAsync<NegocioException>(() =>
            escenario.Productos.RegistrarProductoErpAsync(EscenarioPruebas.CrearRegistroProducto(costo, 5)));
    }

    [Fact]
    public async Task RegistrarProductoErp_TipoProductoInexistente_LanzaNegocioException()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        var registro = new RegistroProductoErp
        {
            Nombre = "Producto de prueba",
            Costo = 10m,
            Stock = 5,
            FechaVencimiento = DateOnly.FromDateTime(DateTime.Today.AddYears(1)),
            IdTipoProducto = 999
        };

        await Assert.ThrowsAsync<NegocioException>(() => escenario.Productos.RegistrarProductoErpAsync(registro));
    }
}
