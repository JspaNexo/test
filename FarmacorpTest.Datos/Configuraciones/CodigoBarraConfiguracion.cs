using System.Data.Entity.ModelConfiguration;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla CodigosBarras (módulo ERP).
/// </summary>
public class CodigoBarraConfiguracion : EntityTypeConfiguration<CodigoBarra>
{
    public CodigoBarraConfiguracion()
    {
        ToTable("CodigosBarras");

        HasKey(codigo => codigo.Id);
        Property(codigo => codigo.Id)
            .HasColumnName("IdCodigoBarra");

        Property(codigo => codigo.UniqueCodigo)
            .IsRequired();
        HasIndex(codigo => codigo.UniqueCodigo)
            .IsUnique();

        Property(codigo => codigo.EsActivo)
            .HasColumnName("Activo")
            .IsRequired();

        HasRequired(codigo => codigo.Producto!)
            .WithMany(producto => producto.CodigosBarras)
            .HasForeignKey(codigo => codigo.IdProducto)
            .WillCascadeOnDelete(false);
    }
}
