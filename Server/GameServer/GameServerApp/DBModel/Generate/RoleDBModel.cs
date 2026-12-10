using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

public sealed class RoleDBModel
{
    private static readonly Lazy<RoleDBModel> _instance = new Lazy<RoleDBModel>(() => new RoleDBModel());
    public static RoleDBModel Instance { get { return _instance.Value; } }
    private readonly string _connectionString;
    private RoleDBModel() { _connectionString = DBConn.DBGameServer; }

    public async Task<List<RoleEntity>> GetAllAsync()
    {
        var items = new List<RoleEntity>();
        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand("SELECT * FROM `role`", connection))
        {
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) items.Add(Map(reader));
        }
        return items;
    }

    public async Task<RoleEntity> GetByIdAsync(int id)
    {
        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand("CALL `role_GetEntity`(@p_Id)", connection))
        {
            command.Parameters.AddWithValue("@p_Id", id);
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) return await reader.ReadAsync() ? Map(reader) : null;
        }
    }

    public async Task<int> InsertAsync(RoleEntity entity)
    {
        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand("CALL `role_Add`(@p_Id, @p_Status, @p_NickName, @p_JobId, @p_CreateTime, @p_UpdateTime)", connection))
        {
            command.Parameters.AddWithValue("p_Id", (object)entity.Id ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("p_NickName", (object)entity.NickName ?? DBNull.Value);
            command.Parameters.AddWithValue("p_JobId", (object)entity.JobId ?? DBNull.Value);
            command.Parameters.AddWithValue("p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<int> UpdateAsync(RoleEntity entity)
    {
        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand("CALL `role_Update`(@p_Id, @p_Status, @p_NickName, @p_JobId, @p_CreateTime, @p_UpdateTime)", connection))
        {
            command.Parameters.AddWithValue("p_Id", (object)entity.Id ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("p_NickName", (object)entity.NickName ?? DBNull.Value);
            command.Parameters.AddWithValue("p_JobId", (object)entity.JobId ?? DBNull.Value);
            command.Parameters.AddWithValue("p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<int> DeleteAsync(int id)
    {
        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand("CALL `role_Delete`(@p_Id)", connection))
        {
            command.Parameters.AddWithValue("@p_Id", id);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
    }

    private static RoleEntity Map(MySqlDataReader reader)
    {
        return new RoleEntity { Id = reader.IsDBNull(reader.GetOrdinal("Id")) ? default(int) : (int)reader["Id"],
            Status = reader.IsDBNull(reader.GetOrdinal("Status")) ? default(bool?) : (bool?)reader["Status"],
            NickName = reader.IsDBNull(reader.GetOrdinal("NickName")) ? default(string) : (string)reader["NickName"],
            JobId = reader.IsDBNull(reader.GetOrdinal("JobId")) ? default(int?) : (int?)reader["JobId"],
            CreateTime = reader.IsDBNull(reader.GetOrdinal("CreateTime")) ? default(DateTime?) : (DateTime?)reader["CreateTime"],
            UpdateTime = reader.IsDBNull(reader.GetOrdinal("UpdateTime")) ? default(DateTime?) : (DateTime?)reader["UpdateTime"] };
    }
}