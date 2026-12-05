using App.Comun.Excepciones;
using App.Datos.Interfaces;
using App.Entidades;
using App.Negocio.Interfaces;
using App.Negocio.Modelos;

namespace App.Negocio.Servicios;

public class SalidaServicio : ISalidaServicio
{
    private const decimal CantidadMaxima = 99_999_999.99m;   // decimal(10,2)
    private const int MaxObservacion = 255;                  // varchar(255)

    private readonly IProductoRepositorio _productos;
    private readonly IBodegaRepositorio _bodegas;
    private readonly ISalidaRepositorio _salidas;

    public SalidaServicio(IProductoRepositorio productos, IBodegaRepositorio bodegas, ISalidaRepositorio salidas)
    {
        _productos = productos;
        _bodegas = bodegas;
        _salidas = salidas;
    }

    public Task<List<Producto>> ObtenerProductosAsync() => _productos.ListarActivosAsync();
    public Task<List<Bodega>> ObtenerBodegasAsync() => _bodegas.ListarActivasAsync();

    public async Task<ResultadoSalida> RegistrarSalidaAsync(int idProducto, int idBodega, decimal cantidad, string? observacion, int idUsuario)
    {
        if (idBodega <= 0) return ResultadoSalida.Error("Selecciona una bodega.");
        if (idProducto <= 0) return ResultadoSalida.Error("Selecciona un producto.");
        if (cantidad <= 0) return ResultadoSalida.Error("La cantidad debe ser mayor que cero.");
        if (cantidad > CantidadMaxima) return ResultadoSalida.Error("La cantidad es demasiado grande.");
        if (decimal.Round(cantidad, 2) != cantidad) return ResultadoSalida.Error("La cantidad admite máximo 2 decimales.");
        if (idUsuario <= 0) return ResultadoSalida.Error("No hay un usuario en sesión.");

        var obs = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim();
        if (obs is not null && obs.Length > MaxObservacion)
            return ResultadoSalida.Error($"La observación admite máximo {MaxObservacion} caracteres.");

        var movimiento = new Movimiento
        {
            IdBodega = idBodega,
            IdProducto = idProducto,
            Cantidad = cantidad,
            MotivoObservacion = obs,
            IdUsuario = idUsuario
        };

        try
        {
            var id = await _salidas.RegistrarSalidaAsync(movimiento);
            return ResultadoSalida.Ok(id);
        }
        catch (StockInsuficienteException)
        {
            return ResultadoSalida.Error("No hay stock suficiente para esta salida.");
        }
    }
}
