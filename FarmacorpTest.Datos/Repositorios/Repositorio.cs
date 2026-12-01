using System.Linq.Expressions;
using FarmacorpTest.Datos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FarmacorpTest.Datos.Repositorios;

/// <summary>
/// Implementación genérica del repositorio sobre Entity Framework Core.
/// </summary>
/// <typeparam name="TEntidad">Entidad administrada por el repositorio.</typeparam>
public class Repositorio<TEntidad> : IRepositorio<TEntidad>
    where TEntidad : class
{
    public Repositorio(FarmacorpContexto contexto)
    {
        Contexto = contexto;
    }

    protected FarmacorpContexto Contexto { get; }

    protected DbSet<TEntidad> Entidades => Contexto.Set<TEntidad>();

    public virtual async Task<TEntidad?> ObtenerPorIdAsync(int id, CancellationToken cancelacion = default)
    {
        return await Entidades.FindAsync([id], cancelacion);
    }

    public virtual async Task<IReadOnlyList<TEntidad>> ListarAsync(CancellationToken cancelacion = default)
    {
        return await Entidades.AsNoTracking().ToListAsync(cancelacion);
    }

    public virtual Task<bool> ExisteAsync(Expression<Func<TEntidad, bool>> condicion, CancellationToken cancelacion = default)
    {
        return Entidades.AnyAsync(condicion, cancelacion);
    }

    public virtual Task<int> ContarAsync(Expression<Func<TEntidad, bool>> condicion, CancellationToken cancelacion = default)
    {
        return Entidades.CountAsync(condicion, cancelacion);
    }

    public virtual async Task AgregarAsync(TEntidad entidad, CancellationToken cancelacion = default)
    {
        await Entidades.AddAsync(entidad, cancelacion);
    }

    public virtual void Actualizar(TEntidad entidad)
    {
        Entidades.Update(entidad);
    }

    public virtual void Eliminar(TEntidad entidad)
    {
        Entidades.Remove(entidad);
    }
}
