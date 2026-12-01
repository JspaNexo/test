using FarmacorpTest.Menu;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;

namespace FarmacorpTest.Opciones;

/// <summary>
/// Consulta de productos con su stock, categorías y códigos de barras.
/// </summary>
public class ListarProductosOpcion : IOpcionMenu
{
    private readonly IProductoServicio _productoServicio;
    private readonly EscritorConsola _escritor;

    public ListarProductosOpcion(IProductoServicio productoServicio, EscritorConsola escritor)
    {
        _productoServicio = productoServicio;
        _escritor = escritor;
    }

    public string Titulo => Textos.OpcionListarProductos;

    public async Task EjecutarAsync(CancellationToken cancelacion)
    {
        _escritor.MostrarTitulo(Titulo);

        IReadOnlyList<ProductoDetalle> productos = await _productoServicio.ListarProductosAsync(cancelacion);
        if (productos.Count == 0)
        {
            _escritor.MostrarAdvertencia(Textos.SinProductos);
            return;
        }

        _escritor.MostrarProductos(productos);
    }
}
