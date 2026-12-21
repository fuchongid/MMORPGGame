using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

public abstract class BaseDBModel<TEntity>
{
    protected string ConnectionString { get; private set; }

    protected BaseDBModel(string connectionString)
    {
        ConnectionString = connectionString;
    }

    /// <summary>
    /// 查询多条数据（支持在事务中查询）
    /// </summary>
    protected async Task<List<TEntity>> GetListWithTran(string tableName, string columns = "*", string condition = "", string orderby = "Id", bool isDesc = true, bool isAutoStatus = true, bool isEfficient = false, MySqlTransaction trans = null, Func<MySqlDataReader, TEntity> map = null)
    {
        if (map == null) throw new ArgumentNullException(nameof(map));
        var sql = "SELECT " + columns + " FROM `" + tableName + "`";
        if (!string.IsNullOrWhiteSpace(condition)) sql += " WHERE " + condition;
        if (!string.IsNullOrWhiteSpace(orderby)) sql += " ORDER BY `" + orderby + "` " + (isDesc ? "DESC" : "ASC");
        var result = new List<TEntity>();
        if (trans != null)
        {
            using (var command = new MySqlCommand(sql, trans.Connection, trans))
            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) result.Add(map(reader));
        }
        else
        {
            using (var connection = new MySqlConnection(ConnectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) result.Add(map(reader));
            }
        }
        return result;
    }

    /// <summary>
    /// 查询单条数据（支持在事务中查询）
    /// </summary>
    protected async Task<TEntity> GetEntity(string tableName, string condition, Func<MySqlDataReader, TEntity> map, MySqlTransaction trans = null)
    {
        if (map == null) throw new ArgumentNullException(nameof(map));
        var sql = "SELECT * FROM `" + tableName + "`";
        if (!string.IsNullOrWhiteSpace(condition)) sql += " WHERE " + condition;
        sql += " LIMIT 1";
        if (trans != null)
        {
            using (var command = new MySqlCommand(sql, trans.Connection, trans))
            using (var reader = await command.ExecuteReaderAsync()) return await reader.ReadAsync() ? map(reader) : default(TEntity);
        }
        using (var connection = new MySqlConnection(ConnectionString))
        using (var query = new MySqlCommand(sql, connection))
        {
            await connection.OpenAsync();
            using (var reader = await query.ExecuteReaderAsync()) return await reader.ReadAsync() ? map(reader) : default(TEntity);
        }
    }
}