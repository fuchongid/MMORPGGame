using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

public partial class AccountDBModel : BaseDBModel<AccountEntity>
{
    private static readonly Lazy<AccountDBModel> _instance = new Lazy<AccountDBModel>(() => new AccountDBModel());
    public static AccountDBModel Instance { get { return _instance.Value; } }
    public string TableName { get { return "account"; } }
    private AccountDBModel() : base(DBConn.DBGameServer) { }

    public async Task<List<AccountEntity>> GetAllAsync()
    {
        var items = new List<AccountEntity>();
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("SELECT * FROM `account`", connection))
        {
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) items.Add(Map(reader));
        }
        return items;
    }

    public async Task<AccountEntity> GetByIdAsync(int id)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("CALL `account_GetEntity`(@p_Id)", connection))
        {
            command.Parameters.AddWithValue("@p_Id", id);
            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync()) return await reader.ReadAsync() ? Map(reader) : null;
        }
    }

    public async Task<int> InsertAsync(AccountEntity entity)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("account_Add", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("@p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UserName", (object)entity.UserName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Pwd", (object)entity.Pwd ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Mobile", (object)entity.Mobile ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Mail", (object)entity.Mail ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_Money", (object)entity.Money ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_ChannelId", (object)entity.ChannelId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_LastServerId", (object)entity.LastServerId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_LastServerName", (object)entity.LastServerName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_LastLoginTime", (object)entity.LastLoginTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_LastLoginRoleId", (object)entity.LastLoginRoleId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_LastLoginRoleNickName", (object)entity.LastLoginRoleNickName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_LastLoginRoleJobId", (object)entity.LastLoginRoleJobId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
            command.Parameters.Add("@p_Id", MySqlDbType.Int32).Direction = System.Data.ParameterDirection.Output;
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync(); return Convert.ToInt32(command.Parameters["@p_Id"].Value);
        }
    }

    public async Task<int> UpdateAsync(AccountEntity entity)
    {
        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("account_Update", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("p_Id", (object)entity.Id ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("p_UserName", (object)entity.UserName ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Pwd", (object)entity.Pwd ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Mobile", (object)entity.Mobile ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Mail", (object)entity.Mail ?? DBNull.Value);
            command.Parameters.AddWithValue("p_Money", (object)entity.Money ?? DBNull.Value);
            command.Parameters.AddWithValue("p_ChannelId", (object)entity.ChannelId ?? DBNull.Value);
            command.Parameters.AddWithValue("p_LastServerId", (object)entity.LastServerId ?? DBNull.Value);
            command.Parameters.AddWithValue("p_LastServerName", (object)entity.LastServerName ?? DBNull.Value);
            command.Parameters.AddWithValue("p_LastLoginTime", (object)entity.LastLoginTime ?? DBNull.Value);
            command.Parameters.AddWithValue("p_LastLoginRoleId", (object)entity.LastLoginRoleId ?? DBNull.Value);
            command.Parameters.AddWithValue("p_LastLoginRoleNickName", (object)entity.LastLoginRoleNickName ?? DBNull.Value);
            command.Parameters.AddWithValue("p_LastLoginRoleJobId", (object)entity.LastLoginRoleJobId ?? DBNull.Value);
            command.Parameters.AddWithValue("p_CreateTime", (object)entity.CreateTime ?? DBNull.Value);
            command.Parameters.AddWithValue("p_UpdateTime", (object)entity.UpdateTime ?? DBNull.Value);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<int> UpdateFieldsAsync(AccountEntity entity, params string[] fields)
    {
        var allowedFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Status", "UserName", "Pwd", "Mobile", "Mail", "Money", "ChannelId", "LastServerId", "LastServerName", "LastLoginTime", "LastLoginRoleId", "LastLoginRoleNickName", "LastLoginRoleJobId", "CreateTime", "UpdateTime" };
        foreach (var field in fields)
        {
            if (!allowedFields.Contains(field)) throw new ArgumentException("Unknown or non-updatable field: " + field, nameof(fields));
        }
        if (fields.Length == 0) return 0;

        using (var connection = new MySqlConnection(ConnectionString))
        using (var command = new MySqlCommand("account_UpdateFields", connection) { CommandType = System.Data.CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("@p_Id", entity.Id);
            command.Parameters.AddWithValue("@p_UpdateStatus", Array.IndexOf(fields, "Status") >= 0);
            command.Parameters.AddWithValue("@p_Status", (object)entity.Status ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateUserName", Array.IndexOf(fields, "UserName") >= 0);
            command.Parameters.AddWithValue("@p_UserName", (object)entity.UserName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdatePwd", Array.IndexOf(fields, "Pwd") >= 0);
            command.Parameters.AddWithValue("@p_Pwd", (object)entity.Pwd ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateMobile", Array.IndexOf(fields, "Mobile") >= 0);
            command.Parameters.AddWithValue("@p_Mobile", (object)entity.Mobile ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateMail", Array.IndexOf(fields, "Mail") >= 0);
            command.Parameters.AddWithValue("@p_Mail", (object)entity.Mail ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateMoney", Array.IndexOf(fields, "Money") >= 0);
            command.Parameters.AddWithValue("@p_Money", (object)entity.Money ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateChannelId", Array.IndexOf(fields, "ChannelId") >= 0);
            command.Parameters.AddWithValue("@p_ChannelId", (object)entity.ChannelId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateLastServerId", Array.IndexOf(fields, "LastServerId") >= 0);
            command.Parameters.AddWithValue("@p_LastServerId", (object)entity.LastServerId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateLastServerName", Array.IndexOf(fields, "LastServerName") >= 0);
            command.Parameters.AddWithValue("@p_LastServerName", (object)entity.LastServerName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateLastLoginTime", Array.IndexOf(fields, "LastLoginTime") >= 0);
            command.Parameters.AddWithValue("@p_LastLoginTime", (object)entity.LastLoginTime ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateLastLoginRoleId", Array.IndexOf(fields, "LastLoginRoleId") >= 0);
            command.Parameters.AddWithValue("@p_LastLoginRoleId", (object)entity.LastLoginRoleId ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateLastLoginRoleNickName", Array.IndexOf(fields, "LastLoginRoleNickName") >= 0);
            command.Parameters.AddWithValue("@p_LastLoginRoleNickName", (object)entity.LastLoginRoleNickName ?? DBNull.Value);
            command.Parameters.AddWithValue("@p_UpdateLastLoginRoleJobId", Array.IndexOf(fields, "LastLoginRoleJobId") >= 0);
            command.Parameters.AddWithValue("@p_LastLoginRoleJobId", (object)entity.LastLoginRoleJobId ?? DBNull.Value);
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
        using (var command = new MySqlCommand("CALL `account_Delete`(@p_Id)", connection))
        {
            command.Parameters.AddWithValue("@p_Id", id);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
    }

    private static AccountEntity Map(MySqlDataReader reader)
    {
        int IdOrdinal = reader.GetOrdinal("Id");
        int StatusOrdinal = reader.GetOrdinal("Status");
        int UserNameOrdinal = reader.GetOrdinal("UserName");
        int PwdOrdinal = reader.GetOrdinal("Pwd");
        int MobileOrdinal = reader.GetOrdinal("Mobile");
        int MailOrdinal = reader.GetOrdinal("Mail");
        int MoneyOrdinal = reader.GetOrdinal("Money");
        int ChannelIdOrdinal = reader.GetOrdinal("ChannelId");
        int LastServerIdOrdinal = reader.GetOrdinal("LastServerId");
        int LastServerNameOrdinal = reader.GetOrdinal("LastServerName");
        int LastLoginTimeOrdinal = reader.GetOrdinal("LastLoginTime");
        int LastLoginRoleIdOrdinal = reader.GetOrdinal("LastLoginRoleId");
        int LastLoginRoleNickNameOrdinal = reader.GetOrdinal("LastLoginRoleNickName");
        int LastLoginRoleJobIdOrdinal = reader.GetOrdinal("LastLoginRoleJobId");
        int CreateTimeOrdinal = reader.GetOrdinal("CreateTime");
        int UpdateTimeOrdinal = reader.GetOrdinal("UpdateTime");

        return new AccountEntity
        {
            Id = reader.IsDBNull(IdOrdinal)
                ? default(int)
                : Convert.ToInt32(reader.GetValue(IdOrdinal)),

            Status = reader.IsDBNull(StatusOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(StatusOrdinal)),

            UserName = reader.IsDBNull(UserNameOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(UserNameOrdinal)),

            Pwd = reader.IsDBNull(PwdOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(PwdOrdinal)),

            Mobile = reader.IsDBNull(MobileOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(MobileOrdinal)),

            Mail = reader.IsDBNull(MailOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(MailOrdinal)),

            Money = reader.IsDBNull(MoneyOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(MoneyOrdinal)),

            ChannelId = reader.IsDBNull(ChannelIdOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(ChannelIdOrdinal)),

            LastServerId = reader.IsDBNull(LastServerIdOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(LastServerIdOrdinal)),

            LastServerName = reader.IsDBNull(LastServerNameOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(LastServerNameOrdinal)),

            LastLoginTime = reader.IsDBNull(LastLoginTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(LastLoginTimeOrdinal)),

            LastLoginRoleId = reader.IsDBNull(LastLoginRoleIdOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(LastLoginRoleIdOrdinal)),

            LastLoginRoleNickName = reader.IsDBNull(LastLoginRoleNickNameOrdinal)
                ? default(string)
                : Convert.ToString(reader.GetValue(LastLoginRoleNickNameOrdinal)),

            LastLoginRoleJobId = reader.IsDBNull(LastLoginRoleJobIdOrdinal)
                ? (int?)null
                : Convert.ToInt32(reader.GetValue(LastLoginRoleJobIdOrdinal)),

            CreateTime = reader.IsDBNull(CreateTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(CreateTimeOrdinal)),

            UpdateTime = reader.IsDBNull(UpdateTimeOrdinal)
                ? (DateTime?)null
                : Convert.ToDateTime(reader.GetValue(UpdateTimeOrdinal))
        };
    }
}