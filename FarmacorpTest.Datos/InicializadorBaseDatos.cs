using FarmacorpTest.Datos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FarmacorpTest.Datos;

/// <summary>
/// Aplica las migraciones Code First pendientes sobre SQL Server Express LocalDB.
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
        return _contexto.Database.MigrateAsync(cancelacion);
    }
}
