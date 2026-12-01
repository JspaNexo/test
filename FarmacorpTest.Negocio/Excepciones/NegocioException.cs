namespace FarmacorpTest.Negocio.Excepciones;

/// <summary>
/// Representa el incumplimiento de una regla o validación de negocio.
/// Su mensaje está pensado para mostrarse directamente al usuario.
/// </summary>
public class NegocioException : Exception
{
    public NegocioException(string mensaje)
        : base(mensaje)
    {
    }

    public NegocioException(string mensaje, Exception excepcionInterna)
        : base(mensaje, excepcionInterna)
    {
    }
}
