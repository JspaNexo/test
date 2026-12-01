using FarmacorpTest.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla ErpProductos (módulo ERP).
/// </summary>
public class ErpProductoConfiguracion : IEntityTypeConfiguration<ErpProducto>
{
    public void Configure(EntityTypeBuilder<ErpProducto> builder)
    {
        builder.ToTable("ErpProductos");

        builder.HasKey(erp => erp.IdProducto);
        builder.Property(erp => erp.IdProducto)
            .ValueGeneratedNever();

        builder.Property(erp => erp.Costo)
            .IsRequired();

        builder.Property(erp => erp.UniqueCodigo)
            .IsRequired();
        builder.HasIndex(erp => erp.UniqueCodigo)
            .IsUnique();

        builder.Property(erp => erp.FechaRegistro)
            .IsRequired();

        // El stock actúa como token de concurrencia para que dos ventas simultáneas
        // no descuenten el mismo inventario (Regla de Negocio 5).
        builder.Property(erp => erp.Stock)
            .IsRequired()
            .IsConcurrencyToken();

        builder.HasOne(erp => erp.Producto)
            .WithOne(producto => producto.ErpProducto)
            .HasForeignKey<ErpProducto>(erp => erp.IdProducto)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
