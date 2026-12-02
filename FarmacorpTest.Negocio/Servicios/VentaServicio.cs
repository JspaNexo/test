using FarmacorpTest.Datos.Excepciones;
using FarmacorpTest.Datos.Interfaces;
using FarmacorpTest.Entidades;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Negocio.Recursos;

namespace FarmacorpTest.Negocio.Servicios;

/// <summary>
/// Registro de ventas de un único producto (transacción 4).
/// </summary>
public class VentaServicio : IVentaServicio
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IReglasNegocio _reglasNegocio;
    private readonly TimeProvider _proveedorTiempo;

    public VentaServicio(IUnidadDeTrabajo unidadDeTrabajo, IReglasNegocio reglasNegocio, TimeProvider proveedorTiempo)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _reglasNegocio = reglasNegocio;
        _proveedorTiempo = proveedorTiempo;
    }

    public async Task<VentaRegistrada> RegistrarVentaAsync(RegistroVenta registro, CancellationToken cancelacion = default)
    {
        if (registro is null)
        {
            throw new ArgumentNullException(nameof(registro));
        }
        ValidarRegistro(registro);

        // 4.a: la venta se realiza para un único producto.
        ExpProducto producto = await _unidadDeTrabajo.Productos.ObtenerConDatosErpAsync(registro.IdProducto, cancelacion)
            ?? throw new NegocioException(string.Format(Mensajes.ProductoNoExiste, registro.IdProducto));

        if (!producto.EsActivo)
        {
            throw new NegocioException(string.Format(Mensajes.ProductoInactivo, producto.Id));
        }

        ErpProducto datosErp = producto.ErpProducto
            ?? throw new NegocioException(string.Format(Mensajes.ProductoSinDatosErp, producto.Id));

        // Regla de Negocio 4: solo se permite la venta si el stock lo permite.
        _reglasNegocio.ValidarStock(datosErp.Stock, registro.Cantidad);

        // Regla de Negocio 3: descuento si y solo si el producto tiene una única categoría.
        int cantidadCategorias = await _unidadDeTrabajo.ProductosCategorias.ContarAsync(detalle => detalle.IdProducto == producto.Id, cancelacion);
        decimal subtotal = producto.Precio * registro.Cantidad;
        decimal descuento = _reglasNegocio.CalcularDescuento(subtotal, cantidadCategorias);

        var venta = new VentaExpress
        {
            Fecha = _proveedorTiempo.GetLocalNow().DateTime,
            Cliente = string.IsNullOrWhiteSpace(registro.Cliente) ? null : registro.Cliente?.Trim(),
            Producto = producto.Nombre,
            // Regla de Negocio 2: se registra el UniqueCodigo del producto como parte de la venta.
            UniqueProducto = datosErp.UniqueCodigo,
            Cantidad = registro.Cantidad,
            Precio = producto.Precio,
            Descuento = descuento,
            Total = subtotal - descuento,
            IdProducto = producto.Id
        };

        // Regla de Negocio 5: la venta actualiza el stock del artículo en el módulo ERP.
        datosErp.Stock -= registro.Cantidad;

        await _unidadDeTrabajo.Ventas.AgregarAsync(venta, cancelacion);
        await GuardarVentaAsync(cancelacion);

        return new VentaRegistrada
        {
            IdVenta = venta.Id,
            Producto = venta.Producto,
            UniqueProducto = datosErp.UniqueCodigo,
            Cantidad = venta.Cantidad,
            Precio = venta.Precio,
            Subtotal = subtotal,
            Descuento = descuento,
            Total = venta.Total,
            StockRestante = datosErp.Stock,
            Estrategia = _reglasNegocio.Estrategia
        };
    }

    public async Task<IReadOnlyList<VentaDetalle>> ListarVentasAsync(CancellationToken cancelacion = default)
    {
        IReadOnlyList<VentaExpress> ventas = await _unidadDeTrabajo.Ventas.ListarAsync(cancelacion);

        return ventas
            .OrderByDescending(venta => venta.Fecha)
            .Select(venta => new VentaDetalle
            {
                Id = venta.Id,
                Fecha = venta.Fecha,
                Cliente = venta.Cliente,
                Producto = venta.Producto,
                UniqueProducto = venta.UniqueProducto,
                Cantidad = venta.Cantidad,
                Precio = venta.Precio,
                Descuento = venta.Descuento ?? decimal.Zero,
                Total = venta.Total
            })
            .ToList();
    }

    private static void ValidarRegistro(RegistroVenta registro)
    {
        if (registro.Cantidad <= 0)
        {
            throw new NegocioException(Mensajes.CantidadInvalida);
        }

        if (registro.Cliente?.Trim().Length > LongitudesMaximas.CLIENTE)
        {
            throw new NegocioException(string.Format(Mensajes.ClienteExcedeLongitud, LongitudesMaximas.CLIENTE));
        }
    }

    private async Task GuardarVentaAsync(CancellationToken cancelacion)
    {
        try
        {
            await _unidadDeTrabajo.GuardarCambiosAsync(cancelacion);
        }
        catch (ConcurrenciaException excepcion)
        {
            throw new NegocioException(Mensajes.StockModificadoConcurrentemente, excepcion);
        }
    }
}
