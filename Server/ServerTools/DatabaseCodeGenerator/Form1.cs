using System.Text;
using System.Security.Cryptography;
using System.Text.Json;
using System.Diagnostics;
using MySqlConnector;

namespace DatabaseCodeGenerator;

public partial class Form1 : Form
{
    private readonly List<TableInfo> tables = [];
    private readonly CheckedListBox tableList = new() { Dock = DockStyle.Fill, CheckOnClick = true };
    private readonly TabControl outputTabs = new() { Dock = DockStyle.Fill };
    private readonly ComboBox databaseBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly TextBox serverBox = new() { Width = 220, Text = "127.0.0.1:3306" };
    private readonly TextBox userBox = new() { Width = 220 };
    private readonly TextBox passwordBox = new() { Width = 220, UseSystemPasswordChar = true };
    private readonly CheckBox rememberCredentials = new() { Text = "记住用户名和密码", AutoSize = true };
    private readonly CheckBox addCheck = new() { Text = "Add", Checked = true, AutoSize = true };
    private readonly CheckBox updateCheck = new() { Text = "Update", Checked = true, AutoSize = true };
    private readonly CheckBox deleteCheck = new() { Text = "Delete", Checked = true, AutoSize = true };
    private readonly CheckBox getCheck = new() { Text = "GetEntity", Checked = true, AutoSize = true };
    private readonly Label status = new() { AutoSize = true, Text = "请先测试数据库连接" };
    private string? lastExportDirectory;

    public Form1()
    {
        InitializeComponent();
        BuildUi();
        LoadSavedCredentials();
    }

    private void BuildUi()
    {
        Text = "数据库代码生成工具";
        MinimumSize = new Size(1000, 650);
        Size = new Size(1200, 760);
        StartPosition = FormStartPosition.CenterScreen;

        var split = new SplitContainer { Dock = DockStyle.Fill, FixedPanel = FixedPanel.Panel1 };
        Controls.Add(split);
        void SetLeftPanelWidth()
        {
            var maximumDistance = split.ClientSize.Width - split.Panel2MinSize - split.SplitterWidth;
            if (maximumDistance > split.Panel1MinSize)
            {
                split.SplitterDistance = Math.Min(300, maximumDistance);
            }
        }

        Shown += (_, _) => BeginInvoke(SetLeftPanelWidth);
        split.SizeChanged += (_, _) => SetLeftPanelWidth();

        var left = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1 };
        split.Panel1.Controls.Add(left);
        left.Controls.Add(new Label { Text = "数据库连接", Font = new Font(Font, FontStyle.Bold), AutoSize = true });
        left.Controls.Add(new Label { Text = "服务器:端口", AutoSize = true });
        left.Controls.Add(serverBox);
        left.Controls.Add(new Label { Text = "用户名", AutoSize = true });
        left.Controls.Add(userBox);
        left.Controls.Add(new Label { Text = "密码", AutoSize = true });
        left.Controls.Add(passwordBox);
        left.Controls.Add(rememberCredentials);

        var test = new Button { Text = "测试连接", AutoSize = true };
        test.Click += async (_, _) => await TestConnection();
        left.Controls.Add(test);
        left.Controls.Add(new Label { Text = "数据库", AutoSize = true });
        left.Controls.Add(databaseBox);

        var connect = new Button { Text = "连接并读取表", AutoSize = true };
        connect.Click += async (_, _) => await LoadTables();
        left.Controls.Add(connect);
        left.Controls.Add(new Label { Text = "数据表（勾选后生成）", AutoSize = true });
        left.Controls.Add(tableList);
        left.Controls.Add(status);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        split.Panel2.Controls.Add(right);

