using FarmacorpTest.Menu;
using FarmacorpTest.Opciones;
using FarmacorpTest.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace FarmacorpTest;

/// <summary>
/// Registro de dependencias (IoC) de la capa de presentación.
/// El orden de registro de las opciones define su numeración en el menú.
/// </summary>
public static class ConfiguracionDependenciasPresentacion
{
    public static IServiceCollection AgregarCapaPresentacion(this IServiceCollection servicios)
    {
        servicios.AddSingleton<EscritorConsola>();
        servicios.AddSingleton<LectorConsola>();
        servicios.AddSingleton<MenuPrincipal>();

        servicios.AddScoped<IOpcionMenu, RegistrarProductoOpcion>();
        servicios.AddScoped<IOpcionMenu, AsignarCodigoBarraOpcion>();
        servicios.AddScoped<IOpcionMenu, AsignarCategoriaOpcion>();
        servicios.AddScoped<IOpcionMenu, RegistrarVentaOpcion>();
        servicios.AddScoped<IOpcionMenu, ListarProductosOpcion>();
        servicios.AddScoped<IOpcionMenu, ListarVentasOpcion>();
        servicios.AddScoped<IOpcionMenu, CambiarEstrategiaOpcion>();

        return servicios;
    }
}
