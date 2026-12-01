using FarmacorpTest.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla ExpProductos (módulo Express).
/// </summary>
public class ExpProductoConfiguracion : IEntityTypeConfiguration<ExpProducto>
{
    public void Configure(EntityTypeBuilder<ExpProducto> builder)
    {
        builder.ToTable("ExpProductos");

        builder.HasKey(producto => producto.Id);
        builder.Property(producto => producto.Id)
            .HasColumnName("IdProducto");

        builder.Property(producto => producto.Nombre)
            .IsRequired()
            .HasMaxLength(LongitudesMaximas.NOMBRE_PRODUCTO);

        builder.Property(producto => producto.Precio)
            .IsRequired();

        builder.Property(producto => producto.EsActivo)
            .HasColumnName("Activo")
            .IsRequired();

        builder.Property(producto => producto.FechaVencimiento)
            .IsRequired();

        builder.Property(producto => producto.Observaciones)
            .HasMaxLength(LongitudesMaximas.OBSERVACIONES);

        builder.HasOne(producto => producto.TipoProducto)
            .WithMany(tipo => tipo.Productos)
            .HasForeignKey(producto => producto.IdTipoProducto)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
