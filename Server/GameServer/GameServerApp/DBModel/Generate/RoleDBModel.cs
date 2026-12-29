using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

public partial class RoleDBModel : BaseDBModel<RoleEntity>
{
    private static readonly Lazy<RoleDBModel> _instance = new Lazy<RoleDBModel>(() => new RoleDBModel());
    public static RoleDBModel Instance { get { return _instance.Value; } }
    public string TableName { get { return "role"; } }
    private RoleDBModel() : base(DBConn.DBGameServer) { }

    public Task<List<RoleEntity>> GetListWithTran(string columns = "*", string condition = "", string orderby = "Id", bool isDesc = true, bool isAutoStatus = true, bool isEfficient = false, MySqlTransaction trans = null)
    {
        return base.GetListWithTran(TableName, columns, condition, orderby, isDesc, isAutoStatus, isEfficient, trans, Map);
    }

    public Task<RoleEntity> GetEntity(string condition, MySqlTransaction trans = null)
    {
        return base.GetEntity(TableName, condition, Map, trans);
    }

    public async Task<List<RoleEntity>> GetAllAsync()
    {
        var items = new List<RoleEntity>();
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("SELECT * FROM `role`", connection))
        {
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) items.Add(Map(reader));
        }
        return items;
    }

    /// <summary>按主键升序分页，页号从 0 开始。</summary>
    public async Task<List<RoleEntity>> GetPageAsync(int pageSize, int pageIndex, bool isDesc = false)
    {
        if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
        if (pageIndex < 0) throw new ArgumentOutOfRangeException(nameof(pageIndex));
        var items = new List<RoleEntity>();
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("SELECT * FROM `role` ORDER BY `Id` " + (isDesc ? "DESC" : "ASC") + " LIMIT @pageSize OFFSET @offset", connection))
        {
            command.Parameters.AddWithValue("@pageSize", pageSize);
            command.Parameters.AddWithValue("@offset", (long)pageSize * pageIndex);
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) items.Add(Map(reader));
        }
        return items;
    }

    public async Task<RoleEntity> GetByIdAsync(int id)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("CALL `role_GetEntity`(@p_Id)", connection))
        {
            command.Parameters.AddWithValue("@p_Id", id);
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) return await reader.ReadAsync() ? Map(reader) : null;
        }
    }

    public async Task<int> InsertAsync(RoleEntity entity)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("role_Add", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("@p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_AccountId", (object)entity.AccountId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_JobId", (object)entity.JobId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_NickName", (object)entity.NickName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Sex", (object)entity.Sex ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Level", (object)entity.Level ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
            command.Parameters.Add("@p_Id", MySqlDbType.Int32).Direction = System.Data.ParameterDirection.Output;
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync(); return Convert.ToInt32(command.Parameters["@p_Id"].Value);
        }
    }

    public async Task<int> UpdateAsync(RoleEntity entity)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("role_Update", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("p_Id", (object)entity.Id ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("p_AccountId", (object)entity.AccountId ?? DBNull.Value);
            command.Parameters.AddWithValue("p_JobId", (object)entity.JobId ?? DBNull.Value);
            command.Parameters.AddWithValue("p_NickName", (object)entity.NickName ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Sex", (object)entity.Sex ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Level", (object)entity.Level ?? DBNull.Value);
            command.Parameters.AddWithValue("p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<int> UpdateFieldsAsync(RoleEntity entity, params string[] fields)
    {
        var allowedFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Status", "AccountId", "JobId", "NickName", "Sex", "Level", "CreateTime", "UpdateTime" };
        foreach (var field in fields)
        {
            if (!allowedFields.Contains(field)) throw new ArgumentException("Unknown or non-updatable field: " + field, nameof(fields));
        }
        if (fields.Length == 0) return 0;

        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("role_UpdateFields", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("@p_Id", entity.Id);
            command.Parameters.AddWithValue("@p_UpdateStatus", Array.IndexOf(fields, "Status") >= 0);
            command.Parameters.AddWithValue("@p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateAccountId", Array.IndexOf(fields, "AccountId") >= 0);
            command.Parameters.AddWithValue("@p_AccountId", (object)entity.AccountId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateJobId", Array.IndexOf(fields, "JobId") >= 0);
            command.Parameters.AddWithValue("@p_JobId", (object)entity.JobId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateNickName", Array.IndexOf(fields, "NickName") >= 0);
            command.Parameters.AddWithValue("@p_NickName", (object)entity.NickName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateSex", Array.IndexOf(fields, "Sex") >= 0);
            command.Parameters.AddWithValue("@p_Sex", (object)entity.Sex ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateLevel", Array.IndexOf(fields, "Level") >= 0);
            command.Parameters.AddWithValue("@p_Level", (object)entity.Level ?? DBNull.Value);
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
        using (var connection = new MySqlConnection(ConnectionString))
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
        int AccountIdOrdinal = reader.GetOrdinal("AccountId");
        int JobIdOrdinal = reader.GetOrdinal("JobId");
        int NickNameOrdinal = reader.GetOrdinal("NickName");
        int SexOrdinal = reader.GetOrdinal("Sex");
        int LevelOrdinal = reader.GetOrdinal("Level");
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

            AccountId = reader.IsDBNull(AccountIdOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(AccountIdOrdinal)),

            JobId = reader.IsDBNull(JobIdOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(JobIdOrdinal)),

            NickName = reader.IsDBNull(NickNameOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(NickNameOrdinal)),

            Sex = reader.IsDBNull(SexOrdinal)
                ? (bool?)null
                : Convert.ToInt32(reader.GetValue(SexOrdinal)) != 0,

            Level = reader.IsDBNull(LevelOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(LevelOrdinal)),

            CreateTime = reader.IsDBNull(CreateTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(CreateTimeOrdinal)),

            UpdateTime = reader.IsDBNull(UpdateTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(UpdateTimeOrdinal))
        };
    }
}