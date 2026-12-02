namespace FarmacorpTest.Negocio.Estrategias;

/// <summary>
/// Contexto del patrón Strategy: resuelve las reglas de la estrategia vigente.
/// </summary>
public class ContextoEstrategia : IContextoEstrategia
{
    private readonly IReadOnlyDictionary<TiposEstrategia, IReglasNegocio> _reglasPorEstrategia;
    private IReglasNegocio _reglasVigentes;

    public ContextoEstrategia(TiposEstrategia estrategiaInicial, IEnumerable<IReglasNegocio> reglasDisponibles)
    {
        if (reglasDisponibles is null)
        {
            throw new ArgumentNullException(nameof(reglasDisponibles));
        }

        _reglasPorEstrategia = reglasDisponibles.ToDictionary(reglas => reglas.Estrategia);
        _reglasVigentes = ObtenerReglas(estrategiaInicial);
    }

    public IReglasNegocio ReglasVigentes => _reglasVigentes;

    public IReadOnlyList<IReglasNegocio> ReglasDisponibles => _reglasPorEstrategia.Values.ToList();

    public void CambiarEstrategia(TiposEstrategia estrategia)
    {
        _reglasVigentes = ObtenerReglas(estrategia);
    }

    private IReglasNegocio ObtenerReglas(TiposEstrategia estrategia)
    {
        if (!_reglasPorEstrategia.TryGetValue(estrategia, out IReglasNegocio? reglas))
        {
            throw new ArgumentOutOfRangeException(nameof(estrategia), estrategia, null);
        }

        return reglas;
    }
}
