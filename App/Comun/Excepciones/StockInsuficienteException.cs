namespace App.Comun.Excepciones;

/// <summary>Se lanza cuando se intenta sacar más unidades de las que hay en la bodega.</summary>
public class StockInsuficienteException : Exception
{
    public StockInsuficienteException() : base("No hay stock suficiente en la bodega.") { }
}
