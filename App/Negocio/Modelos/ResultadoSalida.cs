namespace App.Negocio.Modelos;

public class ResultadoSalida
{
    public bool Exitoso { get; init; }
    public string Mensaje { get; init; } = "";
    public int IdMovimiento { get; init; }
    public static ResultadoSalida Ok(int idMovimiento) => new() { Exitoso = true, IdMovimiento = idMovimiento };
    public static ResultadoSalida Error(string mensaje) => new() { Exitoso = false, Mensaje = mensaje };
}
