using System.Data.Entity.ModelConfiguration;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla VentaExpress (módulo Express).
/// </summary>
public class VentaExpressConfiguracion : EntityTypeConfiguration<VentaExpress>
{
    public VentaExpressConfiguracion()
    {
        ToTable("VentaExpress");

        HasKey(venta => venta.Id);

        Property(venta => venta.Fecha)
            .IsRequired();

        Property(venta => venta.Cliente)
            .HasMaxLength(LongitudesMaximas.CLIENTE);

        Property(venta => venta.Producto)
            .IsRequired()
            .HasMaxLength(LongitudesMaximas.NOMBRE_PRODUCTO);

        Property(venta => venta.Cantidad)
            .IsRequired();

        Property(venta => venta.Precio)
            .IsRequired();

        Property(venta => venta.Total)
            .IsRequired();

        // Entity Framework 6 necesita una propiedad de navegación para declarar la llave foránea.
        HasRequired(venta => venta.ExpProducto!)
            .WithMany()
            .HasForeignKey(venta => venta.IdProducto)
            .WillCascadeOnDelete(false);
    }
}
