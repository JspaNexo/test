using System.Data.Entity.Migrations;

namespace FarmacorpTest.Datos.Migraciones;

/// <summary>
/// Configuración de las migraciones Code First de Entity Framework 6.
/// Después de aplicar las migraciones carga los datos iniciales si la base está vacía.
/// </summary>
public sealed class ConfiguracionMigraciones : DbMigrationsConfiguration<FarmacorpContexto>
{
    public ConfiguracionMigraciones()
    {
        AutomaticMigrationsEnabled = false;
        MigrationsDirectory = "Migraciones";
        MigrationsNamespace = typeof(ConfiguracionMigraciones).Namespace;
        ContextKey = typeof(FarmacorpContexto).FullName;
    }

    protected override void Seed(FarmacorpContexto context)
    {
        DatosIniciales.Cargar(context);
    }
}
