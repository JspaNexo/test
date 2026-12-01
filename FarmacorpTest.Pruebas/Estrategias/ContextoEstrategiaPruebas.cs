using FarmacorpTest.Negocio.Estrategias;

namespace FarmacorpTest.Pruebas.Estrategias;

public class ContextoEstrategiaPruebas
{
    private static ContextoEstrategia CrearContexto(TiposEstrategia estrategiaInicial)
    {
        return new ContextoEstrategia(estrategiaInicial, [new ReglasNegocioBase(), new ReglasNegocioGanaMax()]);
    }

    [Fact]
    public void Constructor_UsaLaEstrategiaInicialConfigurada()
    {
        ContextoEstrategia contexto = CrearContexto(TiposEstrategia.GanaMax);

        Assert.Equal(TiposEstrategia.GanaMax, contexto.ReglasVigentes.Estrategia);
    }

    [Fact]
    public void CambiarEstrategia_PermiteActivarGanaMaxYVolverABase()
    {
        ContextoEstrategia contexto = CrearContexto(TiposEstrategia.Base);

        contexto.CambiarEstrategia(TiposEstrategia.GanaMax);
        Assert.IsType<ReglasNegocioGanaMax>(contexto.ReglasVigentes);

        contexto.CambiarEstrategia(TiposEstrategia.Base);
        Assert.IsType<ReglasNegocioBase>(contexto.ReglasVigentes);
    }

    [Fact]
    public void CambiarEstrategia_EstrategiaNoRegistrada_LanzaExcepcion()
    {
        ContextoEstrategia contexto = CrearContexto(TiposEstrategia.Base);

        Assert.Throws<ArgumentOutOfRangeException>(() => contexto.CambiarEstrategia((TiposEstrategia)99));
    }
}
