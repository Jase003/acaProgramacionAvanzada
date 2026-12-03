using App.Entidades;
namespace App.Datos.Interfaces;

public interface IBodegaRepositorio
{
    Task<List<Bodega>> ListarActivasAsync();
}
