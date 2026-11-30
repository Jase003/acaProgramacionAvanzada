using App.Entidades;
namespace App.Datos.Interfaces;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario);
}