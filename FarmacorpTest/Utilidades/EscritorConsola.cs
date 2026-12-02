using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Recursos;

namespace FarmacorpTest.Utilidades;

/// <summary>
/// Centraliza la escritura en consola: títulos, mensajes con color y tablas.
/// </summary>
public class EscritorConsola
{
    private const char CARACTER_SUBRAYADO = '=';
    private const int ANCHO_NOMBRE_PRODUCTO = 24;
    private const int ANCHO_TIPO_PRODUCTO = 16;
    private const int ANCHO_DESCRIPCION_CATEGORIA = 22;
    private const int ANCHO_CLIENTE = 18;
    private const int ANCHO_PRODUCTO_VENTA = 22;

    public void MostrarTitulo(string titulo)
    {
        Console.WriteLine();
        EscribirConColor(titulo, ConsoleColor.Cyan);
        EscribirConColor(new string(CARACTER_SUBRAYADO, titulo.Length), ConsoleColor.Cyan);
    }

    public void MostrarExito(string mensaje)
    {
        EscribirConColor(mensaje, ConsoleColor.Green);
    }

    public void MostrarError(string mensaje)
    {
        EscribirConColor(mensaje, ConsoleColor.Red);
    }

    public void MostrarAdvertencia(string mensaje)
    {
        EscribirConColor(mensaje, ConsoleColor.Yellow);
    }

    public void MostrarLinea(string texto)
    {
        Console.WriteLine(texto);
    }

    public void MostrarLinea(string formato, params object?[] argumentos)
    {
        Console.WriteLine(string.Format(formato, argumentos));
    }

    public void MostrarProductos(IReadOnlyList<ProductoDetalle> productos)
    {
        MostrarLinea(
            Textos.FormatoFilaProducto,
            Textos.EncabezadoId,
            Textos.EncabezadoNombre,
            Textos.EncabezadoTipo,
            Textos.EncabezadoPrecio,
            Textos.EncabezadoStock,
            Textos.EncabezadoCategorias,
            Textos.EncabezadoCodigosBarras,
            Textos.EncabezadoUniqueCodigo);

        foreach (ProductoDetalle producto in productos)
        {
            MostrarLinea(
                Textos.FormatoFilaProducto,
                producto.Id,
                Recortar(producto.Nombre, ANCHO_NOMBRE_PRODUCTO),
                Recortar(producto.TipoProducto, ANCHO_TIPO_PRODUCTO),
                producto.Precio,
                ValorOGuion(producto.Stock),
                producto.CantidadCategorias,
                producto.CantidadCodigosBarras,
                ValorOGuion(producto.UniqueCodigo));
        }
    }

    public void MostrarCategorias(IReadOnlyList<CategoriaDetalle> categorias)
    {
        MostrarLinea(
            Textos.FormatoFilaCategoria,
            Textos.EncabezadoId,
            Textos.EncabezadoDescripcion,
            Textos.EncabezadoCategoriaPadre,
            Textos.EncabezadoEstado);

        foreach (CategoriaDetalle categoria in categorias)
        {
            MostrarLinea(
                Textos.FormatoFilaCategoria,
                categoria.Id,
                Recortar(categoria.Descripcion, ANCHO_DESCRIPCION_CATEGORIA),
                Recortar(categoria.CategoriaPadre, ANCHO_DESCRIPCION_CATEGORIA),
                categoria.EsActiva ? Textos.EstadoActiva : Textos.EstadoInactiva);
        }
    }

    public void MostrarVentas(IReadOnlyList<VentaDetalle> ventas)
    {
        MostrarLinea(
            Textos.FormatoFilaVenta,
            Textos.EncabezadoId,
            Textos.EncabezadoFecha,
            Textos.EncabezadoCliente,
            Textos.EncabezadoProducto,
            Textos.EncabezadoCantidad,
            Textos.EncabezadoPrecio,
            Textos.EncabezadoDescuento,
            Textos.EncabezadoTotal);

        foreach (VentaDetalle venta in ventas)
        {
            MostrarLinea(
                Textos.FormatoFilaVenta,
                venta.Id,
                venta.Fecha,
                Recortar(venta.Cliente, ANCHO_CLIENTE),
                Recortar(venta.Producto, ANCHO_PRODUCTO_VENTA),
                venta.Cantidad,
                venta.Precio,
                venta.Descuento,
                venta.Total);
        }
    }

    private static void EscribirConColor(string texto, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(texto);
        Console.ResetColor();
    }

    private static string Recortar(string? texto, int longitud)
    {
        if (texto is null || texto.Length == 0)
        {
            return Textos.ValorNoDisponible;
        }

        return texto.Length <= longitud ? texto : texto.Substring(0, longitud);
    }

    private static object ValorOGuion<TValor>(TValor? valor)
        where TValor : struct
    {
        return valor.HasValue ? valor.Value : Textos.ValorNoDisponible;
    }
}
