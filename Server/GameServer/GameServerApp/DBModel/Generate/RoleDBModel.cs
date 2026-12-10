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

    public async Task<int> UpdateFieldsAsync(RoleEntity entity, params string[] fields)
    {
        var allowedFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Status", "NickName", "JobId", "CreateTime", "UpdateTime" };
        foreach (var field in fields)
        {
            if (!allowedFields.Contains(field)) throw new ArgumentException("Unknown or non-updatable field: " + field, nameof(fields));
        }
        if (fields.Length == 0) return 0;

        using (var connection = new MySqlConnection(_connectionString))
        using (var command = new MySqlCommand("CALL `role_UpdateFields`(@p_Id, @p_UpdateStatus, @p_Status, @p_UpdateNickName, @p_NickName, @p_UpdateJobId, @p_JobId, @p_UpdateCreateTime, @p_CreateTime, @p_UpdateUpdateTime, @p_UpdateTime)", connection))
        {
            command.Parameters.AddWithValue("@p_Id", entity.Id);
            command.Parameters.AddWithValue("@p_UpdateStatus", Array.IndexOf(fields, "Status") >= 0);
            command.Parameters.AddWithValue("@p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateNickName", Array.IndexOf(fields, "NickName") >= 0);
            command.Parameters.AddWithValue("@p_NickName", (object)entity.NickName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateJobId", Array.IndexOf(fields, "JobId") >= 0);
            command.Parameters.AddWithValue("@p_JobId", (object)entity.JobId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateCreateTime", Array.IndexOf(fields, "CreateTime") >= 0);
            command.Parameters.AddWithValue("@p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateUpdateTime", Array.IndexOf(fields, "UpdateTime") >= 0);
            command.Parameters.AddWithValue("@p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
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
        int IdOrdinal = reader.GetOrdinal("Id");
        int StatusOrdinal = reader.GetOrdinal("Status");
        int NickNameOrdinal = reader.GetOrdinal("NickName");
        int JobIdOrdinal = reader.GetOrdinal("JobId");
        int CreateTimeOrdinal = reader.GetOrdinal("CreateTime");
        int UpdateTimeOrdinal = reader.GetOrdinal("UpdateTime");

        return new RoleEntity
        {
            Id = reader.IsDBNull(IdOrdinal)
                ? default(int)
                : Convert.ToInt32(reader.GetValue(IdOrdinal)),

            Status = reader.IsDBNull(StatusOrdinal)
                ? (bool?)null
                : Convert.ToInt32(reader.GetValue(StatusOrdinal)) != 0,

            NickName = reader.IsDBNull(NickNameOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(NickNameOrdinal)),

            JobId = reader.IsDBNull(JobIdOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(JobIdOrdinal)),

            CreateTime = reader.IsDBNull(CreateTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(CreateTimeOrdinal)),

            UpdateTime = reader.IsDBNull(UpdateTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(UpdateTimeOrdinal))
        };
    }
}