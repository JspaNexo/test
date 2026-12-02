using System.Data.Entity.ModelConfiguration;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla TiposProducto (módulo Express). Los datos iniciales están en <see cref="DatosIniciales"/>.
/// </summary>
public class TipoProductoConfiguracion : EntityTypeConfiguration<TipoProducto>
{
    public TipoProductoConfiguracion()
    {
        ToTable("TiposProducto");

        HasKey(tipo => tipo.Id);
        Property(tipo => tipo.Id)
            .HasColumnName("IdTipoProducto");

        Property(tipo => tipo.Descripcion)
            .IsRequired()
            .HasMaxLength(LongitudesMaximas.DESCRIPCION);
    }
}
