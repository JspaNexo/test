using FarmacorpTest.Recursos;

namespace FarmacorpTest.Utilidades;

/// <summary>
/// Indica que la entrada estándar se cerró (por ejemplo, al redirigir un archivo).
/// </summary>
public class EntradaFinalizadaException : Exception
{
    public EntradaFinalizadaException()
        : base(Textos.EntradaFinalizada)
    {
    }
}
