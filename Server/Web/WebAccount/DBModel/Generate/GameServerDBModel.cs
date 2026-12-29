using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

public partial class GameServerDBModel : BaseDBModel<GameServerEntity>
{
    private static readonly Lazy<GameServerDBModel> _instance = new Lazy<GameServerDBModel>(() => new GameServerDBModel());
    public static GameServerDBModel Instance { get { return _instance.Value; } }
    public string TableName { get { return "game_server"; } }
    private GameServerDBModel() : base(DBConn.DBGameServer) { }

    public Task<List<GameServerEntity>> GetListWithTran(string columns = "*", string condition = "", string orderby = "Id", bool isDesc = true, bool isAutoStatus = true, bool isEfficient = false, MySqlTransaction trans = null)
    {
        return base.GetListWithTran(TableName, columns, condition, orderby, isDesc, isAutoStatus, isEfficient, trans, Map);
    }

    public Task<GameServerEntity> GetEntity(string condition, MySqlTransaction trans = null)
    {
        return base.GetEntity(TableName, condition, Map, trans);
    }

    public async Task<List<GameServerEntity>> GetAllAsync()
    {
        var items = new List<GameServerEntity>();
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("SELECT * FROM `game_server`", connection))
        {
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) items.Add(Map(reader));
        }
        return items;
    }

    /// <summary>按主键升序分页，页号从 0 开始。</summary>
    public async Task<List<GameServerEntity>> GetPageAsync(int pageSize, int pageIndex, bool isDesc = false)
    {
        if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
        if (pageIndex < 0) throw new ArgumentOutOfRangeException(nameof(pageIndex));
        var items = new List<GameServerEntity>();
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("SELECT * FROM `game_server` ORDER BY `Id` " + (isDesc ? "DESC" : "ASC") + " LIMIT @pageSize OFFSET @offset", connection))
        {
            command.Parameters.AddWithValue("@pageSize", pageSize);
            command.Parameters.AddWithValue("@offset", (long)pageSize * pageIndex);
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) items.Add(Map(reader));
        }
        return items;
    }

    public async Task<GameServerEntity> GetByIdAsync(int id)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("CALL `game_server_GetEntity`(@p_Id)", connection))
        {
            command.Parameters.AddWithValue("@p_Id", id);
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) return await reader.ReadAsync() ? Map(reader) : null;
        }
    }

    public async Task<int> InsertAsync(GameServerEntity entity)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("game_server_Add", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("@p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_RunStatus", (object)entity.RunStatus ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_IsCommand", (object)entity.IsCommand ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_IsNew", (object)entity.IsNew ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Name", (object)entity.Name ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Ip", (object)entity.Ip ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Port", (object)entity.Port ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
            command.Parameters.Add("@p_Id", MySqlDbType.Int32).Direction = System.Data.ParameterDirection.Output;
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync(); return Convert.ToInt32(command.Parameters["@p_Id"].Value);
        }
    }

    public async Task<int> UpdateAsync(GameServerEntity entity)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("game_server_Update", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("p_Id", (object)entity.Id ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("p_RunStatus", (object)entity.RunStatus ?? DBNull.Value);
            command.Parameters.AddWithValue("p_IsCommand", (object)entity.IsCommand ?? DBNull.Value);
            command.Parameters.AddWithValue("p_IsNew", (object)entity.IsNew ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Name", (object)entity.Name ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Ip", (object)entity.Ip ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Port", (object)entity.Port ?? DBNull.Value);
            command.Parameters.AddWithValue("p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<int> UpdateFieldsAsync(GameServerEntity entity, params string[] fields)
    {
        var allowedFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Status", "RunStatus", "IsCommand", "IsNew", "Name", "Ip", "Port", "CreateTime", "UpdateTime" };
        foreach (var field in fields)
        {
            if (!allowedFields.Contains(field)) throw new ArgumentException("Unknown or non-updatable field: " + field, nameof(fields));
        }
        if (fields.Length == 0) return 0;

        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("game_server_UpdateFields", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("@p_Id", entity.Id);
            command.Parameters.AddWithValue("@p_UpdateStatus", Array.IndexOf(fields, "Status") >= 0);
            command.Parameters.AddWithValue("@p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateRunStatus", Array.IndexOf(fields, "RunStatus") >= 0);
            command.Parameters.AddWithValue("@p_RunStatus", (object)entity.RunStatus ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateIsCommand", Array.IndexOf(fields, "IsCommand") >= 0);
            command.Parameters.AddWithValue("@p_IsCommand", (object)entity.IsCommand ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateIsNew", Array.IndexOf(fields, "IsNew") >= 0);
            command.Parameters.AddWithValue("@p_IsNew", (object)entity.IsNew ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateName", Array.IndexOf(fields, "Name") >= 0);
            command.Parameters.AddWithValue("@p_Name", (object)entity.Name ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateIp", Array.IndexOf(fields, "Ip") >= 0);
            command.Parameters.AddWithValue("@p_Ip", (object)entity.Ip ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdatePort", Array.IndexOf(fields, "Port") >= 0);
            command.Parameters.AddWithValue("@p_Port", (object)entity.Port ?? DBNull.Value);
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
        using (var command = new MySqlCommand("CALL `game_server_Delete`(@p_Id)", connection))
        {
            command.Parameters.AddWithValue("@p_Id", id);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
    }

    private static GameServerEntity Map(MySqlDataReader reader)
    {
        int IdOrdinal = reader.GetOrdinal("Id");
        int StatusOrdinal = reader.GetOrdinal("Status");
        int RunStatusOrdinal = reader.GetOrdinal("RunStatus");
        int IsCommandOrdinal = reader.GetOrdinal("IsCommand");
        int IsNewOrdinal = reader.GetOrdinal("IsNew");
        int NameOrdinal = reader.GetOrdinal("Name");
        int IpOrdinal = reader.GetOrdinal("Ip");
        int PortOrdinal = reader.GetOrdinal("Port");
        int CreateTimeOrdinal = reader.GetOrdinal("CreateTime");
        int UpdateTimeOrdinal = reader.GetOrdinal("UpdateTime");

        return new GameServerEntity
        {
            Id = reader.IsDBNull(IdOrdinal)
                ? default(int)
                : Convert.ToInt32(reader.GetValue(IdOrdinal)),

            Status = reader.IsDBNull(StatusOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(StatusOrdinal)),

            RunStatus = reader.IsDBNull(RunStatusOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(RunStatusOrdinal)),

            IsCommand = reader.IsDBNull(IsCommandOrdinal)
                ? (bool?)null
                : Convert.ToInt32(reader.GetValue(IsCommandOrdinal)) != 0,

            IsNew = reader.IsDBNull(IsNewOrdinal)
                ? (bool?)null
                : Convert.ToInt32(reader.GetValue(IsNewOrdinal)) != 0,

            Name = reader.IsDBNull(NameOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(NameOrdinal)),

            Ip = reader.IsDBNull(IpOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(IpOrdinal)),

            Port = reader.IsDBNull(PortOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(PortOrdinal)),

            CreateTime = reader.IsDBNull(CreateTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(CreateTimeOrdinal)),

            UpdateTime = reader.IsDBNull(UpdateTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(UpdateTimeOrdinal))
        };
    }
}