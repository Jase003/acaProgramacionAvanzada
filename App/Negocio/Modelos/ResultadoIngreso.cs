namespace App.Negocio.Modelos;

public class ResultadoIngreso
{
    public bool Exitoso { get; init; }
    public string Mensaje { get; init; } = "";
    public int IdMovimiento { get; init; }
    public static ResultadoIngreso Ok(int idMovimiento) => new() { Exitoso = true, IdMovimiento = idMovimiento };
    public static ResultadoIngreso Error(string mensaje) => new() { Exitoso = false, Mensaje = mensaje };
}
