using FarmacorpTest.Entidades;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Pruebas.Utilidades;

namespace FarmacorpTest.Pruebas.Servicios;

public class CategoriaYCodigoBarraServicioPruebas
{
    [Fact]
    public async Task AsignarCategoria_PrimeraCategoria_IndicaQueTieneDescuento()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20);

        CategoriaAsignada asignacion = await escenario.Categorias.AsignarCategoriaAsync(producto.IdProducto, EscenarioPruebas.ID_CATEGORIA_ANALGESICOS);

        Assert.Equal(1, asignacion.TotalCategoriasProducto);
        Assert.True(asignacion.TieneDescuento);
    }

    [Fact]
    public async Task AsignarCategoria_CategoriaYaAsignada_LanzaNegocioException()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20, EscenarioPruebas.ID_CATEGORIA_ANALGESICOS);

        await Assert.ThrowsAsync<NegocioException>(() =>
            escenario.Categorias.AsignarCategoriaAsync(producto.IdProducto, EscenarioPruebas.ID_CATEGORIA_ANALGESICOS));
    }

    [Fact]
    public async Task AsignarCategoria_CategoriaInactiva_LanzaNegocioException()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20);
        var categoriaInactiva = new Categoria { Descripcion = "Descontinuados", EsActiva = false };
        escenario.Contexto.Categorias.Add(categoriaInactiva);
        await escenario.Contexto.SaveChangesAsync();

        await Assert.ThrowsAsync<NegocioException>(() =>
            escenario.Categorias.AsignarCategoriaAsync(producto.IdProducto, categoriaInactiva.Id));
    }

    [Fact]
    public async Task AsignarCodigoBarra_GeneraUniqueCodigoDistintoPorCadaCodigo()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());
        ProductoRegistrado producto = await escenario.RegistrarProductoAsync(10m, 20);

        CodigoBarraAsignado primero = await escenario.CodigosBarras.AsignarCodigoBarraAsync(producto.IdProducto);
        CodigoBarraAsignado segundo = await escenario.CodigosBarras.AsignarCodigoBarraAsync(producto.IdProducto);

        Assert.NotEqual(Guid.Empty, primero.UniqueCodigo);
        Assert.NotEqual(primero.UniqueCodigo, segundo.UniqueCodigo);
        Assert.Equal(2, segundo.TotalCodigosProducto);
    }

    [Fact]
    public async Task AsignarCodigoBarra_ProductoInexistente_LanzaNegocioException()
    {
        using var escenario = new EscenarioPruebas(new ReglasNegocioBase());

        await Assert.ThrowsAsync<NegocioException>(() => escenario.CodigosBarras.AsignarCodigoBarraAsync(999));
    }
}
