using App.Entidades;
namespace App.Datos.Interfaces;

public interface ISalidaRepositorio
{
    /// <summary>
    /// Registra una SALIDA y resta la cantidad al stock.
    /// Lanza StockInsuficienteException si no alcanza el stock. Devuelve el IdMovimiento.
    /// </summary>
    Task<int> RegistrarSalidaAsync(Movimiento movimiento);
}
