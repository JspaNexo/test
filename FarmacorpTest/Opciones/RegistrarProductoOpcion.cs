using FarmacorpTest.Menu;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;

namespace FarmacorpTest.Opciones;

/// <summary>
/// Transacción 1: registro de un nuevo producto ERP.
/// </summary>
public class RegistrarProductoOpcion : IOpcionMenu
{
    private readonly IProductoServicio _productoServicio;
    private readonly LectorConsola _lector;
    private readonly EscritorConsola _escritor;

    public RegistrarProductoOpcion(IProductoServicio productoServicio, LectorConsola lector, EscritorConsola escritor)
    {
        _productoServicio = productoServicio;
        _lector = lector;
        _escritor = escritor;
    }

    public string Titulo => Textos.OpcionRegistrarProducto;

    public async Task EjecutarAsync(CancellationToken cancelacion)
    {
        _escritor.MostrarTitulo(Titulo);

        IReadOnlyList<TipoProductoDetalle> tiposProducto = await _productoServicio.ListarTiposProductoAsync(cancelacion);
        _escritor.MostrarLinea(Textos.TiposProductoDisponibles);
        foreach (TipoProductoDetalle tipo in tiposProducto)
        {
            _escritor.MostrarLinea(Textos.FormatoElementoLista, tipo.Id, tipo.Descripcion);
        }

        string nombre = _lector.LeerTexto(Textos.SolicitarNombre);
        int idTipoProducto = _lector.LeerEntero(Textos.SolicitarIdTipoProducto);
        decimal costo = _lector.LeerDecimal(Textos.SolicitarCosto);
        int stock = _lector.LeerEntero(Textos.SolicitarStockInicial);
        DateOnly fechaVencimiento = _lector.LeerFecha(Textos.SolicitarFechaVencimiento);
        string? observaciones = _lector.LeerTextoOpcional(Textos.SolicitarObservaciones);

        var registro = new RegistroProductoErp
        {
            Nombre = nombre,
            IdTipoProducto = idTipoProducto,
            Costo = costo,
            Stock = stock,
            FechaVencimiento = fechaVencimiento,
            Observaciones = observaciones
        };

        ProductoRegistrado producto = await _productoServicio.RegistrarProductoErpAsync(registro, cancelacion);

        _escritor.MostrarExito(string.Format(Textos.ProductoRegistrado, producto.IdProducto, producto.Nombre));
        _escritor.MostrarLinea(Textos.DetalleUniqueCodigo, producto.UniqueCodigo);
        _escritor.MostrarLinea(Textos.DetallePrecioCalculado, producto.Costo, producto.Precio, producto.MargenGanancia, producto.Estrategia);
    }
}
