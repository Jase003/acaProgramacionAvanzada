namespace App.Entidades;

public class Movimiento
{
    public int IdMovimiento { get; set; }
    public DateTime FechaHora { get; set; }
    public string TipoMovimiento { get; set; } = "";   // ENTRADA, SALIDA, AJUSTE_POSITIVO, AJUSTE_NEGATIVO
    public int IdBodega { get; set; }
    public int IdProducto { get; set; }
    public decimal Cantidad { get; set; }
    public string? MotivoObservacion { get; set; }
    public int IdUsuario { get; set; }
}
