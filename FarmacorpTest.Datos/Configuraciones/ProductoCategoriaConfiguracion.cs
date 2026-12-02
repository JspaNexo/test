using System.Data.Entity.ModelConfiguration;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla ProductosCategorias (módulo Express).
/// </summary>
public class ProductoCategoriaConfiguracion : EntityTypeConfiguration<ProductoCategoria>
{
    public ProductoCategoriaConfiguracion()
    {
        ToTable("ProductosCategorias");

        HasKey(detalle => detalle.Id);
        Property(detalle => detalle.Id)
            .HasColumnName("IdDetalle");

        Property(detalle => detalle.FechaCreacion)
            .IsRequired();

        HasIndex(detalle => new { detalle.IdProducto, detalle.IdCategoria })
            .IsUnique();

        HasRequired(detalle => detalle.Producto!)
            .WithMany(producto => producto.ProductosCategorias)
            .HasForeignKey(detalle => detalle.IdProducto)
            .WillCascadeOnDelete(false);

        HasRequired(detalle => detalle.Categoria!)
            .WithMany(categoria => categoria.ProductosCategorias)
            .HasForeignKey(detalle => detalle.IdCategoria)
            .WillCascadeOnDelete(false);
    }
}
