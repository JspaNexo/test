using FarmacorpTest.Datos.Interfaces;
using FarmacorpTest.Entidades;
using FarmacorpTest.Negocio.Excepciones;
using FarmacorpTest.Negocio.Interfaces;
using FarmacorpTest.Negocio.Modelos;
using FarmacorpTest.Negocio.Recursos;

namespace FarmacorpTest.Negocio.Servicios;

/// <summary>
/// Asignación de códigos de barras (transacción 2).
/// </summary>
public class CodigoBarraServicio : ICodigoBarraServicio
{
    private readonly IUnidadDeTrabajo _unidadDeTrabajo;
    private readonly IGeneradorCodigoUnico _generadorCodigo;

    public CodigoBarraServicio(IUnidadDeTrabajo unidadDeTrabajo, IGeneradorCodigoUnico generadorCodigo)
    {
        _unidadDeTrabajo = unidadDeTrabajo;
        _generadorCodigo = generadorCodigo;
    }

    public async Task<CodigoBarraAsignado> AsignarCodigoBarraAsync(int idProducto, CancellationToken cancelacion = default)
    {
        ExpProducto producto = await _unidadDeTrabajo.Productos.ObtenerPorIdAsync(idProducto, cancelacion)
            ?? throw new NegocioException(string.Format(Mensajes.ProductoNoExiste, idProducto));

        var codigoBarra = new CodigoBarra
        {
            // 2.a: el UniqueCodigo que representa el código de barras se genera automáticamente.
            UniqueCodigo = _generadorCodigo.Generar(),
            EsActivo = true,
            IdProducto = producto.Id
        };

        await _unidadDeTrabajo.CodigosBarras.AgregarAsync(codigoBarra, cancelacion);
        await _unidadDeTrabajo.GuardarCambiosAsync(cancelacion);

        int totalCodigos = await _unidadDeTrabajo.CodigosBarras.ContarAsync(codigo => codigo.IdProducto == producto.Id, cancelacion);

        return new CodigoBarraAsignado
        {
            IdCodigoBarra = codigoBarra.Id,
            UniqueCodigo = codigoBarra.UniqueCodigo,
            Producto = producto.Nombre,
            TotalCodigosProducto = totalCodigos
        };
    }
}
