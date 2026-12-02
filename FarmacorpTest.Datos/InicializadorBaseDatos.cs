using System.Data.Entity;
using FarmacorpTest.Datos.Interfaces;
using FarmacorpTest.Datos.Migraciones;

namespace FarmacorpTest.Datos;

/// <summary>
/// Aplica las migraciones Code First pendientes sobre SQL Server Express LocalDB
/// y carga los datos iniciales (ver <see cref="ConfiguracionMigraciones"/>).
/// </summary>
public class InicializadorBaseDatos : IInicializadorBaseDatos
{
    private readonly FarmacorpContexto _contexto;

    public InicializadorBaseDatos(FarmacorpContexto contexto)
    {
        _contexto = contexto;
    }

    public Task InicializarAsync(CancellationToken cancelacion = default)
    {
        // Entity Framework 6 no ofrece una versión asíncrona de las migraciones.
        cancelacion.ThrowIfCancellationRequested();

        var migrador = new MigrateDatabaseToLatestVersion<FarmacorpContexto, ConfiguracionMigraciones>(useSuppliedContext: true);
        migrador.InitializeDatabase(_contexto);

        return Task.CompletedTask;
    }
}
