using App.Comun.Excepciones;
using App.Datos.Contexto;
using App.Datos.Interfaces;
using App.Entidades;
using MySqlConnector;
namespace App.Datos.Repositorios;

public class SalidaRepositorio : ISalidaRepositorio
{
    // Resta SOLO si alcanza el stock. La condición StockActual >= @cantidad va dentro del UPDATE
    // para que la verificación y la resta sean una sola operación (evita que dos usuarios
    // saquen lo mismo al mismo tiempo). Si no hay fila o no alcanza, no actualiza nada (0 filas).
    private const string SqlStock = @"
        UPDATE InventarioBodega
        SET StockActual = StockActual - @cantidad
        WHERE IdBodega = @bodega AND IdProducto = @producto AND StockActual >= @cantidad;";

    private const string SqlMovimiento = @"
        INSERT INTO Movimientos (TipoMovimiento, IdBodega, IdProducto, Cantidad, MotivoObservacion, IdUsuario)
        VALUES ('SALIDA', @bodega, @producto, @cantidad, @observacion, @usuario);";

    public async Task<int> RegistrarSalidaAsync(Movimiento m)
    {
        await using var con = ConexionMySql.CrearConexion();
        await con.OpenAsync();
        await using var tx = await con.BeginTransactionAsync();
        try
        {
            int filas;
            await using (var cmd = new MySqlCommand(SqlStock, con, tx))
            {
                cmd.Parameters.AddWithValue("@bodega", m.IdBodega);
                cmd.Parameters.AddWithValue("@producto", m.IdProducto);
                cmd.Parameters.AddWithValue("@cantidad", m.Cantidad);
                filas = await cmd.ExecuteNonQueryAsync();
            }

            if (filas == 0) throw new StockInsuficienteException();

            long idMovimiento;
            await using (var cmd = new MySqlCommand(SqlMovimiento, con, tx))
            {
                cmd.Parameters.AddWithValue("@bodega", m.IdBodega);
                cmd.Parameters.AddWithValue("@producto", m.IdProducto);
                cmd.Parameters.AddWithValue("@cantidad", m.Cantidad);
                cmd.Parameters.AddWithValue("@observacion", (object?)m.MotivoObservacion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@usuario", m.IdUsuario);
                await cmd.ExecuteNonQueryAsync();
                idMovimiento = cmd.LastInsertedId;
            }

            await tx.CommitAsync();
            return (int)idMovimiento;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
