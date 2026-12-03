using App.Entidades;
namespace App.Datos.Interfaces;

public interface IProductoRepositorio
{
    Task<List<Producto>> ListarActivosAsync();
}
