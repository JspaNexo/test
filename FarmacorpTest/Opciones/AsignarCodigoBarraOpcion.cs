using FarmacorpTest.Menu;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;

namespace FarmacorpTest.Opciones;

/// <summary>
/// Transacción 2: asignación de un código de barras a un producto.
/// </summary>
public class AsignarCodigoBarraOpcion : IOpcionMenu
{
    private readonly IProductoServicio _productoServicio;
    private readonly ICodigoBarraServicio _codigoBarraServicio;
    private readonly LectorConsola _lector;
    private readonly EscritorConsola _escritor;

    public AsignarCodigoBarraOpcion(
        IProductoServicio productoServicio,
        ICodigoBarraServicio codigoBarraServicio,
        LectorConsola lector,
        EscritorConsola escritor)
    {
        _productoServicio = productoServicio;
        _codigoBarraServicio = codigoBarraServicio;
        _lector = lector;
        _escritor = escritor;
    }

    public string Titulo => Textos.OpcionAsignarCodigoBarra;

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

        CodigoBarraAsignado codigoBarra = await _codigoBarraServicio.AsignarCodigoBarraAsync(idProducto, cancelacion);

        _escritor.MostrarExito(string.Format(Textos.CodigoBarraAsignado, codigoBarra.Producto));
        _escritor.MostrarLinea(Textos.DetalleCodigoBarra, codigoBarra.IdCodigoBarra, codigoBarra.UniqueCodigo, codigoBarra.TotalCodigosProducto);
    }
}
