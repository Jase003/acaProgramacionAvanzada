using App.Datos.Contexto;
using App.Datos.Interfaces;
using App.Entidades;
using MySqlConnector;
namespace App.Datos.Repositorios;

public class MovimientoRepositorio : IMovimientoRepositorio
{
    private const string SqlMovimiento = @"
        INSERT INTO Movimientos (TipoMovimiento, IdBodega, IdProducto, Cantidad, MotivoObservacion, IdUsuario)
        VALUES ('ENTRADA', @bodega, @producto, @cantidad, @observacion, @usuario);";

    // Si ya existe la fila (IdBodega + IdProducto) suma al stock; si no, la crea.
    // Usa el índice único uq_bodega_producto de InventarioBodega.
    private const string SqlStock = @"
        INSERT INTO InventarioBodega (IdBodega, IdProducto, StockActual)
        VALUES (@bodega, @producto, @cantidad)
        ON DUPLICATE KEY UPDATE StockActual = StockActual + @cantidad;";

    public async Task<int> RegistrarEntradaAsync(Movimiento m)
    {
        await using var con = ConexionMySql.CrearConexion();
        await con.OpenAsync();

        // Transacción: o se guardan las DOS cosas (movimiento y stock) o ninguna.
        await using var tx = await con.BeginTransactionAsync();
        try
        {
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

            await using (var cmd = new MySqlCommand(SqlStock, con, tx))
            {
                cmd.Parameters.AddWithValue("@bodega", m.IdBodega);
                cmd.Parameters.AddWithValue("@producto", m.IdProducto);
                cmd.Parameters.AddWithValue("@cantidad", m.Cantidad);
                await cmd.ExecuteNonQueryAsync();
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
