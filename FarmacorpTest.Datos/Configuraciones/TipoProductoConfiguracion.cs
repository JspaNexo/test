using FarmacorpTest.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla TiposProducto (módulo Express).
/// </summary>
public class TipoProductoConfiguracion : IEntityTypeConfiguration<TipoProducto>
{
    public void Configure(EntityTypeBuilder<TipoProducto> builder)
    {
        builder.ToTable("TiposProducto");

        builder.HasKey(tipo => tipo.Id);
        builder.Property(tipo => tipo.Id)
            .HasColumnName("IdTipoProducto");

        builder.Property(tipo => tipo.Descripcion)
            .IsRequired()
            .HasMaxLength(LongitudesMaximas.DESCRIPCION);

        builder.HasData(
            new TipoProducto { Id = 1, Descripcion = "Medicamento" },
            new TipoProducto { Id = 2, Descripcion = "Suplemento" },
            new TipoProducto { Id = 3, Descripcion = "Cuidado personal" });
    }
}
