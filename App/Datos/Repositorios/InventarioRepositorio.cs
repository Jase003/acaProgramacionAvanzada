using App.Datos.Contexto;
using App.Datos.Interfaces;
using App.Entidades;
using MySqlConnector;
namespace App.Datos.Repositorios;

public class InventarioRepositorio : IInventarioRepositorio
{
    private const string Sql = @"
        SELECT 
            i.IdInventario,
            i.IdBodega,
            b.Nombre AS NombreBodega,
            i.IdProducto,
            p.CodigoSKU,
            p.Nombre AS NombreProducto,
            i.StockActual,
            i.StockMinimo
        FROM InventarioBodega i
        INNER JOIN Bodegas b ON b.IdBodega = i.IdBodega
        INNER JOIN Productos p ON p.IdProducto = i.IdProducto
        ORDER BY b.Nombre, p.Nombre;";

    public async Task<List<Inventario>> ListarInventarioAsync()
    {
        var lista = new List<Inventario>();
        await using var con = ConexionMySql.CrearConexion();
        await con.OpenAsync();
        await using var cmd = new MySqlCommand(Sql, con);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            lista.Add(new Inventario
            {
                IdInventario = r.GetInt32("IdInventario"),
                IdBodega = r.GetInt32("IdBodega"),
                Bodega = r.GetString("NombreBodega"),
                IdProducto = r.GetInt32("IdProducto"),
                CodigoSKU = r.GetString("CodigoSKU"),
                Producto = r.GetString("NombreProducto"),
                StockActual = r.GetDecimal("StockActual"),
                StockMinimo = r.GetDecimal("StockMinimo")
            });
        }
        return lista;
    }
}
