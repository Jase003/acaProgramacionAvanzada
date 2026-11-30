using App.Datos.Contexto;
using App.Datos.Interfaces;
using App.Entidades;
using MySqlConnector;
namespace App.Datos.Repositorios;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private const string Sql = @"SELECT u.IdUsuario,u.NombreCompleto,u.NombreUsuario,u.PasswordHash,u.IdRol,r.NombreRol,u.Activo
        FROM Usuarios u INNER JOIN Roles r ON r.IdRol=u.IdRol WHERE u.NombreUsuario=@usuario LIMIT 1;";
    public async Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario)
    {
        await using var con = ConexionMySql.CrearConexion();
        await con.OpenAsync();
        await using var cmd = new MySqlCommand(Sql, con);
        cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new Usuario
        {
            IdUsuario = r.GetInt32("IdUsuario"),
            NombreCompleto = r.GetString("NombreCompleto"),
            NombreUsuario = r.GetString("NombreUsuario"),
            PasswordHash = r.GetString("PasswordHash"),
            IdRol = r.GetInt32("IdRol"),
            NombreRol = r.GetString("NombreRol"),
            Activo = r.GetBoolean("Activo")
        };
    }
}