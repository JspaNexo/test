using System.Data.Entity;
using System.Linq.Expressions;
using FarmacorpTest.Datos.Interfaces;

namespace FarmacorpTest.Datos.Repositorios;

/// <summary>
/// Implementación genérica del repositorio sobre Entity Framework 6.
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
        return await Entidades.FindAsync(cancelacion, id);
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

    public virtual Task AgregarAsync(TEntidad entidad, CancellationToken cancelacion = default)
    {
        // Entity Framework 6 no tiene Add asíncrono: agregar solo marca la entidad en memoria.
        cancelacion.ThrowIfCancellationRequested();
        Entidades.Add(entidad);

        return Task.CompletedTask;
    }

    public virtual void Actualizar(TEntidad entidad)
    {
        if (Contexto.Entry(entidad).State == EntityState.Detached)
        {
            Entidades.Attach(entidad);
        }

        Contexto.Entry(entidad).State = EntityState.Modified;
    }

    public virtual void Eliminar(TEntidad entidad)
    {
        Entidades.Remove(entidad);
    }
}
