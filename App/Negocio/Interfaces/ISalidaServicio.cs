using App.Entidades;
using App.Negocio.Modelos;
namespace App.Negocio.Interfaces;

public interface ISalidaServicio
{
    Task<List<Producto>> ObtenerProductosAsync();
    Task<List<Bodega>> ObtenerBodegasAsync();
    Task<ResultadoSalida> RegistrarSalidaAsync(int idProducto, int idBodega, decimal cantidad, string? observacion, int idUsuario);
}
