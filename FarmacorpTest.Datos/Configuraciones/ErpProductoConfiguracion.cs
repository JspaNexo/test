using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla ErpProductos (módulo ERP).
/// </summary>
public class ErpProductoConfiguracion : EntityTypeConfiguration<ErpProducto>
{
    public ErpProductoConfiguracion()
    {
        ToTable("ErpProductos");

        HasKey(erp => erp.IdProducto);
        Property(erp => erp.IdProducto)
            .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

        Property(erp => erp.Costo)
            .IsRequired();

        Property(erp => erp.UniqueCodigo)
            .IsRequired();
        HasIndex(erp => erp.UniqueCodigo)
            .IsUnique();

        Property(erp => erp.FechaRegistro)
            .IsRequired();

        // El stock actúa como token de concurrencia para que dos ventas simultáneas
        // no descuenten el mismo inventario (Regla de Negocio 5).
        Property(erp => erp.Stock)
            .IsRequired()
            .IsConcurrencyToken();

        // Relación uno a uno: ErpProductos comparte la llave primaria con ExpProductos.
        HasRequired(erp => erp.Producto!)
            .WithOptional(producto => producto.ErpProducto!)
            .WillCascadeOnDelete(false);
    }
}
