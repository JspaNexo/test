using FarmacorpTest.Datos;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Negocio.Servicios;
using Microsoft.EntityFrameworkCore;

namespace FarmacorpTest.Pruebas.Utilidades;

/// <summary>
/// Arma los servicios de negocio sobre una base en memoria aislada por prueba,
/// con los tipos de producto y categorías iniciales (HasData).
/// </summary>
public sealed class EscenarioPruebas : IDisposable
{
    public const int ID_TIPO_MEDICAMENTO = 1;
    public const int ID_CATEGORIA_MEDICAMENTOS = 1;
    public const int ID_CATEGORIA_ANALGESICOS = 2;
    private const int DIAS_HASTA_VENCIMIENTO = 365;

    public EscenarioPruebas(IReglasNegocio reglasNegocio)
    {
        DbContextOptions<FarmacorpContexto> opciones = new DbContextOptionsBuilder<FarmacorpContexto>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Contexto = new FarmacorpContexto(opciones);
        Contexto.Database.EnsureCreated();

        var unidadDeTrabajo = new UnidadDeTrabajo(Contexto);
        var generadorCodigo = new GeneradorCodigoUnico();

        Productos = new ProductoServicio(unidadDeTrabajo, reglasNegocio, generadorCodigo, TimeProvider.System);
        Categorias = new CategoriaServicio(unidadDeTrabajo, reglasNegocio, TimeProvider.System);
        CodigosBarras = new CodigoBarraServicio(unidadDeTrabajo, generadorCodigo);
        Ventas = new VentaServicio(unidadDeTrabajo, reglasNegocio, TimeProvider.System);
    }

    public FarmacorpContexto Contexto { get; }

    public ProductoServicio Productos { get; }

    public CategoriaServicio Categorias { get; }

    public CodigoBarraServicio CodigosBarras { get; }

    public VentaServicio Ventas { get; }

    public static RegistroProductoErp CrearRegistroProducto(decimal costo, int stock)
    {
        return new RegistroProductoErp
        {
            Nombre = "Producto de prueba",
            Costo = costo,
            Stock = stock,
            FechaVencimiento = DateOnly.FromDateTime(DateTime.Today.AddDays(DIAS_HASTA_VENCIMIENTO)),
            IdTipoProducto = ID_TIPO_MEDICAMENTO
        };
    }

    public async Task<ProductoRegistrado> RegistrarProductoAsync(decimal costo, int stock, params int[] idsCategorias)
    {
        ProductoRegistrado producto = await Productos.RegistrarProductoErpAsync(CrearRegistroProducto(costo, stock));

        foreach (int idCategoria in idsCategorias)
        {
            await Categorias.AsignarCategoriaAsync(producto.IdProducto, idCategoria);
        }

        return producto;
    }

    public void Dispose()
    {
        Contexto.Dispose();
    }
}
