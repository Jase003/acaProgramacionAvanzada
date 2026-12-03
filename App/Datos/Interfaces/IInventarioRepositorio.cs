using App.Entidades;
namespace App.Datos.Interfaces;

public interface IInventarioRepositorio
{
    Task<List<Inventario>> ListarInventarioAsync();
}
