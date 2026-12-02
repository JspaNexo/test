using FarmacorpTest.Datos.Interfaces;
using FarmacorpTest.Entidades;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Negocio.Recursos;

namespace FarmacorpTest.Negocio.Servicios;

/// <summary>
/// Asignación de categorías a productos (transacción 3).
/// </summary>
public class CategoriaServicio : ICategoriaServicio
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IReglasNegocio _reglasNegocio;
    private readonly TimeProvider _proveedorTiempo;

    public CategoriaServicio(IUnidadDeTrabajo unidadDeTrabajo, IReglasNegocio reglasNegocio, TimeProvider proveedorTiempo)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _reglasNegocio = reglasNegocio;
        _proveedorTiempo = proveedorTiempo;
    }

    public async Task<CategoriaAsignada> AsignarCategoriaAsync(int idProducto, int idCategoria, CancellationToken cancelacion = default)
    {
        ExpProducto producto = await _unidadDeTrabajo.Productos.ObtenerPorIdAsync(idProducto, cancelacion)
            ?? throw new NegocioException(string.Format(Mensajes.ProductoNoExiste, idProducto));

        Categoria categoria = await _unidadDeTrabajo.Categorias.ObtenerPorIdAsync(idCategoria, cancelacion)
            ?? throw new NegocioException(string.Format(Mensajes.CategoriaNoExiste, idCategoria));

        if (!categoria.EsActiva)
        {
            throw new NegocioException(string.Format(Mensajes.CategoriaInactiva, idCategoria));
        }

        bool estaAsignada = await _unidadDeTrabajo.ProductosCategorias.ExisteAsync(
            detalle => detalle.IdProducto == idProducto && detalle.IdCategoria == idCategoria,
            cancelacion);
        if (estaAsignada)
        {
            throw new NegocioException(string.Format(Mensajes.CategoriaYaAsignada, producto.Nombre, categoria.Descripcion));
        }

        var asignacion = new ProductoCategoria
        {
            FechaCreacion = _proveedorTiempo.GetLocalNow().DateTime,
            IdProducto = producto.Id,
            IdCategoria = categoria.Id
        };

        await _unidadDeTrabajo.ProductosCategorias.AgregarAsync(asignacion, cancelacion);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        int totalCategorias = await _unidadDeTrabajo.ProductosCategorias.ContarAsync(detalle => detalle.IdProducto == producto.Id, cancelacion);

        return new CategoriaAsignada
        {
            IdDetalle = asignacion.Id,
            Producto = producto.Nombre,
            Categoria = categoria.Descripcion,
            TotalCategoriasProducto = totalCategorias,
            TieneDescuento = _reglasNegocio.PuedeAplicarDescuento(totalCategorias)
        };
    }

    public async Task<IReadOnlyList<CategoriaDetalle>> ListarCategoriasAsync(CancellationToken cancelacion = default)
    {
        IReadOnlyList<Categoria> categorias = await _unidadDeTrabajo.Categorias.ListarAsync(cancelacion);
        Dictionary<int, string> descripciones = categorias.ToDictionary(categoria => categoria.Id, categoria => categoria.Descripcion);

        return categorias
            .OrderBy(categoria => categoria.Id)
            .Select(categoria => new CategoriaDetalle
            {
                Id = categoria.Id,
                Descripcion = categoria.Descripcion,
                CategoriaPadre = ObtenerDescripcionPadre(categoria, descripciones),
                EsActiva = categoria.EsActiva
            })
            .ToList();
    }

    private static string? ObtenerDescripcionPadre(Categoria categoria, Dictionary<int, string> descripciones)
    {
        return categoria.IdPadre.HasValue && descripciones.TryGetValue(categoria.IdPadre.Value, out string? descripcionPadre)
            ? descripcionPadre
            : null;
    }
}
