namespace App.Entidades;

public class Bodega
{
    public int IdBodega { get; set; }
    public string Nombre { get; set; } = "";
    public string? Ubicacion { get; set; }

    public string Etiqueta => string.IsNullOrWhiteSpace(Ubicacion) ? Nombre : $"{Nombre} ({Ubicacion})";
}
