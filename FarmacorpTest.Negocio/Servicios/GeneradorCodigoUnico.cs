using FarmacorpTest.Negocio.Interfaces;

namespace FarmacorpTest.Negocio.Servicios;

/// <summary>
/// Genera identificadores únicos ordenados por tiempo (GUID versión 7),
/// lo que mantiene eficientes los índices únicos de SQL Server.
/// </summary>
public class GeneradorCodigoUnico : IGeneradorCodigoUnico
{
    public Guid Generar()
    {
        return Guid.CreateVersion7();
    }
}
