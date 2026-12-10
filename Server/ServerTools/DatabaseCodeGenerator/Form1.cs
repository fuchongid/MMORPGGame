using System.Text;
using System.Security.Cryptography;
using System.Text.Json;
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
        bar.Controls.Add(generate);
        bar.Controls.Add(export);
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
            const string sql = "SELECT TABLE_NAME,COLUMN_NAME,COLUMN_TYPE,IS_NULLABLE,CHARACTER_MAXIMUM_LENGTH,COLUMN_KEY FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA=DATABASE() ORDER BY TABLE_NAME,ORDINAL_POSITION";
            await using var command = new MySqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();
            tables.Clear();

            while (await reader.ReadAsync())
            {
                var tableName = $"{database}.{reader.GetString(0)}";
                var table = tables.FirstOrDefault(item => item.Name == tableName);
                if (table is null)
                {
                    table = new TableInfo(tableName);
                    tables.Add(table);
                }

                table.Columns.Add(new ColumnInfo(
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3) == "YES",
                    reader.IsDBNull(4) ? null : Convert.ToInt32(reader.GetValue(4)),
                    reader.GetString(5) == "PRI"));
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
        SetCode("DBModel", string.Join("\r\n\r\n", selected.Select(DbModelCode)));
        SetCode("Cache", string.Join("\r\n\r\n", selected.Select(CacheCode)));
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
            var columns = string.Join(",\r\n        ", tableInfo.Columns.Select(column => $"`{column.Name}`"));
            var values = string.Join(",\r\n        ", tableInfo.Columns.Select(column => $"p_{column.Name}"));
            AddProcedure("Add", parameters,
                $"    INSERT INTO {quotedTable} (\r\n        {columns}\r\n    )\r\n    VALUES (\r\n        {values}\r\n    );");
        }

        if (updateCheck.Checked)
        {
            var assignments = string.Join(",\r\n        ", tableInfo.Columns
                .Where(column => column != key)
                .Select(column => $"`{column.Name}` = p_{column.Name}"));
            AddProcedure("Update", parameters,
                $"    UPDATE {quotedTable}\r\n    SET {assignments}\r\n    WHERE `{key.Name}` = p_{key.Name};");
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
        $"public class {ClassName(table)}\r\n{{\r\n{string.Join("\r\n", table.Columns.Select(column => $"    public {CsType(column)} {SafeName(column.Name)} {{ get; set; }}"))}\r\n}}";

    private string DbModelCode(TableInfo table) =>
        $"public static class {ClassName(table)}DbModel\r\n{{\r\n    public const string TableName = \"{table.Name.Split('.').Last()}\";\r\n\r\n    public const string SelectAll =\r\n        \"SELECT * FROM `{table.Name.Split('.').Last()}`\";\r\n}}";

    private string CacheCode(TableInfo table) =>
        $"public sealed class {ClassName(table)}Cache\r\n{{\r\n    private readonly Dictionary<string, {ClassName(table)}> _items = new();\r\n\r\n    public {ClassName(table)}? Get(string key)\r\n    {{\r\n        return _items.TryGetValue(key, out var value) ? value : null;\r\n    }}\r\n\r\n    public void Set(string key, {ClassName(table)} value)\r\n    {{\r\n        _items[key] = value;\r\n    }}\r\n\r\n    public bool Remove(string key)\r\n    {{\r\n        return _items.Remove(key);\r\n    }}\r\n}}";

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
        "binary" or "varbinary" or "blob" or "tinyblob" or "mediumblob" or "longblob" => "byte[]?",
        _ => "string?"
    };

    private string SqlType(ColumnInfo column)
    {
        var openParen = column.Type.IndexOf('(');
        return openParen < 0 ? column.Type.ToLowerInvariant() : column.Type.ToLowerInvariant();
    }

    private void ExportFiles()
    {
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

        foreach (var table in selected)
        {
            var name = ClassName(table);
            File.WriteAllText(Path.Combine(dialog.SelectedPath, name + ".Entity.cs"), EntityCode(table), Encoding.UTF8);
            File.WriteAllText(Path.Combine(dialog.SelectedPath, name + ".DBModel.cs"), DbModelCode(table), Encoding.UTF8);
            File.WriteAllText(Path.Combine(dialog.SelectedPath, name + ".Cache.cs"), CacheCode(table), Encoding.UTF8);
            File.WriteAllText(Path.Combine(dialog.SelectedPath, name + ".Procedures.sql"), StoredProcedures(table), Encoding.UTF8);
        }

        status.Text = $"已导出 {selected.Count} 张表的代码";
    }

    private sealed class TableInfo(string name)
    {
        public string Name { get; } = name;
        public List<ColumnInfo> Columns { get; } = [];
    }

    private sealed record ColumnInfo(string Name, string Type, bool Nullable, int? Length, bool PrimaryKey);
    private sealed record SavedCredentials(string Username, string Password);
}
