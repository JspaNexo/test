using System.Data.Entity.ModelConfiguration;
using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla Categorias (módulo Express). Los datos iniciales están en <see cref="DatosIniciales"/>.
/// </summary>
public class CategoriaConfiguracion : EntityTypeConfiguration<Categoria>
{
    public CategoriaConfiguracion()
    {
        ToTable("Categorias");

        HasKey(categoria => categoria.Id);
        Property(categoria => categoria.Id)
            .HasColumnName("IdCategoria");

        Property(categoria => categoria.Descripcion)
            .IsRequired()
            .HasMaxLength(LongitudesMaximas.DESCRIPCION);

        Property(categoria => categoria.EsActiva)
            .HasColumnName("Activo")
            .IsRequired();

        Property(categoria => categoria.IdPadre)
            .HasColumnName("IdCategoriaPadre");

        HasOptional(categoria => categoria.Padre!)
            .WithMany(padre => padre.Subcategorias)
            .HasForeignKey(categoria => categoria.IdPadre)
            .WillCascadeOnDelete(false);
    }
}
