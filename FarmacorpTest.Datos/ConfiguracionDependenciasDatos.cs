using FarmacorpTest.Datos.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace FarmacorpTest.Datos;

/// <summary>
/// Registro de dependencias (IoC) de la capa de datos.
/// </summary>
public static class ConfiguracionDependenciasDatos
{
    public static IServiceCollection AgregarCapaDatos(this IServiceCollection servicios, string cadenaConexion)
    {
        if (string.IsNullOrWhiteSpace(cadenaConexion))
        {
            throw new ArgumentNullException(nameof(cadenaConexion));
        }

        servicios.AddScoped(_ => new FarmacorpContexto(cadenaConexion));
        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        servicios.AddScoped<IInicializadorBaseDatos, InicializadorBaseDatos>();

        return servicios;
    }
}
