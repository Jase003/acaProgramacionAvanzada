namespace App.Entidades;

public class Producto
{
    public int IdProducto { get; set; }
    public string CodigoSKU { get; set; } = "";
    public string Nombre { get; set; } = "";

    // Texto que muestra el ComboBox (DisplayMember)
    public string Etiqueta => $"{CodigoSKU} - {Nombre}";
}
