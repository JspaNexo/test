using FarmacorpTest.Menu;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;

namespace FarmacorpTest.Opciones;

/// <summary>
/// Transacción 3: asignación de una categoría a un producto.
/// </summary>
public class AsignarCategoriaOpcion : IOpcionMenu
{
    private readonly IProductoServicio _productoServicio;
    private readonly ICategoriaServicio _categoriaServicio;
    private readonly LectorConsola _lector;
    private readonly EscritorConsola _escritor;

    public AsignarCategoriaOpcion(
        IProductoServicio productoServicio,
        ICategoriaServicio categoriaServicio,
        LectorConsola lector,
        EscritorConsola escritor)
    {
        _productoServicio = productoServicio;
        _categoriaServicio = categoriaServicio;
        _lector = lector;
        _escritor = escritor;
    }

    public string Titulo => Textos.OpcionAsignarCategoria;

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
        int idProducto = _lector.LeerEntero(Textos.SolicitarIdProducto);

        IReadOnlyList<CategoriaDetalle> categorias = await _categoriaServicio.ListarCategoriasAsync(cancelacion);
        _escritor.MostrarCategorias(categorias);
        int idCategoria = _lector.LeerEntero(Textos.SolicitarIdCategoria);

        CategoriaAsignada asignacion = await _categoriaServicio.AsignarCategoriaAsync(idProducto, idCategoria, cancelacion);

        _escritor.MostrarExito(string.Format(Textos.CategoriaAsignada, asignacion.Producto, asignacion.Categoria, asignacion.TotalCategoriasProducto));
        if (asignacion.TieneDescuento)
        {
            _escritor.MostrarLinea(Textos.ConDescuentoCategoriaUnica);
        }
        else
        {
            _escritor.MostrarLinea(Textos.SinDescuentoCategoriaUnica, asignacion.TotalCategoriasProducto);
        }
    }
}
