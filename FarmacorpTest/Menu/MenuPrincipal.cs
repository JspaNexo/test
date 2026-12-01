using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace FarmacorpTest.Menu;

/// <summary>
/// Menú principal. Cada operación se ejecuta en su propio ámbito de dependencias,
/// de modo que usa un contexto de datos nuevo y las reglas de la estrategia vigente.
/// </summary>
public class MenuPrincipal
{
    private const int OPCION_SALIR = 0;
    private const int PRIMERA_OPCION = 1;

    private readonly IServiceScopeFactory _fabricaAmbitos;
    private readonly IContextoEstrategia _contextoEstrategia;
    private readonly LectorConsola _lector;
    private readonly EscritorConsola _escritor;

    public MenuPrincipal(
        IServiceScopeFactory fabricaAmbitos,
        IContextoEstrategia contextoEstrategia,
        LectorConsola lector,
        EscritorConsola escritor)
    {
        _fabricaAmbitos = fabricaAmbitos;
        _contextoEstrategia = contextoEstrategia;
        _lector = lector;
        _escritor = escritor;
    }

    public async Task EjecutarAsync(CancellationToken cancelacion)
    {
        while (true)
        {
            using IServiceScope ambito = _fabricaAmbitos.CreateScope();
            List<IOpcionMenu> opciones = ambito.ServiceProvider.GetServices<IOpcionMenu>().ToList();

            MostrarMenu(opciones);
            int seleccion = _lector.LeerEntero(Textos.SeleccioneOpcion, OPCION_SALIR, opciones.Count);

            if (seleccion == OPCION_SALIR)
            {
                _escritor.MostrarLinea(Textos.Despedida);
                return;
            }

            await EjecutarOpcionAsync(opciones[seleccion - PRIMERA_OPCION], cancelacion);
        }
    }

    private void MostrarMenu(IReadOnlyList<IOpcionMenu> opciones)
    {
        IReglasNegocio reglasVigentes = _contextoEstrategia.ReglasVigentes;

        _escritor.MostrarTitulo(Textos.TituloSistema);
        _escritor.MostrarAdvertencia(string.Format(Textos.EstrategiaVigente, reglasVigentes.Estrategia, reglasVigentes.Descripcion));

        for (int indice = 0; indice < opciones.Count; indice++)
        {
            _escritor.MostrarLinea(Textos.FormatoElementoLista, indice + PRIMERA_OPCION, opciones[indice].Titulo);
        }

        _escritor.MostrarLinea(Textos.FormatoElementoLista, OPCION_SALIR, Textos.OpcionSalir);
    }

    private async Task EjecutarOpcionAsync(IOpcionMenu opcion, CancellationToken cancelacion)
    {
        try
        {
            await opcion.EjecutarAsync(cancelacion);
        }
        catch (NegocioException excepcion)
        {
            _escritor.MostrarError(excepcion.Message);
        }
        catch (Exception excepcion) when (excepcion is not EntradaFinalizadaException)
        {
            _escritor.MostrarError(string.Format(Textos.ErrorInesperado, excepcion.GetBaseException().Message));
        }
    }
}
