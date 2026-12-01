namespace FarmacorpTest.Datos.Interfaces;

/// <summary>
/// Prepara la base de datos aplicando las migraciones pendientes.
/// </summary>
public interface IInicializadorBaseDatos
{
    Task InicializarAsync(CancellationToken cancelacion = default);
}
