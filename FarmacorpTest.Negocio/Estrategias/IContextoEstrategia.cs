namespace FarmacorpTest.Negocio.Estrategias;

/// <summary>
/// Mantiene la estrategia de negocio vigente y permite cambiarla (por ejemplo,
/// activar GanaMax durante la campaña y volver a Base en cualquier momento).
/// </summary>
public interface IContextoEstrategia
{
    IReglasNegocio ReglasVigentes { get; }

    IReadOnlyList<IReglasNegocio> ReglasDisponibles { get; }

    void CambiarEstrategia(TiposEstrategia estrategia);
}
