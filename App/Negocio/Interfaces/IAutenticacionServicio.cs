using App.Negocio.Modelos;
namespace App.Negocio.Interfaces;

public interface IAutenticacionServicio
{
    Task<ResultadoLogin> IniciarSesionAsync(string nombreUsuario, string password);
}