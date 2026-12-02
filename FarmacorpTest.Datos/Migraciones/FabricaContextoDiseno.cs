using System.Data.Entity.Infrastructure;

namespace FarmacorpTest.Datos.Migraciones;

/// <summary>
/// Crea el contexto en tiempo de diseño para las herramientas de migraciones de Entity Framework 6
/// (ef6.exe, Add-Migration). La aplicación nunca la usa.
/// </summary>
public sealed class FabricaContextoDiseno : IDbContextFactory<FarmacorpContexto>
{
    private static readonly string _cadenaConexionDiseno =
        @"Server=(localdb)\MSSQLLocalDB;Database=FarmacorpTestNetFx;Trusted_Connection=True;TrustServerCertificate=True";

    public FarmacorpContexto Create()
    {
        return new FarmacorpContexto(_cadenaConexionDiseno);
    }
}
