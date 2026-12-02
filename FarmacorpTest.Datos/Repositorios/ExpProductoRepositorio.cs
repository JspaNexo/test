using System.Data.Entity;
using FarmacorpTest.Datos.Interfaces;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Repositorios;

/// <summary>
/// Repositorio de productos del módulo Express con su información ERP.
/// </summary>
public class ExpProductoRepositorio : Repositorio<ExpProducto>, IExpProductoRepositorio
{
    public ExpProductoRepositorio(FarmacorpContexto contexto)
        : base(contexto)
    {
    }

    public async Task<ExpProducto?> ObtenerConDatosErpAsync(int idProducto, CancellationToken cancelacion = default)
    {
        return await Entidades
            .Include(producto => producto.ErpProducto)
            .FirstOrDefaultAsync(producto => producto.Id == idProducto, cancelacion);
    }

    public async Task<IReadOnlyList<ExpProducto>> ListarConDetalleAsync(CancellationToken cancelacion = default)
    {
        return await Entidades
            .AsNoTracking()
            .Include(producto => producto.TipoProducto)
            .Include(producto => producto.ErpProducto)
            .Include(producto => producto.ProductosCategorias.Select(detalle => detalle.Categoria))
            .Include(producto => producto.CodigosBarras)
            .OrderBy(producto => producto.Id)
            .ToListAsync(cancelacion);
    }
}
