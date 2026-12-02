using FarmacorpTest.Entidades;

namespace FarmacorpTest.Datos;

/// <summary>
/// Tipos de producto y categorías iniciales del sistema. Es la única fuente de estos datos:
/// la usan tanto la semilla de las migraciones como las pruebas.
/// </summary>
/// <remarks>
/// Las filas se guardan una a una y en orden para que la identidad de SQL Server asigne
/// los mismos Id que usaba la semilla original (tipos 1 a 3, categorías 1 a 6).
/// </remarks>
public static class DatosIniciales
{
    public static void Cargar(FarmacorpContexto contexto)
    {
        if (contexto.TiposProducto.Any())
        {
            return;
        }

        foreach (string descripcion in new[] { "Medicamento", "Suplemento", "Cuidado personal" })
        {
            contexto.TiposProducto.Add(new TipoProducto { Descripcion = descripcion });
            contexto.SaveChanges();
        }

        Categoria medicamentos = AgregarCategoria(contexto, "Medicamentos", padre: null);
        AgregarCategoria(contexto, "Analgésicos", medicamentos);
        AgregarCategoria(contexto, "Antibióticos", medicamentos);
        AgregarCategoria(contexto, "Vitaminas", padre: null);
        Categoria higiene = AgregarCategoria(contexto, "Higiene personal", padre: null);
        AgregarCategoria(contexto, "Dermocosmética", higiene);
    }

    private static Categoria AgregarCategoria(FarmacorpContexto contexto, string descripcion, Categoria? padre)
    {
        var categoria = new Categoria { Descripcion = descripcion, EsActiva = true, Padre = padre };
        contexto.Categorias.Add(categoria);
        contexto.SaveChanges();

        return categoria;
    }
}
