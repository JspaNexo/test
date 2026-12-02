using System.Globalization;
using FarmacorpTest.Recursos;

namespace FarmacorpTest.Utilidades;

/// <summary>
/// Lee y valida los datos ingresados por el usuario en la consola.
/// </summary>
public class LectorConsola
{
    private const char SEPARADOR_COMA = ',';
    private const char SEPARADOR_PUNTO = '.';

    private static readonly string[] _formatosFecha = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"];

    private readonly EscritorConsola _escritor;

    public LectorConsola(EscritorConsola escritor)
    {
        _escritor = escritor;
    }

    public string LeerTexto(string etiqueta)
    {
        Console.Write(etiqueta);
        return LeerLinea().Trim();
    }

    public string? LeerTextoOpcional(string etiqueta)
    {
        string texto = LeerTexto(etiqueta);
        return string.IsNullOrEmpty(texto) ? null : texto;
    }

    public int LeerEntero(string etiqueta)
    {
        return LeerEntero(etiqueta, int.MinValue, int.MaxValue);
    }

    public int LeerEntero(string etiqueta, int minimo, int maximo)
    {
        while (true)
        {
            string texto = LeerTexto(etiqueta);
            bool esValido = int.TryParse(texto, NumberStyles.Integer, CultureInfo.InvariantCulture, out int valor)
                && valor >= minimo
                && valor <= maximo;

            if (esValido)
            {
                return valor;
            }

            _escritor.MostrarError(Textos.ValorEnteroInvalido);
        }
    }

    public decimal LeerDecimal(string etiqueta)
    {
        while (true)
        {
            // Se acepta tanto la coma como el punto como separador decimal.
            string texto = LeerTexto(etiqueta).Replace(SEPARADOR_COMA, SEPARADOR_PUNTO);
            NumberStyles estilos = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

            if (decimal.TryParse(texto, estilos, CultureInfo.InvariantCulture, out decimal valor))
            {
                return valor;
            }

            _escritor.MostrarError(Textos.ValorDecimalInvalido);
        }
    }

    public DateTime LeerFecha(string etiqueta)
    {
        while (true)
        {
            string texto = LeerTexto(etiqueta);

            if (DateTime.TryParseExact(texto, _formatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
            {
                return fecha;
            }

            _escritor.MostrarError(Textos.FechaInvalida);
        }
    }

    private static string LeerLinea()
    {
        return Console.ReadLine() ?? throw new EntradaFinalizadaException();
    }
}
