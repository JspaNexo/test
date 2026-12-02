using FarmacorpTest.Datos.Excepciones;
using FarmacorpTest.Datos.Interfaces;
using FarmacorpTest.Datos.Repositorios;
using FarmacorpTest.Entidades;
using System.Data.Entity.Infrastructure;

namespace FarmacorpTest.Datos;

/// <summary>
/// Implementación de la unidad de trabajo. Todos los repositorios comparten el mismo
/// <see cref="FarmacorpContexto"/>, por lo que <see cref="GuardarCambiosAsync"/> confirma
/// los cambios de una operación de negocio de forma atómica.
/// </summary>
public class UnidadDeTrabajo : IUnidadDeTrabajo
{
    private readonly FarmacorpContexto _contexto;
    private IExpProductoRepositorio? _productos;
    private IRepositorio<ErpProducto>? _productosErp;
    private IRepositorio<TipoProducto>? _tiposProducto;
    private IRepositorio<Categoria>? _categorias;
    private IRepositorio<ProductoCategoria>? _productosCategorias;
    private IRepositorio<CodigoBarra>? _codigosBarras;
    private IRepositorio<VentaExpress>? _ventas;

    public UnidadDeTrabajo(FarmacorpContexto contexto)
    {
        _contexto = contexto;
    }

    public IExpProductoRepositorio Productos => _productos ??= new ExpProductoRepositorio(_contexto);

    public IRepositorio<ErpProducto> ProductosErp => _productosErp ??= new Repositorio<ErpProducto>(_contexto);

    public IRepositorio<TipoProducto> TiposProducto => _tiposProducto ??= new Repositorio<TipoProducto>(_contexto);

    public IRepositorio<Categoria> Categorias => _categorias ??= new Repositorio<Categoria>(_contexto);

    public IRepositorio<ProductoCategoria> ProductosCategorias => _productosCategorias ??= new Repositorio<ProductoCategoria>(_contexto);

    public IRepositorio<CodigoBarra> CodigosBarras => _codigosBarras ??= new Repositorio<CodigoBarra>(_contexto);

    public IRepositorio<VentaExpress> Ventas => _ventas ??= new Repositorio<VentaExpress>(_contexto);

    public async Task<int> GuardarCambiosAsync(CancellationToken cancelacion = default)
    {
        try
        {
            return await _contexto.SaveChangesAsync(cancelacion);
        }
        catch (DbUpdateConcurrencyException excepcion)
        {
            throw new ConcurrenciaException(excepcion);
        }
    }
}
