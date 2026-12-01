using FarmacorpTest.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla VentaExpress (módulo Express).
/// </summary>
public class VentaExpressConfiguracion : IEntityTypeConfiguration<VentaExpress>
{
    public void Configure(EntityTypeBuilder<VentaExpress> builder)
    {
        builder.ToTable("VentaExpress");

        builder.HasKey(venta => venta.Id);

        builder.Property(venta => venta.Fecha)
            .IsRequired();

        builder.Property(venta => venta.Cliente)
            .HasMaxLength(LongitudesMaximas.CLIENTE);

        builder.Property(venta => venta.Producto)
            .IsRequired()
            .HasMaxLength(LongitudesMaximas.NOMBRE_PRODUCTO);

        builder.Property(venta => venta.Cantidad)
            .IsRequired();

        builder.Property(venta => venta.Precio)
            .IsRequired();

        builder.Property(venta => venta.Total)
            .IsRequired();

        builder.HasOne<ExpProducto>()
            .WithMany()
            .HasForeignKey(venta => venta.IdProducto)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
