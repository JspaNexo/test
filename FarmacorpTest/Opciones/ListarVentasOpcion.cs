using FarmacorpTest.Menu;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Recursos;
using FarmacorpTest.Utilidades;

namespace FarmacorpTest.Opciones;

/// <summary>
/// Consulta de las ventas registradas, de la más reciente a la más antigua.
/// </summary>
public class ListarVentasOpcion : IOpcionMenu
{
    private readonly IVentaServicio _ventaServicio;
    private readonly EscritorConsola _escritor;

    public ListarVentasOpcion(IVentaServicio ventaServicio, EscritorConsola escritor)
    {
        _ventaServicio = ventaServicio;
        _escritor = escritor;
    }

    public string Titulo => Textos.OpcionListarVentas;

    public async Task EjecutarAsync(CancellationToken cancelacion)
    {
        _escritor.MostrarTitulo(Titulo);

        IReadOnlyList<VentaDetalle> ventas = await _ventaServicio.ListarVentasAsync(cancelacion);
        if (ventas.Count == 0)
        {
            _escritor.MostrarAdvertencia(Textos.SinVentas);
            return;
        }

        _escritor.MostrarVentas(ventas);
    }
}
