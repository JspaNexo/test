using System.Data.Entity;
using System.Data.Entity.SqlServer;

namespace FarmacorpTest.Datos;

/// <summary>
/// Configuración de Entity Framework 6 por código: registra el proveedor de SQL Server
/// para no depender de la sección entityFramework del archivo .config.
/// </summary>
public class ConfiguracionEntityFramework : DbConfiguration
{
    public ConfiguracionEntityFramework()
    {
        SetProviderServices(SqlProviderServices.ProviderInvariantName, SqlProviderServices.Instance);
    }
}
