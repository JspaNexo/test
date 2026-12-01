using FarmacorpTest.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla ProductosCategorias (módulo Express).
/// </summary>
public class ProductoCategoriaConfiguracion : IEntityTypeConfiguration<ProductoCategoria>
{
    public void Configure(EntityTypeBuilder<ProductoCategoria> builder)
    {
        builder.ToTable("ProductosCategorias");

        builder.HasKey(detalle => detalle.Id);
        builder.Property(detalle => detalle.Id)
            .HasColumnName("IdDetalle");

        builder.Property(detalle => detalle.FechaCreacion)
            .IsRequired();

        builder.HasIndex(detalle => new { detalle.IdProducto, detalle.IdCategoria })
            .IsUnique();

        builder.HasOne(detalle => detalle.Producto)
            .WithMany(producto => producto.ProductosCategorias)
            .HasForeignKey(detalle => detalle.IdProducto)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(detalle => detalle.Categoria)
            .WithMany(categoria => categoria.ProductosCategorias)
            .HasForeignKey(detalle => detalle.IdCategoria)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
