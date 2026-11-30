using App.Entidades;
namespace App.Negocio.Modelos;

public class ResultadoLogin
{
    public bool Exitoso { get; init; }
    public string Mensaje { get; init; } = "";
    public Usuario? Usuario { get; init; }
    public static ResultadoLogin Ok(Usuario u) => new() { Exitoso = true, Usuario = u };
    public static ResultadoLogin Error(string m) => new() { Exitoso = false, Mensaje = m };
}