namespace App.Entidades;

public class Inventario
{
    public int IdInventario { get; set; }
    public int IdBodega { get; set; }
    public string Bodega { get; set; } = "";
    public int IdProducto { get; set; }
    public string CodigoSKU { get; set; } = "";
    public string Producto { get; set; } = "";
    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }
}
