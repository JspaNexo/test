using FarmacorpTest.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla CodigosBarras (módulo ERP).
/// </summary>
public class CodigoBarraConfiguracion : IEntityTypeConfiguration<CodigoBarra>
{
    public void Configure(EntityTypeBuilder<CodigoBarra> builder)
    {
        builder.ToTable("CodigosBarras");

        builder.HasKey(codigo => codigo.Id);
        builder.Property(codigo => codigo.Id)
            .HasColumnName("IdCodigoBarra");

        builder.Property(codigo => codigo.UniqueCodigo)
            .IsRequired();
        builder.HasIndex(codigo => codigo.UniqueCodigo)
            .IsUnique();

        builder.Property(codigo => codigo.EsActivo)
            .HasColumnName("Activo")
            .IsRequired();

        builder.HasOne(codigo => codigo.Producto)
            .WithMany(producto => producto.CodigosBarras)
            .HasForeignKey(codigo => codigo.IdProducto)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
