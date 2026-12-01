using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Interfaces;

/// <summary>
/// Unidad de trabajo (patrón Unit of Work): agrupa los repositorios que comparten
/// el mismo contexto y confirma todos los cambios en una sola transacción.
/// </summary>
public interface IUnidadDeTrabajo
{
    IExpProductoRepositorio Productos { get; }

    IRepositorio<ErpProducto> ProductosErp { get; }

    IRepositorio<TipoProducto> TiposProducto { get; }

    IRepositorio<Categoria> Categorias { get; }

    IRepositorio<ProductoCategoria> ProductosCategorias { get; }

    IRepositorio<CodigoBarra> CodigosBarras { get; }

    IRepositorio<VentaExpress> Ventas { get; }

    Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default);
}
