using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Servicios;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FarmacorpTest.Negocio;

/// <summary>
/// Registro de dependencias (IoC) de la capa de negocio.
/// </summary>
public static class ConfiguracionDependenciasNegocio
{
    public static IServiceCollection AgregarCapaNegocio(this IServiceCollection servicios, TiposEstrategia estrategiaInicial)
    {
        servicios.TryAddSingleton(TimeProvider.System);
        servicios.AddSingleton<IGeneradorCodigoUnico, GeneradorCodigoUnico>();

        // Patrón Strategy: cada estrategia se registra con su clave y el contexto decide cuál está vigente.
        servicios.AddKeyedSingleton<IReglasNegocio, ReglasNegocioBase>(TiposEstrategia.Base);
        servicios.AddKeyedSingleton<IReglasNegocio, ReglasNegocioGanaMax>(TiposEstrategia.GanaMax);
        servicios.AddSingleton<IContextoEstrategia>(proveedor => CrearContextoEstrategia(proveedor, estrategiaInicial));
        servicios.AddScoped<IReglasNegocio>(proveedor => proveedor.GetRequiredService<IContextoEstrategia>().ReglasVigentes);

        servicios.AddScoped<IProductoServicio, ProductoServicio>();
        servicios.AddScoped<ICodigoBarraServicio, CodigoBarraServicio>();
        servicios.AddScoped<ICategoriaServicio, CategoriaServicio>();
        servicios.AddScoped<IVentaServicio, VentaServicio>();

        return servicios;
    }

    private static ContextoEstrategia CrearContextoEstrategia(IServiceProvider proveedor, TiposEstrategia estrategiaInicial)
    {
        IEnumerable<IReglasNegocio> reglasDisponibles = Enum.GetValues(typeof(TiposEstrategia)).Cast<TiposEstrategia>()
            .Select(estrategia => proveedor.GetRequiredKeyedService<IReglasNegocio>(estrategia));

        return new ContextoEstrategia(estrategiaInicial, reglasDisponibles);
    }
}
