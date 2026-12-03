using App.Datos.Interfaces;
using App.Entidades;
using App.Negocio.Interfaces;
using App.Negocio.Modelos;

namespace App.Negocio.Servicios;

public class IngresoServicio : IIngresoServicio
{
    private const decimal CantidadMaxima = 99_999_999.99m;   // decimal(10,2)
    private const int MaxObservacion = 255;                  // varchar(255)

    private readonly IProductoRepositorio _productos;
    private readonly IBodegaRepositorio _bodegas;
    private readonly IMovimientoRepositorio _movimientos;

    public IngresoServicio(IProductoRepositorio productos, IBodegaRepositorio bodegas, IMovimientoRepositorio movimientos)
    {
        _productos = productos;
        _bodegas = bodegas;
        _movimientos = movimientos;
    }

    public Task<List<Producto>> ObtenerProductosAsync() => _productos.ListarActivosAsync();
    public Task<List<Bodega>> ObtenerBodegasAsync() => _bodegas.ListarActivasAsync();

    public async Task<ResultadoIngreso> RegistrarIngresoAsync(int idProducto, int idBodega, decimal cantidad, string? observacion, int idUsuario)
    {
        if (idBodega <= 0) return ResultadoIngreso.Error("Selecciona una bodega.");
        if (idProducto <= 0) return ResultadoIngreso.Error("Selecciona un producto.");
        if (cantidad <= 0) return ResultadoIngreso.Error("La cantidad debe ser mayor que cero.");
        if (cantidad > CantidadMaxima) return ResultadoIngreso.Error("La cantidad es demasiado grande.");
        if (decimal.Round(cantidad, 2) != cantidad) return ResultadoIngreso.Error("La cantidad admite máximo 2 decimales.");
        if (idUsuario <= 0) return ResultadoIngreso.Error("No hay un usuario en sesión.");

        var obs = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim();
        if (obs is not null && obs.Length > MaxObservacion)
            return ResultadoIngreso.Error($"La observación admite máximo {MaxObservacion} caracteres.");

        var movimiento = new Movimiento
        {
            IdBodega = idBodega,
            IdProducto = idProducto,
            Cantidad = cantidad,
            MotivoObservacion = obs,
            IdUsuario = idUsuario
        };

        var id = await _movimientos.RegistrarEntradaAsync(movimiento);
        return ResultadoIngreso.Ok(id);
    }
}
