using FarmacorpTest.Menu;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;

namespace FarmacorpTest.Opciones;

/// <summary>
/// Transacción 4: registro de una venta de un único producto.
/// </summary>
public class RegistrarVentaOpcion : IOpcionMenu
{
    private readonly IProductoServicio _productoServicio;
    private readonly IVentaServicio _ventaServicio;
    private readonly LectorConsola _lector;
    private readonly EscritorConsola _escritor;

    public RegistrarVentaOpcion(
        IProductoServicio productoServicio,
        IVentaServicio ventaServicio,
        LectorConsola lector,
        EscritorConsola escritor)
    {
        _productoServicio = productoServicio;
        _ventaServicio = ventaServicio;
        _lector = lector;
        _escritor = escritor;
    }

    public string Titulo => Textos.OpcionRegistrarVenta;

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
        int cantidad = _lector.LeerEntero(Textos.SolicitarCantidad);
        string? cliente = _lector.LeerTextoOpcional(Textos.SolicitarCliente);

        var registro = new RegistroVenta
        {
            IdProducto = idProducto,
            Cantidad = cantidad,
            Cliente = cliente
        };

        VentaRegistrada venta = await _ventaServicio.RegistrarVentaAsync(registro, cancelacion);

        _escritor.MostrarExito(string.Format(Textos.VentaRegistrada, venta.IdVenta, venta.Estrategia));
        _escritor.MostrarLinea(Textos.DetalleVentaProducto, venta.Producto, venta.UniqueProducto);
        _escritor.MostrarLinea(Textos.DetalleVentaImportes, venta.Cantidad, venta.Precio, venta.Subtotal, venta.Descuento, venta.Total);
        _escritor.MostrarLinea(Textos.DetalleVentaStock, venta.StockRestante);
    }
}
