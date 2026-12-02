using System.Data.Entity.ModelConfiguration;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla ExpProductos (módulo Express).
/// </summary>
public class ExpProductoConfiguracion : EntityTypeConfiguration<ExpProducto>
{
    public ExpProductoConfiguracion()
    {
        ToTable("ExpProductos");

        HasKey(producto => producto.Id);
        Property(producto => producto.Id)
            .HasColumnName("IdProducto");

        Property(producto => producto.Nombre)
            .IsRequired()
            .HasMaxLength(LongitudesMaximas.NOMBRE_PRODUCTO);

        Property(producto => producto.Precio)
            .IsRequired();

        Property(producto => producto.EsActivo)
            .HasColumnName("Activo")
            .IsRequired();

        // Solo fecha, sin hora (equivale al DateOnly de la versión .NET 10).
        Property(producto => producto.FechaVencimiento)
            .HasColumnType("date")
            .IsRequired();

        Property(producto => producto.Observaciones)
            .HasMaxLength(LongitudesMaximas.OBSERVACIONES);

        HasRequired(producto => producto.TipoProducto!)
            .WithMany(tipo => tipo.Productos)
            .HasForeignKey(producto => producto.IdTipoProducto)
            .WillCascadeOnDelete(false);
    }
}
