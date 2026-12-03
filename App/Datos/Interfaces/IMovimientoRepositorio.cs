using App.Entidades;
namespace App.Datos.Interfaces;

public interface IMovimientoRepositorio
{
    /// <summary>Registra una ENTRADA y suma la cantidad al stock. Devuelve el IdMovimiento.</summary>
    Task<int> RegistrarEntradaAsync(Movimiento movimiento);
}
