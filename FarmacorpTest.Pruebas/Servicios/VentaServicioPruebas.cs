using FarmacorpTest.Entidades;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Pruebas.Utilidades;

namespace FarmacorpTest.Pruebas.Servicios;

public class VentaServicioPruebas
{
    private static RegistroVenta CrearVenta(int idProducto, int cantidad)
    {
        return new RegistroVenta { IdProducto = idProducto, Cantidad = cantidad };
    }

    [Fact]
    public async Task RegistrarVenta_ProductoConUnaCategoria_AplicaReglasBase()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20, EscenarioPruebas.ID_CATEGORIA_ANALGESICOS);

        VentaRegistrada venta = await escenario.Ventas.RegistrarVentaAsync(CrearVenta(producto.IdProducto, 2));

        // Regla 3: 30 % de descuento sobre 2 x 15,00.
        Assert.Equal(30m, venta.Subtotal);
        Assert.Equal(9m, venta.Descuento);
        Assert.Equal(21m, venta.Total);

        // Regla 2: la venta registra el UniqueCodigo del producto.
        VentaExpress ventaGuardada = Assert.Single(escenario.Contexto.VentasExpress);
        Assert.Equal(producto.UniqueCodigo, ventaGuardada.UniqueProducto);

        // Regla 5: la venta actualiza el stock del módulo ERP.
        ErpProducto datosErp = Assert.Single(escenario.Contexto.ErpProductos);
        Assert.Equal(18, datosErp.Stock);
        Assert.Equal(18, venta.StockRestante);
    }

    [Fact]
    public async Task RegistrarVenta_ProductoConVariasCategorias_NoAplicaDescuento()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(
            10m,
            20,
            EscenarioPruebas.ID_CATEGORIA_MEDICAMENTOS,
            EscenarioPruebas.ID_CATEGORIA_ANALGESICOS);

        VentaRegistrada venta = await escenario.Ventas.RegistrarVentaAsync(CrearVenta(producto.IdProducto, 2));

        Assert.Equal(0m, venta.Descuento);
        Assert.Equal(30m, venta.Total);
    }

    [Fact]
    public async Task RegistrarVenta_ProductoSinCategorias_NoAplicaDescuento()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20);

        VentaRegistrada venta = await escenario.Ventas.RegistrarVentaAsync(CrearVenta(producto.IdProducto, 1));

        Assert.Equal(0m, venta.Descuento);
    }

    [Fact]
    public async Task RegistrarVenta_StockInsuficiente_LanzaNegocioExceptionSinModificarStock()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 3);

        await Assert.ThrowsAsync<NegocioException>(() => escenario.Ventas.RegistrarVentaAsync(CrearVenta(producto.IdProducto, 4)));

        Assert.Equal(3, Assert.Single(escenario.Contexto.ErpProductos).Stock);
        Assert.Empty(escenario.Contexto.VentasExpress);
    }

    [Fact]
    public async Task RegistrarVenta_GanaMax_AplicaDescuentoDelDiezPorCiento()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioGanaMax());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20, EscenarioPruebas.ID_CATEGORIA_ANALGESICOS);

        VentaRegistrada venta = await escenario.Ventas.RegistrarVentaAsync(CrearVenta(producto.IdProducto, 9));

        // Precio GanaMax 18,00 x 9 = 162,00; descuento 10 % = 16,20; quedan 11 unidades.
        Assert.Equal(162m, venta.Subtotal);
        Assert.Equal(16.20m, venta.Descuento);
        Assert.Equal(145.80m, venta.Total);
        Assert.Equal(11, venta.StockRestante);
    }

    [Fact]
    public async Task RegistrarVenta_GanaMaxDejaStockDeDiez_LanzaNegocioException()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioGanaMax());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20);

        await Assert.ThrowsAsync<NegocioException>(() => escenario.Ventas.RegistrarVentaAsync(CrearVenta(producto.IdProducto, 10)));

        Assert.Equal(20, Assert.Single(escenario.Contexto.ErpProductos).Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task RegistrarVenta_CantidadNoPositiva_LanzaNegocioException(int cantidad)
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20);

        await Assert.ThrowsAsync<NegocioException>(() => escenario.Ventas.RegistrarVentaAsync(CrearVenta(producto.IdProducto, cantidad)));
    }

    [Fact]
    public async Task RegistrarVenta_ProductoInexistente_LanzaNegocioException()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());

        await Assert.ThrowsAsync<NegocioException>(() => escenario.Ventas.RegistrarVentaAsync(CrearVenta(999, 1)));
    }
}
