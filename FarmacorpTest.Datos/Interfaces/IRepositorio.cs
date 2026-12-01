using System.Linq.Expressions;

namespace FarmacorpTest.Datos.Interfaces;

/// <summary>
/// Repositorio genérico con las operaciones comunes de acceso a datos.
/// </summary>
/// <typeparam name="TEntidad">Entidad administrada por el repositorio.</typeparam>
public interface IRepositorio<TEntidad>
    where TEntidad : class
{
    Task<TEntidad?> ObtenerPorIdAsync(int id, CancellationToken cancelacion = default);

    Task<IReadOnlyList<TEntidad>> ListarAsync(CancellationToken cancelacion = default);

    Task<bool> ExisteAsync(Expression<Func<TEntidad, bool>> condicion, CancellationToken cancelacion = default);

    Task<int> ContarAsync(Expression<Func<TEntidad, bool>> condicion, CancellationToken cancelacion = default);

    Task AgregarAsync(TEntidad entidad, CancellationToken cancelacion = default);

    void Actualizar(TEntidad entidad);

    void Eliminar(TEntidad entidad);
}
