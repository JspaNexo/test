namespace FarmacorpTest.Menu;

/// <summary>
/// Opción del menú principal de la consola.
/// </summary>
public interface IOpcionMenu
{
    string Titulo { get; }

    Task EjecutarAsync(CancellationToken cancelacion);
}
