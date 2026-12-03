using App.Datos.Contexto;
using App.Datos.Interfaces;
using App.Entidades;
using MySqlConnector;
namespace App.Datos.Repositorios;

public class BodegaRepositorio : IBodegaRepositorio
{
    private const string Sql = "SELECT IdBodega, Nombre, Ubicacion FROM Bodegas WHERE Activa = 1 ORDER BY Nombre;";

    public async Task<List<Bodega>> ListarActivasAsync()
    {
        var lista = new List<Bodega>();
        await using var con = ConexionMySql.CrearConexion();
        await con.OpenAsync();
        await using var cmd = new MySqlCommand(Sql, con);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            lista.Add(new Bodega
            {
                IdBodega = r.GetInt32("IdBodega"),
                Nombre = r.GetString("Nombre"),
                Ubicacion = r.IsDBNull(r.GetOrdinal("Ubicacion")) ? null : r.GetString("Ubicacion")
            });
        }
        return lista;
    }
}
