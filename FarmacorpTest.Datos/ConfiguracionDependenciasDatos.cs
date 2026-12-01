using FarmacorpTest.Datos.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FarmacorpTest.Datos;

/// <summary>
/// Registro de dependencias (IoC) de la capa de datos.
/// </summary>
public static class ConfiguracionDependenciasDatos
{
    public static IServiceCollection AgregarCapaDatos(this IServiceCollection servicios, string cadenaConexion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cadenaConexion);

        servicios.AddDbContext<FarmacorpContexto>(opciones =>
            opciones.UseSqlServer(cadenaConexion, sqlServer =>
                sqlServer.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));

        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        servicios.AddScoped<IInicializadorBaseDatos, InicializadorBaseDatos>();

        return servicios;
    }
}
