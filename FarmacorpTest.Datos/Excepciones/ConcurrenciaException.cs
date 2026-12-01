namespace FarmacorpTest.Datos.Excepciones;

/// <summary>
/// Indica que otro proceso modificó los datos mientras se confirmaban los cambios.
/// Aísla a las capas superiores de las excepciones propias de Entity Framework.
/// </summary>
public class ConcurrenciaException : Exception
{
    public ConcurrenciaException(Exception excepcionInterna)
        : base(excepcionInterna.Message, excepcionInterna)
    {
    }
}
