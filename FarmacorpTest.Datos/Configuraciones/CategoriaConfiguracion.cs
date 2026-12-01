using FarmacorpTest.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FarmacorpTest.Datos.Configuraciones;

/// <summary>
/// Configuración Fluent API de la tabla Categorias (módulo Express).
/// </summary>
public class CategoriaConfiguracion : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");

        builder.HasKey(categoria => categoria.Id);
        builder.Property(categoria => categoria.Id)
            .HasColumnName("IdCategoria");

        builder.Property(categoria => categoria.Descripcion)
            .IsRequired()
            .HasMaxLength(LongitudesMaximas.DESCRIPCION);

        builder.Property(categoria => categoria.EsActiva)
            .HasColumnName("Activo")
            .IsRequired();

        builder.Property(categoria => categoria.IdPadre)
            .HasColumnName("IdCategoriaPadre");

        builder.HasOne(categoria => categoria.Padre)
            .WithMany(padre => padre.Subcategorias)
            .HasForeignKey(categoria => categoria.IdPadre)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Categoria { Id = 1, Descripcion = "Medicamentos", EsActiva = true },
            new Categoria { Id = 2, Descripcion = "Analgésicos", EsActiva = true, IdPadre = 1 },
            new Categoria { Id = 3, Descripcion = "Antibióticos", EsActiva = true, IdPadre = 1 },
            new Categoria { Id = 4, Descripcion = "Vitaminas", EsActiva = true },
            new Categoria { Id = 5, Descripcion = "Higiene personal", EsActiva = true },
            new Categoria { Id = 6, Descripcion = "Dermocosmética", EsActiva = true, IdPadre = 5 });
    }
}
