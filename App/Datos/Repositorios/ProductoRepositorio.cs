using App.Datos.Contexto;
using App.Datos.Interfaces;
using App.Entidades;
using MySqlConnector;
namespace App.Datos.Repositorios;

public class ProductoRepositorio : IProductoRepositorio
{
    private const string Sql = "SELECT IdProducto, CodigoSKU, Nombre FROM Productos WHERE Activo = 1 ORDER BY Nombre;";

    public async Task<List<Producto>> ListarActivosAsync()
    {
        var lista = new List<Producto>();
        await using var con = ConexionMySql.CrearConexion();
        await con.OpenAsync();
        await using var cmd = new MySqlCommand(Sql, con);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            lista.Add(new Producto
            {
                IdProducto = r.GetInt32("IdProducto"),
                CodigoSKU = r.GetString("CodigoSKU"),
                Nombre = r.GetString("Nombre")
            });
        }
        return lista;
    }
}
