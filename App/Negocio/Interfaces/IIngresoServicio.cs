using App.Entidades;
using App.Negocio.Modelos;
namespace App.Negocio.Interfaces;

public interface IIngresoServicio
{
    Task<List<Producto>> ObtenerProductosAsync();
    Task<List<Bodega>> ObtenerBodegasAsync();
    Task<ResultadoIngreso> RegistrarIngresoAsync(int idProducto, int idBodega, decimal cantidad, string? observacion, int idUsuario);
}