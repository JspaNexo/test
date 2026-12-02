using FarmacorpTest.Datos;
using FarmacorpTest.Negocio.Estrategias;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Negocio.Servicios;

namespace FarmacorpTest.Pruebas.Utilidades;

/// <summary>
/// Arma los servicios de negocio sobre una base en memoria (Effort) aislada por prueba,
/// con los tipos de producto y categorías iniciales (<see cref="DatosIniciales"/>).
/// </summary>
public sealed class EscenarioPruebas : IDisposable
{
    public const int ID_TIPO_MEDICAMENTO = 1;
    public const int ID_CATEGORIA_MEDICAMENTOS = 1;
    public const int ID_CATEGORIA_ANALGESICOS = 2;
    private const int DIAS_HASTA_VENCIMIENTO = 365;

    public EscenarioPruebas(IReglasNegocio reglasNegocio)
    {
        Contexto = new FarmacorpContexto(Effort.DbConnectionFactory.CreateTransient(), contextoEsDuenoConexion: true);
        Contexto.Database.CreateIfNotExists();
        DatosIniciales.Cargar(Contexto);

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
            FechaVencimiento = DateTime.Today.AddDays(DIAS_HASTA_VENCIMIENTO),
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
