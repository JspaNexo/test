using System.Data.Common;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos;

/// <summary>
/// Contexto de Entity Framework 6 (Code First) del sistema POS Express.
/// Las configuraciones de cada tabla se definen con Fluent API en la carpeta Configuraciones.
/// </summary>
[DbConfigurationType(typeof(ConfiguracionEntityFramework))]
public class FarmacorpContexto : DbContext
{
    private const byte PRECISION_MONEDA = 18;
    private const byte ESCALA_MONEDA = 2;
    private static readonly string _tipoColumnaFechaHora = "datetime2";

    static FarmacorpContexto()
    {
        // La base se prepara de forma explícita (InicializadorBaseDatos o las pruebas),
        // nunca de forma implícita al primer uso del contexto.
        Database.SetInitializer<FarmacorpContexto>(null);
    }

    public FarmacorpContexto(string cadenaConexion)
        : base(cadenaConexion)
    {
    }

    public FarmacorpContexto(DbConnection conexion, bool contextoEsDuenoConexion)
        : base(conexion, contextoEsDuenoConexion)
    {
    }

    public DbSet<TipoProducto> TiposProducto => Set<TipoProducto>();

    public DbSet<ExpProducto> ExpProductos => Set<ExpProducto>();

    public DbSet<ErpProducto> ErpProductos => Set<ErpProducto>();

    public DbSet<Categoria> Categorias => Set<Categoria>();

    public DbSet<ProductoCategoria> ProductosCategorias => Set<ProductoCategoria>();

    public DbSet<CodigoBarra> CodigosBarras => Set<CodigoBarra>();

    public DbSet<VentaExpress> VentasExpress => Set<VentaExpress>();

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        // Las tablas se nombran de forma explícita y ninguna relación elimina en cascada.
        modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

        modelBuilder.Properties<decimal>().Configure(propiedad => propiedad.HasPrecision(PRECISION_MONEDA, ESCALA_MONEDA));
        modelBuilder.Properties<DateTime>().Configure(propiedad => propiedad.HasColumnType(_tipoColumnaFechaHora));

        modelBuilder.Configurations.AddFromAssembly(typeof(FarmacorpContexto).Assembly);
    }
}
