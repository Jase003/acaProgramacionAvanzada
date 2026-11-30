using MySqlConnector;
namespace App.Datos.Contexto;

public static class ConexionMySql
{
    public static MySqlConnection CrearConexion()
    {
        var c = Environment.GetEnvironmentVariable("APP_DB_CONNECTION");
        if (string.IsNullOrWhiteSpace(c)) throw new InvalidOperationException("Falta APP_DB_CONNECTION");
        return new MySqlConnection(c);
    }
}