        var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6) };
        bar.Controls.AddRange([addCheck, updateCheck, deleteCheck, getCheck]);
        var generate = new Button { Text = "生成预览", AutoSize = true };
        generate.Click += (_, _) => GeneratePreview();
        var export = new Button { Text = "导出文件…", AutoSize = true };
        export.Click += (_, _) => ExportFiles();
        var openExportFolder = new Button { Text = "打开导出文件夹", AutoSize = true };
        openExportFolder.Click += (_, _) => OpenExportFolder();
        bar.Controls.Add(generate);
        bar.Controls.Add(export);
        bar.Controls.Add(openExportFolder);
        right.Controls.Add(bar, 0, 0);

        foreach (var name in new[] { "存储过程", "Entity", "DBModel", "Cache" })
        {
            outputTabs.TabPages.Add(new TabPage(name));
        }

        foreach (TabPage page in outputTabs.TabPages)
        {
            page.Controls.Add(new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                AcceptsReturn = true,
                AcceptsTab = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 10),
                ReadOnly = true,
                Name = page.Text + "Code"
            });
        }

        right.Controls.Add(outputTabs, 0, 1);
        right.Controls.Add(status, 0, 2);
        tableList.ItemCheck += (_, _) => BeginInvoke(GeneratePreview);
    }

    private string ConnectionString(string? database = null)
    {
        var endpoint = serverBox.Text.Trim().Split(':', 2);
        return new MySqlConnectionStringBuilder
        {
            Server = endpoint[0],
            Port = endpoint.Length > 1 && uint.TryParse(endpoint[1], out var port) ? port : 3306,
            Database = database ?? "mysql",
            UserID = userBox.Text.Trim(),
            Password = passwordBox.Text,
            ConnectionTimeout = 5,
            SslMode = MySqlSslMode.Preferred
        }.ConnectionString;
    }

    private async Task TestConnection()
    {
        try
        {
            await using var connection = new MySqlConnection(ConnectionString());
            await connection.OpenAsync();
            await using var command = new MySqlCommand("SHOW DATABASES", connection);
            await using var reader = await command.ExecuteReaderAsync();
            databaseBox.Items.Clear();
            while (await reader.ReadAsync())
            {
                var name = reader.GetString(0);
                if (name is not ("information_schema" or "performance_schema" or "mysql" or "sys"))
                {
                    databaseBox.Items.Add(name);
                }
            }

            if (databaseBox.Items.Count > 0)
            {
                databaseBox.SelectedIndex = 0;
            }

            status.Text = $"连接成功，发现 {databaseBox.Items.Count} 个数据库";
            SaveCredentials();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            status.Text = "连接失败";
        }
    }

    private string CredentialsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DatabaseCodeGenerator",
        "credentials.dat");

    private void LoadSavedCredentials()
    {
        try
        {
            if (!File.Exists(CredentialsPath))
            {
                return;
            }

            var encrypted = File.ReadAllBytes(CredentialsPath);
            var json = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            var credentials = JsonSerializer.Deserialize<SavedCredentials>(json);
            if (credentials is null)
            {
                return;
            }

            userBox.Text = credentials.Username;
            passwordBox.Text = credentials.Password;
            rememberCredentials.Checked = true;
        }
        catch
        {
            // Ignore credentials that cannot be decrypted, for example after changing Windows users.
        }
    }

    private void SaveCredentials()
    {
        try
        {
            if (!rememberCredentials.Checked)
            {
                if (File.Exists(CredentialsPath))
                {
                    File.Delete(CredentialsPath);
                }

                return;
            }

            var directory = Path.GetDirectoryName(CredentialsPath)!;
            Directory.CreateDirectory(directory);
            var json = JsonSerializer.SerializeToUtf8Bytes(new SavedCredentials(userBox.Text, passwordBox.Text));
            var encrypted = ProtectedData.Protect(json, null, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(CredentialsPath, encrypted);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"无法保存登录信息：{ex.Message}", "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task LoadTables()
    {
        if (databaseBox.SelectedItem is not string database)
        {
            MessageBox.Show(this, "请先测试连接并选择数据库。");
            return;
        }

        try
        {
            await using var connection = new MySqlConnection(ConnectionString(database));
            await connection.OpenAsync();
            const string sql = "SELECT c.TABLE_NAME,c.COLUMN_NAME,c.COLUMN_TYPE,c.IS_NULLABLE,c.CHARACTER_MAXIMUM_LENGTH,c.COLUMN_KEY,c.COLUMN_COMMENT,t.TABLE_COMMENT,c.EXTRA FROM INFORMATION_SCHEMA.COLUMNS c INNER JOIN INFORMATION_SCHEMA.TABLES t ON t.TABLE_SCHEMA=c.TABLE_SCHEMA AND t.TABLE_NAME=c.TABLE_NAME WHERE c.TABLE_SCHEMA=DATABASE() ORDER BY c.TABLE_NAME,c.ORDINAL_POSITION";
            await using var command = new MySqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();
            tables.Clear();

            while (await reader.ReadAsync())
            {
                var tableName = $"{database}.{reader.GetString(0)}";
                var table = tables.FirstOrDefault(item => item.Name == tableName);
                if (table is null)
                {
                    table = new TableInfo(tableName, reader.IsDBNull(7) ? string.Empty : reader.GetString(7));
                    tables.Add(table);
                }

                table.Columns.Add(new ColumnInfo(
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3) == "YES",
                    reader.IsDBNull(4) ? null : Convert.ToInt32(reader.GetValue(4)),
                    reader.GetString(5) == "PRI",
                    reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                    !reader.IsDBNull(8) && reader.GetString(8).IndexOf("auto_increment", StringComparison.OrdinalIgnoreCase) >= 0));
            }

            tableList.Items.Clear();
            foreach (var table in tables)
            {
                tableList.Items.Add(table.Name, true);
            }

            status.Text = $"已读取 {tables.Count} 张表";
            GeneratePreview();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "读取失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private IEnumerable<TableInfo> SelectedTables() =>
        tableList.CheckedItems.Cast<string>().Select(name => tables.First(table => table.Name == name));

    private void GeneratePreview()
    {
        var selected = SelectedTables().ToList();
        SetCode("存储过程", string.Join("\r\n\r\n", selected.Select(StoredProcedures)));
        SetCode("Entity", string.Join("\r\n\r\n", selected.Select(EntityCode)));
        var dbModelPreview = string.Join("\r\n\r\n", selected.Select(DbModelCode));
        SetCode("DBModel", string.IsNullOrEmpty(dbModelPreview)
            ? BaseDbModelCode()
            : dbModelPreview + "\r\n\r\n" + BaseDbModelCode());
        var cacheModelPreview = string.Join("\r\n\r\n", selected.Select(CacheCode));
        SetCode("Cache", string.IsNullOrEmpty(cacheModelPreview)
            ? BaseCacheModelCode()
            : cacheModelPreview + "\r\n\r\n" + BaseCacheModelCode());
    }

    private void SetCode(string tab, string value)
    {
        var index = tab switch { "存储过程" => 0, "Entity" => 1, "DBModel" => 2, _ => 3 };
        ((TextBox)outputTabs.TabPages[index].Controls[0]).Text = value;
    }

    private string StoredProcedures(TableInfo tableInfo)
    {
        var rawName = tableInfo.Name.Split('.').Last();
        var quotedTable = "`" + rawName.Replace("`", "``") + "`";
        var key = tableInfo.Columns.FirstOrDefault(column => column.PrimaryKey) ?? tableInfo.Columns[0];
        var result = new StringBuilder();

        void AddProcedure(string name, IEnumerable<string> parameters, string body)
        {
            var parameterLines = parameters.ToArray();
            result.AppendLine("DELIMITER $$");
            result.AppendLine($"CREATE PROCEDURE `{rawName}_{name}`(");
            result.AppendLine(string.Join(",\r\n", parameterLines.Select(parameter => "    " + parameter)));
            result.AppendLine(")");
            result.AppendLine("BEGIN");
            result.AppendLine(body);
            result.AppendLine("END$$");
            result.AppendLine("DELIMITER ;");
            result.AppendLine();
        }

        var parameters = tableInfo.Columns.Select(column => $"IN p_{column.Name} {SqlType(column)}");
        if (addCheck.Checked)
        {
            var autoKey = tableInfo.Columns.FirstOrDefault(column => column.PrimaryKey && column.AutoIncrement);
            var insertColumns = tableInfo.Columns.Where(column => column != autoKey).ToList();
            var addParameters = insertColumns.Select(column => $"IN p_{column.Name} {SqlType(column)}").ToList();
            if (autoKey != null) addParameters.Add($"OUT p_{autoKey.Name} {SqlType(autoKey)}");
            var columns = string.Join(",\r\n        ", insertColumns.Select(column => $"`{column.Name}`"));
            var values = string.Join(",\r\n        ", insertColumns.Select(column => $"p_{column.Name}"));
            var insertBody = $"    INSERT INTO {quotedTable} (\r\n        {columns}\r\n    )\r\n    VALUES (\r\n        {values}\r\n    );" + (autoKey == null ? "" : $"\r\n    SET p_{autoKey.Name} = LAST_INSERT_ID();");
            AddProcedure("Add", addParameters,
                insertBody);
        }

        if (updateCheck.Checked)
        {
            var assignments = string.Join(",\r\n        ", tableInfo.Columns
                .Where(column => column != key)
                .Select(column => $"`{column.Name}` = p_{column.Name}"));
            AddProcedure("Update", parameters,
                $"    UPDATE {quotedTable}\r\n    SET {assignments}\r\n    WHERE `{key.Name}` = p_{key.Name};");

            var mutableColumns = tableInfo.Columns.Where(column => column != key).ToList();
            var partialParameters = new List<string> { $"IN p_{key.Name} {SqlType(key)}" };
            foreach (var column in mutableColumns)
            {
                partialParameters.Add($"IN p_Update{column.Name} BOOLEAN");
                partialParameters.Add($"IN p_{column.Name} {SqlType(column)}");
            }

            var partialAssignments = string.Join(",\r\n        ", mutableColumns.Select(column =>
                $"`{column.Name}` = IF(p_Update{column.Name}, p_{column.Name}, `{column.Name}`)"));
            AddProcedure("UpdateFields", partialParameters,
                $"    UPDATE {quotedTable}\r\n    SET {partialAssignments}\r\n    WHERE `{key.Name}` = p_{key.Name};");
        }

        if (deleteCheck.Checked)
        {
            AddProcedure("Delete", [$"IN p_{key.Name} {SqlType(key)}"],
                $"    DELETE FROM {quotedTable}\r\n    WHERE `{key.Name}` = p_{key.Name};");
        }

        if (getCheck.Checked)
        {
            AddProcedure("GetEntity", [$"IN p_{key.Name} {SqlType(key)}"],
                $"    SELECT *\r\n    FROM {quotedTable}\r\n    WHERE `{key.Name}` = p_{key.Name};");
        }

        return result.ToString();
    }

    private string EntityCode(TableInfo table) =>
        $"using System;\r\n\r\n/// <summary>\r\n/// {EscapeXmlComment(string.IsNullOrWhiteSpace(table.Comment) ? table.Name.Split('.').Last() : table.Comment)}\r\n/// </summary>\r\npublic class {ClassName(table)}Entity\r\n{{\r\n{string.Join("\r\n", table.Columns.Select(column => $"    /// <summary>\r\n    /// {EscapeXmlComment(string.IsNullOrWhiteSpace(column.Comment) ? column.Name : column.Comment)}\r\n    /// </summary>\r\n    public {CsType(column)} {SafeName(column.Name)} {{ get; set; }}"))}\r\n}}";

    private static string EscapeXmlComment(string value) => value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    private string DbModelCode(TableInfo table)
    {
        var tableName = table.Name.Split('.').Last();
        var key = table.Columns.FirstOrDefault(column => column.PrimaryKey) ?? table.Columns[0];
        var entity = ClassName(table) + "Entity";
        var autoKey = table.Columns.FirstOrDefault(column => column.PrimaryKey && column.AutoIncrement);
        var addColumns = table.Columns.Where(column => column != autoKey).ToList();
        var addBindings = string.Join("\r\n            ", addColumns.Select(column => $"command.Parameters.AddWithValue(\"@p_{column.Name}\", (object)entity.{SafeName(column.Name)} ?? DBNull.Value);"));
        var addCallArgs = string.Join(", ", addColumns.Select(column => "@p_" + column.Name).Concat(autoKey == null ? Array.Empty<string>() : new[] { "@p_" + autoKey.Name }));
        var insertReturnType = autoKey == null ? "int" : CsType(autoKey).TrimEnd('?');
        var addOutput = autoKey == null ? "" : $"command.Parameters.Add(\"@p_{autoKey.Name}\", MySqlDbType.Int32).Direction = System.Data.ParameterDirection.Output;";
        var addResult = autoKey == null ? "return await command.ExecuteNonQueryAsync();" : $"await command.ExecuteNonQueryAsync(); return Convert.To{(CsType(autoKey).Contains("long") ? "Int64" : "Int32")}(command.Parameters[\"@p_{autoKey.Name}\"].Value);";
        var updateBindings = string.Join("\r\n            ", table.Columns.Select(column => $"command.Parameters.AddWithValue(\"p_{column.Name}\", (object)entity.{SafeName(column.Name)} ?? DBNull.Value);"));
        var allowedFields = string.Join(", ", table.Columns.Where(column => column != key).Select(column => $"\"{column.Name}\""));
        var partialProcedureArgs = string.Join(", ", new[] { $"@p_{key.Name}" }.Concat(table.Columns.Where(column => column != key).SelectMany(column => new[] { $"@p_Update{column.Name}", $"@p_{column.Name}" })));
        var partialProcedureBindings = string.Join("\r\n            ", table.Columns.Where(column => column != key).Select(column => $"command.Parameters.AddWithValue(\"@p_Update{column.Name}\", Array.IndexOf(fields, \"{column.Name}\") >= 0);\r\n            command.Parameters.AddWithValue(\"@p_{column.Name}\", (object)entity.{SafeName(column.Name)} ?? DBNull.Value);"));
        var ordinals = string.Join("\r\n        ", table.Columns.Select(column => $"int {SafeName(column.Name)}Ordinal = reader.GetOrdinal(\"{column.Name}\");"));
        var mapping = string.Join(",\r\n\r\n            ", table.Columns.Select(MapAssignment));

        return $"using System;\r\nusing System.Collections.Generic;\r\nusing System.Threading.Tasks;\r\nusing MySqlConnector;\r\n\r\npublic partial class {ClassName(table)}DBModel : BaseDBModel<{entity}>\r\n{{\r\n    private static readonly Lazy<{ClassName(table)}DBModel> _instance = new Lazy<{ClassName(table)}DBModel>(() => new {ClassName(table)}DBModel());\r\n    public static {ClassName(table)}DBModel Instance {{ get {{ return _instance.Value; }} }}\r\n    public string TableName {{ get {{ return \"{tableName}\"; }} }}\r\n    private {ClassName(table)}DBModel() : base(DBConn.DBGameServer) {{ }}\r\n\r\n    public Task<List<{entity}>> GetListWithTran(string columns = \"*\", string condition = \"\", string orderby = \"{key.Name}\", bool isDesc = true, bool isAutoStatus = true, bool isEfficient = false, MySqlTransaction trans = null)\r\n    {{\r\n        return base.GetListWithTran(TableName, columns, condition, orderby, isDesc, isAutoStatus, isEfficient, trans, Map);\r\n    }}\r\n\r\n    public Task<{entity}> GetEntity(string condition, MySqlTransaction trans = null)\r\n    {{\r\n        return base.GetEntity(TableName, condition, Map, trans);\r\n    }}\r\n\r\n    public async Task<List<{entity}>> GetAllAsync()\r\n    {{\r\n        var items = new List<{entity}>();\r\n        using (var connection = new MySqlConnection(ConnectionString))\r\n        using (var command = new MySqlCommand(\"SELECT * FROM `{tableName}`\", connection))\r\n        {{\r\n            await connection.OpenAsync();\r\n            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) items.Add(Map(reader));\r\n        }}\r\n        return items;\r\n    }}\r\n\r\n    /// <summary>按主键升序分页，页号从 0 开始。</summary>\r\n    public async Task<List<{entity}>> GetPageAsync(int pageSize, int pageIndex, bool isDesc = false)\r\n    {{\r\n        if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));\r\n        if (pageIndex < 0) throw new ArgumentOutOfRangeException(nameof(pageIndex));\r\n        var items = new List<{entity}>();\r\n        using (var connection = new MySqlConnection(ConnectionString))\r\n        using (var command = new MySqlCommand(\"SELECT * FROM `{tableName}` ORDER BY `{key.Name}` \" + (isDesc ? \"DESC\" : \"ASC\") + \" LIMIT @pageSize OFFSET @offset\", connection))\r\n        {{\r\n            command.Parameters.AddWithValue(\"@pageSize\", pageSize);\r\n            command.Parameters.AddWithValue(\"@offset\", (long)pageSize * pageIndex);\r\n            await connection.OpenAsync();\r\n            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) items.Add(Map(reader));\r\n        }}\r\n        return items;\r\n    }}\r\n\r\n    public async Task<{entity}> GetByIdAsync({CsType(key)} id)\r\n    {{\r\n        using (var connection = new MySqlConnection(ConnectionString))\r\n        using (var command = new MySqlCommand(\"CALL `{tableName}_GetEntity`(@p_{key.Name})\", connection))\r\n        {{\r\n            command.Parameters.AddWithValue(\"@p_{key.Name}\", id);\r\n            await connection.OpenAsync();\r\n            using (var reader = await command.ExecuteReaderAsync()) return await reader.ReadAsync() ? Map(reader) : null;\r\n        }}\r\n    }}\r\n\r\n    public async Task<{insertReturnType}> InsertAsync({entity} entity)\r\n    {{\r\n        using (var connection = new MySqlConnection(ConnectionString))\r\n        using (var command = new MySqlCommand(\"{tableName}_Add\", connection) {{ CommandType = System.Data.CommandType.StoredProcedure }})\r\n        {{\r\n            {addBindings}\r\n            {addOutput}\r\n            await connection.OpenAsync();\r\n            {addResult}\r\n        }}\r\n    }}\r\n\r\n    public async Task<int> UpdateAsync({entity} entity)\r\n    {{\r\n        using (var connection = new MySqlConnection(ConnectionString))\r\n        using (var command = new MySqlCommand(\"{tableName}_Update\", connection) {{ CommandType = System.Data.CommandType.StoredProcedure }})\r\n        {{\r\n            {updateBindings}\r\n            await connection.OpenAsync();\r\n            return await command.ExecuteNonQueryAsync();\r\n        }}\r\n    }}\r\n\r\n    public async Task<int> UpdateFieldsAsync({entity} entity, params string[] fields)\r\n    {{\r\n        var allowedFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {{ {allowedFields} }};\r\n        foreach (var field in fields)\r\n        {{\r\n            if (!allowedFields.Contains(field)) throw new ArgumentException(\"Unknown or non-updatable field: \" + field, nameof(fields));\r\n        }}\r\n        if (fields.Length == 0) return 0;\r\n\r\n        using (var connection = new MySqlConnection(ConnectionString))\r\n        using (var command = new MySqlCommand(\"{tableName}_UpdateFields\", connection) {{ CommandType = System.Data.CommandType.StoredProcedure }})\r\n        {{\r\n            command.Parameters.AddWithValue(\"@p_{key.Name}\", entity.{SafeName(key.Name)});\r\n            {partialProcedureBindings}\r\n            await connection.OpenAsync();\r\n            return await command.ExecuteNonQueryAsync();\r\n        }}\r\n    }}\r\n\r\n    public async Task<int> DeleteAsync({CsType(key)} id)\r\n    {{\r\n        using (var connection = new MySqlConnection(ConnectionString))\r\n        using (var command = new MySqlCommand(\"CALL `{tableName}_Delete`(@p_{key.Name})\", connection))\r\n        {{\r\n            command.Parameters.AddWithValue(\"@p_{key.Name}\", id);\r\n            await connection.OpenAsync();\r\n            return await command.ExecuteNonQueryAsync();\r\n        }}\r\n    }}\r\n\r\n    private static {entity} Map(MySqlDataReader reader)\r\n    {{\r\n        {ordinals}\r\n\r\n        return new {entity}\r\n        {{\r\n            {mapping}\r\n        }};\r\n    }}\r\n}}";
    }

    private string MapAssignment(ColumnInfo column)
    {
        var property = SafeName(column.Name);
        var ordinal = property + "Ordinal";
        var type = CsType(column);
        var nullableType = type.EndsWith("?") ? type : null;
        var valueType = nullableType is null ? type : type[..^1];
        var nullValue = nullableType is null ? $"default({type})" : $"({type})null";
        var conversion = column.Type.ToLowerInvariant() switch
        {
            "tinyint" or "bit" => $"Convert.ToInt32(reader.GetValue({ordinal})) != 0",
            "int" or "integer" or "mediumint" or "smallint" or "bigint" => $"Convert.To{(valueType == "long" ? "Int64" : valueType == "short" ? "Int16" : "Int32")}(reader.GetValue({ordinal}))",
            "datetime" or "timestamp" or "date" or "time" or "year" => $"Convert.ToDateTime(reader.GetValue({ordinal}))",
            "float" => $"Convert.ToSingle(reader.GetValue({ordinal}))",
            "double" => $"Convert.ToDouble(reader.GetValue({ordinal}))",
            "decimal" or "numeric" => $"Convert.ToDecimal(reader.GetValue({ordinal}))",
            _ => $"Convert.ToString(reader.GetValue({ordinal}))"
        };
        if ((column.Type.Equals("tinyint", StringComparison.OrdinalIgnoreCase) || column.Type.Equals("bit", StringComparison.OrdinalIgnoreCase)) && column.Nullable)
        {
            nullValue = "(bool?)null";
        }

        return $"{property} = reader.IsDBNull({ordinal})\r\n                ? {nullValue}\r\n                : {conversion}";
    }

    private string CacheCode(TableInfo table)
    {
        var entity = ClassName(table) + "Entity";
        var key = table.Columns.FirstOrDefault(column => column.PrimaryKey) ?? table.Columns[0];
        return $"using StackExchange.Redis;\r\n\r\npublic partial class {ClassName(table)}CacheModel : BaseCacheModel<{entity}, {CsType(key)}>\r\n{{\r\n    public {ClassName(table)}CacheModel(IDatabase redis) : base(redis, {ClassName(table)}DBModel.Instance, \"{table.Name.Split('.').Last()}:\") {{ }}\r\n}}";
    }

    private string BaseCacheModelCode() =>
        "using System;\r\nusing System.Threading.Tasks;\r\nusing Newtonsoft.Json;\r\nusing StackExchange.Redis;\r\n\r\npublic abstract class BaseCacheModel<TEntity, TKey>\r\n{\r\n    private readonly IDatabase _redis;\r\n    private readonly string _keyPrefix;\r\n    protected BaseDBModel<TEntity> DBModel { get; private set; }\r\n\r\n    protected BaseCacheModel(IDatabase redis, BaseDBModel<TEntity> dbModel, string keyPrefix)\r\n    {\r\n        _redis = redis ?? throw new ArgumentNullException(nameof(redis));\r\n        DBModel = dbModel ?? throw new ArgumentNullException(nameof(dbModel));\r\n        _keyPrefix = keyPrefix;\r\n    }\r\n\r\n    public async Task<TEntity> GetAsync(TKey id)\r\n    {\r\n        var json = await _redis.StringGetAsync(_keyPrefix + id);\r\n        return json.IsNullOrEmpty ? default(TEntity) : JsonConvert.DeserializeObject<TEntity>(json);\r\n    }\r\n\r\n    public Task<bool> SetAsync(TKey id, TEntity value, TimeSpan? expiry = null)\r\n    {\r\n        var redisExpiry = expiry.HasValue ? new Expiration(expiry.Value) : default(Expiration);\r\n        return _redis.StringSetAsync(_keyPrefix + id, JsonConvert.SerializeObject(value), redisExpiry);\r\n    }\r\n\r\n    public Task<bool> DeleteAsync(TKey id)\r\n    {\r\n        return _redis.KeyDeleteAsync(_keyPrefix + id);\r\n    }\r\n}";

    private string BaseDbModelCode() =>
        "using System;\r\nusing System.Collections.Generic;\r\nusing System.Threading.Tasks;\r\nusing MySqlConnector;\r\n\r\npublic abstract class BaseDBModel<TEntity>\r\n{\r\n    protected string ConnectionString { get; private set; }\r\n\r\n    protected BaseDBModel(string connectionString)\r\n    {\r\n        ConnectionString = connectionString;\r\n    }\r\n\r\n    /// <summary>\r\n    /// 查询多条数据（支持在事务中查询）\r\n    /// </summary>\r\n    public async Task<List<TEntity>> GetListWithTran(string tableName, string columns = \"*\", string condition = \"\", string orderby = \"Id\", bool isDesc = true, bool isAutoStatus = true, bool isEfficient = false, MySqlTransaction trans = null, Func<MySqlDataReader, TEntity> map = null)\r\n    {\r\n        if (map == null) throw new ArgumentNullException(nameof(map));\r\n        var sql = \"SELECT \" + columns + \" FROM `\" + tableName + \"`\";\r\n        if (!string.IsNullOrWhiteSpace(condition)) sql += \" WHERE \" + condition;\r\n        if (!string.IsNullOrWhiteSpace(orderby)) sql += \" ORDER BY `\" + orderby + \"` \" + (isDesc ? \"DESC\" : \"ASC\");\r\n        var result = new List<TEntity>();\r\n        if (trans != null)\r\n        {\r\n            using (var command = new MySqlCommand(sql, trans.Connection, trans))\r\n            using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) result.Add(map(reader));\r\n        }\r\n        else\r\n        {\r\n            using (var connection = new MySqlConnection(ConnectionString))\r\n            using (var command = new MySqlCommand(sql, connection))\r\n            {\r\n                await connection.OpenAsync();\r\n                using (var reader = await command.ExecuteReaderAsync()) while (await reader.ReadAsync()) result.Add(map(reader));\r\n            }\r\n        }\r\n        return result;\r\n    }\r\n\r\n    /// <summary>\r\n    /// 查询单条数据（支持在事务中查询）\r\n    /// </summary>\r\n    public async Task<TEntity> GetEntity(string tableName, string condition, Func<MySqlDataReader, TEntity> map, MySqlTransaction trans = null)\r\n    {\r\n        if (map == null) throw new ArgumentNullException(nameof(map));\r\n        var sql = \"SELECT * FROM `\" + tableName + \"`\";\r\n        if (!string.IsNullOrWhiteSpace(condition)) sql += \" WHERE \" + condition;\r\n        sql += \" LIMIT 1\";\r\n        if (trans != null)\r\n        {\r\n            using (var command = new MySqlCommand(sql, trans.Connection, trans))\r\n            using (var reader = await command.ExecuteReaderAsync()) return await reader.ReadAsync() ? map(reader) : default(TEntity);\r\n        }\r\n        using (var connection = new MySqlConnection(ConnectionString))\r\n        using (var query = new MySqlCommand(sql, connection))\r\n        {\r\n            await connection.OpenAsync();\r\n            using (var reader = await query.ExecuteReaderAsync()) return await reader.ReadAsync() ? map(reader) : default(TEntity);\r\n        }\r\n    }\r\n}";

    private string ClassName(TableInfo table) => string.Concat(table.Name.Split('.').Last()
        .Split('_', '-').Select(part => part.Length == 0 ? "" : char.ToUpperInvariant(part[0]) + part[1..]));

    private string SafeName(string name) => name.Length == 0 ? "Value" : char.ToUpperInvariant(name[0]) + name[1..];

    private string CsType(ColumnInfo column) => column.Type.ToLowerInvariant() switch
    {
        "int" or "integer" or "mediumint" => column.Nullable ? "int?" : "int",
        "bigint" => column.Nullable ? "long?" : "long",
        "smallint" => column.Nullable ? "short?" : "short",
        "tinyint" or "bit" => column.Nullable ? "bool?" : "bool",
        "decimal" or "numeric" => column.Nullable ? "decimal?" : "decimal",
        "float" => column.Nullable ? "float?" : "float",
        "double" => column.Nullable ? "double?" : "double",
        "date" or "datetime" or "timestamp" or "time" or "year" => column.Nullable ? "DateTime?" : "DateTime",
        "binary" or "varbinary" or "blob" or "tinyblob" or "mediumblob" or "longblob" => "byte[]",
        _ => "string"
    };

    private string SqlType(ColumnInfo column)
    {
        var openParen = column.Type.IndexOf('(');
        return openParen < 0 ? column.Type.ToLowerInvariant() : column.Type.ToLowerInvariant();
    }

    private void ExportFiles()
    {
        var utf8WithoutBom = new UTF8Encoding(false);
        using var dialog = new FolderBrowserDialog { Description = "选择代码导出目录" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var selected = SelectedTables().ToList();
        if (selected.Count == 0)
        {
            return;
        }

        File.WriteAllText(Path.Combine(dialog.SelectedPath, "BaseDBModel.cs"), BaseDbModelCode(), utf8WithoutBom);
        File.WriteAllText(Path.Combine(dialog.SelectedPath, "BaseCacheModel.cs"), BaseCacheModelCode(), utf8WithoutBom);
        foreach (var table in selected)
        {
            var name = ClassName(table);
            File.WriteAllText(Path.Combine(dialog.SelectedPath, name + "Entity.cs"), EntityCode(table), utf8WithoutBom);
            File.WriteAllText(Path.Combine(dialog.SelectedPath, name + "DBModel.cs"), DbModelCode(table), utf8WithoutBom);
            File.WriteAllText(Path.Combine(dialog.SelectedPath, name + "CacheModel.cs"), CacheCode(table), utf8WithoutBom);
            File.WriteAllText(Path.Combine(dialog.SelectedPath, name + "Procedures.sql"), StoredProcedures(table), utf8WithoutBom);
        }

        lastExportDirectory = dialog.SelectedPath;
        status.Text = $"已导出 {selected.Count} 张表的代码";
    }

    private void OpenExportFolder()
    {
        if (string.IsNullOrWhiteSpace(lastExportDirectory) || !Directory.Exists(lastExportDirectory))
        {
            MessageBox.Show(this, "还没有导出目录，请先导出文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = lastExportDirectory,
            UseShellExecute = true
        });
    }

    private sealed class TableInfo(string name, string comment)
    {
        public string Name { get; } = name;
        public string Comment { get; } = comment;
        public List<ColumnInfo> Columns { get; } = [];
    }

    private sealed record ColumnInfo(string Name, string Type, bool Nullable, int? Length, bool PrimaryKey, string Comment, bool AutoIncrement);
    private sealed record SavedCredentials(string Username, string Password);
}
