using System.Security.Cryptography;
using FarmacorpTest.Negocio.Interfaces;

namespace FarmacorpTest.Negocio.Servicios;

/// <summary>
/// Genera identificadores únicos ordenados por tiempo (GUID versión 7, RFC 9562),
/// lo que mantiene eficientes los índices únicos de SQL Server.
/// </summary>
/// <remarks>
/// .NET Framework no incluye Guid.CreateVersion7, por lo que se arma aquí:
/// 48 bits con los milisegundos Unix, la versión (7), la variante (RFC) y el resto aleatorio.
/// </remarks>
public class GeneradorCodigoUnico : IGeneradorCodigoUnico
{
    private const int LONGITUD_GUID = 16;
    private const int BYTES_MARCA_TIEMPO = 6;
    private const int BITS_POR_BYTE = 8;
    private const int INDICE_VERSION = 6;
    private const int INDICE_VARIANTE = 8;
    private const byte MASCARA_VERSION = 0x0F;
    private const byte VERSION_7 = 0x70;
    private const byte MASCARA_VARIANTE = 0x3F;
    private const byte VARIANTE_RFC = 0x80;
    private const byte MASCARA_BYTE = 0xFF;

    private static readonly RandomNumberGenerator _aleatorio = RandomNumberGenerator.Create();

    public Guid Generar()
    {
        var bytes = new byte[LONGITUD_GUID];
        _aleatorio.GetBytes(bytes);

        long milisegundosUnix = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        for (int indice = 0; indice < BYTES_MARCA_TIEMPO; indice++)
        {
            int desplazamiento = (BYTES_MARCA_TIEMPO - 1 - indice) * BITS_POR_BYTE;
            bytes[indice] = (byte)((milisegundosUnix >> desplazamiento) & MASCARA_BYTE);
        }

        bytes[INDICE_VERSION] = (byte)((bytes[INDICE_VERSION] & MASCARA_VERSION) | VERSION_7);
        bytes[INDICE_VARIANTE] = (byte)((bytes[INDICE_VARIANTE] & MASCARA_VARIANTE) | VARIANTE_RFC);

        return CrearDesdeBigEndian(bytes);
    }

    /// <summary>
    /// El constructor Guid(byte[]) lee los tres primeros campos en little-endian;
    /// se arman a mano para que el texto del GUID empiece por la marca de tiempo.
    /// </summary>
    private static Guid CrearDesdeBigEndian(byte[] bytes)
    {
        int parte1 = (bytes[0] << 24) | (bytes[1] << 16) | (bytes[2] << 8) | bytes[3];
        short parte2 = (short)((bytes[4] << 8) | bytes[5]);
        short parte3 = (short)((bytes[6] << 8) | bytes[7]);

        return new Guid(parte1, parte2, parte3, bytes[8], bytes[9], bytes[10], bytes[11], bytes[12], bytes[13], bytes[14], bytes[15]);
    }
}
