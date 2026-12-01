using FarmacorpTest.Entidades;
using Microsoft.EntityFrameworkCore;

namespace FarmacorpTest.Datos;

/// <summary>
/// Contexto de Entity Framework Core (Code First) del sistema POS Express.
/// Las configuraciones de cada tabla se definen con Fluent API en la carpeta Configuraciones.
/// </summary>
public class FarmacorpContexto : DbContext
{
    private const int PRECISION_MONEDA = 18;
    private const int ESCALA_MONEDA = 2;

    public FarmacorpContexto(DbContextOptions<FarmacorpContexto> opciones)
        : base(opciones)
    {
    }

    public DbSet<TipoProducto> TiposProducto => Set<TipoProducto>();

    public DbSet<ExpProducto> ExpProductos => Set<ExpProducto>();

    public DbSet<ErpProducto> ErpProductos => Set<ErpProducto>();

    public DbSet<Categoria> Categorias => Set<Categoria>();

    public DbSet<ProductoCategoria> ProductosCategorias => Set<ProductoCategoria>();

    public DbSet<CodigoBarra> CodigosBarras => Set<CodigoBarra>();

    public DbSet<VentaExpress> VentasExpress => Set<VentaExpress>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(PRECISION_MONEDA, ESCALA_MONEDA);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FarmacorpContexto).Assembly);
    }
}
