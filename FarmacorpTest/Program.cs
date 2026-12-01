using System.Text;
using FarmacorpTest.Datos;
using FarmacorpTest.Datos.Interfaces;
using FarmacorpTest.Menu;
using FarmacorpTest.Negocio;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FarmacorpTest;

/// <summary>
/// Punto de entrada de la capa de presentación (consola) del sistema Farmacorp POS Express.
/// Actúa como raíz de composición: registra las dependencias de todas las capas.
/// </summary>
public static class Program
{
    private const int CODIGO_SALIDA_EXITO = 0;
    private const int CODIGO_SALIDA_ERROR = 1;

    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        HostApplicationBuilder constructor = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory
        });

        string cadenaConexion = constructor.Configuration.GetConnectionString(ClavesConfiguracion.CadenaConexion) ?? string.Empty;
        TiposEstrategia estrategiaInicial = constructor.Configuration.GetValue(ClavesConfiguracion.Estrategia, TiposEstrategia.Base);

        constructor.Services
            .AgregarCapaDatos(cadenaConexion)
            .AgregarCapaNegocio(estrategiaInicial)
            .AgregarCapaPresentacion();

        using IHost aplicacion = constructor.Build();

        try
        {
            await InicializarBaseDatosAsync(aplicacion.Services);
            await aplicacion.Services.GetRequiredService<MenuPrincipal>().EjecutarAsync(CancellationToken.None);
            return CODIGO_SALIDA_EXITO;
        }
        catch (EntradaFinalizadaException)
        {
            return CODIGO_SALIDA_EXITO;
        }
        catch (Exception excepcion)
        {
            Console.Error.WriteLine(string.Format(Textos.ErrorFatal, excepcion.GetBaseException().Message));
            return CODIGO_SALIDA_ERROR;
        }
    }

    private static async Task InicializarBaseDatosAsync(IServiceProvider servicios)
    {
        using IServiceScope ambito = servicios.CreateScope();
        IInicializadorBaseDatos inicializador = ambito.ServiceProvider.GetRequiredService<IInicializadorBaseDatos>();
        await inicializador.InicializarAsync();
    }
}
