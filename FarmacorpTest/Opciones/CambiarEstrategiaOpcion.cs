using FarmacorpTest.Menu;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;

namespace FarmacorpTest.Opciones;

/// <summary>
/// Estrategia GanaMax: permite activarla y volver al negocio Base en cualquier momento.
/// </summary>
public class CambiarEstrategiaOpcion : IOpcionMenu
{
    private const int PRIMERA_OPCION = 1;

    private readonly IContextoEstrategia _contextoEstrategia;
    private readonly LectorConsola _lector;
    private readonly EscritorConsola _escritor;

    public CambiarEstrategiaOpcion(IContextoEstrategia contextoEstrategia, LectorConsola lector, EscritorConsola escritor)
    {
        _contextoEstrategia = contextoEstrategia;
        _lector = lector;
        _escritor = escritor;
    }

    public string Titulo => Textos.OpcionCambiarEstrategia;

    public Task EjecutarAsync(CancellationToken cancelacion)
    {
        _escritor.MostrarTitulo(Titulo);
        _escritor.MostrarLinea(Textos.EstrategiaActual, _contextoEstrategia.ReglasVigentes.Estrategia);

        IReadOnlyList<IReglasNegocio> estrategias = _contextoEstrategia.ReglasDisponibles;
        for (int indice = 0; indice < estrategias.Count; indice++)
        {
            _escritor.MostrarLinea(Textos.FormatoOpcionEstrategia, indice + PRIMERA_OPCION, estrategias[indice].Estrategia, estrategias[indice].Descripcion);
        }

        int seleccion = _lector.LeerEntero(Textos.SeleccioneEstrategia, PRIMERA_OPCION, estrategias.Count);
        TiposEstrategia nuevaEstrategia = estrategias[seleccion - PRIMERA_OPCION].Estrategia;

        _contextoEstrategia.CambiarEstrategia(nuevaEstrategia);
        _escritor.MostrarExito(string.Format(Textos.EstrategiaCambiada, nuevaEstrategia));

        return Task.CompletedTask;
    }
}
