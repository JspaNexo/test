using FarmacorpTest.Datos.Interfaces;
using FarmacorpTest.Entidades;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Negocio.Recursos;

namespace FarmacorpTest.Negocio.Servicios;

/// <summary>
/// Registro de nuevos productos ERP (transacción 1).
/// </summary>
public class ProductoServicio : IProductoServicio
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IReglasNegocio _reglasNegocio;
    private readonly IGeneradorCodigoUnico _generadorCodigo;
    private readonly TimeProvider _proveedorTiempo;

    public ProductoServicio(
        IUnidadDeTrabajo unidadDeTrabajo,
        IReglasNegocio reglasNegocio,
        IGeneradorCodigoUnico generadorCodigo,
        TimeProvider proveedorTiempo)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _reglasNegocio = reglasNegocio;
        _generadorCodigo = generadorCodigo;
        _proveedorTiempo = proveedorTiempo;
    }

    public async Task<ProductoRegistrado> RegistrarProductoErpAsync(RegistroProductoErp registro, CancellationToken cancelacion = default)
    {
        if (registro is null)
        {
            throw new ArgumentNullException(nameof(registro));
        }

        DateTime fechaActual = _proveedorTiempo.GetLocalNow().DateTime;
        ValidarRegistro(registro, fechaActual.Date);

        bool existeTipoProducto = await _unidadDeTrabajo.TiposProducto.ExisteAsync(tipo => tipo.Id == registro.IdTipoProducto, cancelacion);
        if (!existeTipoProducto)
        {
            throw new NegocioException(string.Format(Mensajes.TipoProductoNoExiste, registro.IdTipoProducto));
        }

        var producto = new ExpProducto
        {
            Nombre = registro.Nombre.Trim(),
            // Regla de Negocio 1: el precio se calcula como un margen sobre el costo.
            Precio = _reglasNegocio.CalcularPrecio(registro.Costo),
            EsActivo = true,
            FechaVencimiento = registro.FechaVencimiento.Date,
            Observaciones = string.IsNullOrWhiteSpace(registro.Observaciones) ? null : registro.Observaciones?.Trim(),
            IdTipoProducto = registro.IdTipoProducto,
            ErpProducto = new ErpProducto
            {
                Costo = registro.Costo,
                // 1.a: el UniqueCodigo del producto se genera automáticamente.
                UniqueCodigo = _generadorCodigo.Generar(),
                FechaRegistro = fechaActual,
                Stock = registro.Stock
            }
        };

        await _unidadDeTrabajo.Productos.AgregarAsync(producto, cancelacion);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        return new ProductoRegistrado
        {
            IdProducto = producto.Id,
            Nombre = producto.Nombre,
            Costo = producto.ErpProducto.Costo,
            Precio = producto.Precio,
            UniqueCodigo = producto.ErpProducto.UniqueCodigo,
            Stock = producto.ErpProducto.Stock,
            Estrategia = _reglasNegocio.Estrategia,
            MargenGanancia = _reglasNegocio.MargenGanancia
        };
    }

    public async Task<IReadOnlyList<ProductoDetalle>> ListarProductosAsync(CancellationToken cancelacion = default)
    {
        IReadOnlyList<ExpProducto> productos = await _unidadDeTrabajo.Productos.ListarConDetalleAsync(cancelacion);

        return productos
            .Select(producto => new ProductoDetalle
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                TipoProducto = producto.TipoProducto?.Descripcion ?? string.Empty,
                Precio = producto.Precio,
                Costo = producto.ErpProducto?.Costo,
                Stock = producto.ErpProducto?.Stock,
                UniqueCodigo = producto.ErpProducto?.UniqueCodigo,
                EsActivo = producto.EsActivo,
                FechaVencimiento = producto.FechaVencimiento,
                Categorias = producto.ProductosCategorias
                    .Select(detalle => detalle.Categoria?.Descripcion ?? string.Empty)
                    .ToList(),
                CantidadCodigosBarras = producto.CodigosBarras.Count
            })
            .ToList();
    }

    public async Task<IReadOnlyList<TipoProductoDetalle>> ListarTiposProductoAsync(CancellationToken cancelacion = default)
    {
        IReadOnlyList<TipoProducto> tipos = await _unidadDeTrabajo.TiposProducto.ListarAsync(cancelacion);

        return tipos
            .OrderBy(tipo => tipo.Id)
            .Select(tipo => new TipoProductoDetalle { Id = tipo.Id, Descripcion = tipo.Descripcion })
            .ToList();
    }

    private static void ValidarRegistro(RegistroProductoErp registro, DateTime fechaActual)
    {
        if (string.IsNullOrWhiteSpace(registro.Nombre))
        {
            throw new NegocioException(Mensajes.NombreObligatorio);
        }

        if (registro.Nombre.Trim().Length > LongitudesMaximas.NOMBRE_PRODUCTO)
        {
            throw new NegocioException(string.Format(Mensajes.NombreExcedeLongitud, LongitudesMaximas.NOMBRE_PRODUCTO));
        }

        if (registro.Observaciones?.Trim().Length > LongitudesMaximas.OBSERVACIONES)
        {
            throw new NegocioException(string.Format(Mensajes.ObservacionesExcedeLongitud, LongitudesMaximas.OBSERVACIONES));
        }

        if (registro.Costo <= decimal.Zero)
        {
            throw new NegocioException(Mensajes.CostoInvalido);
        }

        if (registro.Stock < 0)
        {
            throw new NegocioException(Mensajes.StockInicialInvalido);
        }

        if (registro.FechaVencimiento.Date <= fechaActual)
        {
            throw new NegocioException(Mensajes.FechaVencimientoInvalida);
        }
    }
}
