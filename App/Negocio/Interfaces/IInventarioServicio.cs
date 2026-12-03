using App.Entidades;
using App.Negocio.Modelos;
namespace App.Negocio.Interfaces;

public interface IInventarioServicio
{
    Task<List<Inventario>> ObtenerInventarioAsync();
}
