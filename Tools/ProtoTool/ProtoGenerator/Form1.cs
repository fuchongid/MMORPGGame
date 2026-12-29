using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace ProtoGenerator
{
    public partial class Form1 : Form
    {
        private List<ProtoModule> m_Modules;
        private Proto m_CurrentProto;
        bool loading;
        private bool batchGenerating;
        private bool batchValidationFailed;
        public Form1()
        {
            InitializeComponent();
            LoadData();
            RefreshTree();
        }

        private void tree_AfterSelect(object sender, TreeViewEventArgs e) => SelectNode(e.Node);
        private void grid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (grid.IsCurrentCellDirty)
            {
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loading || e.RowIndex < 0)
            {
                return;
            }

            if (e.ColumnIndex != 0) return;

            var cell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (!string.Equals(Convert.ToString(cell.Value), "自定义", StringComparison.Ordinal))
            {
                return;
            }

            string typeName = PromptForCustomType();
            if (string.IsNullOrWhiteSpace(typeName))
            {
                cell.Value = null;
                return;
            }

            typeName = typeName.Trim();
            var typeColumn = (DataGridViewComboBoxColumn)grid.Columns[0];
            if (!typeColumn.Items.Contains(typeName))
            {
                typeColumn.Items.Add(typeName);
            }
            cell.Value = typeName;
        }

        private string PromptForCustomType()
        {
            using (var dialog = new Form())
            using (var label = new Label())
            using (var textBox = new TextBox())
            using (var okButton = new Button())
            using (var cancelButton = new Button())
            {
                dialog.Text = "输入自定义类型";
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.ClientSize = new Size(340, 112);
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                label.Text = "请输入字段类型名称：";
                label.SetBounds(12, 12, 310, 20);
                textBox.SetBounds(12, 36, 310, 23);
                okButton.Text = "确定";
                okButton.DialogResult = DialogResult.OK;
                okButton.SetBounds(166, 72, 75, 26);
                cancelButton.Text = "取消";
                cancelButton.DialogResult = DialogResult.Cancel;
                cancelButton.SetBounds(247, 72, 75, 26);
                dialog.Controls.AddRange(new Control[] { label, textBox, okButton, cancelButton });
                dialog.AcceptButton = okButton;
                dialog.CancelButton = cancelButton;
                return dialog.ShowDialog(this) == DialogResult.OK ? textBox.Text : null;
            }
        }

        private void grid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            var row = e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count
                ? grid.Rows[e.RowIndex]
                : null;
            string fieldName = row == null ? "（未知字段）" : Convert.ToString(row.Cells[1].Value);
            string fieldType = row == null ? "（未知类型）" : Convert.ToString(row.Cells[0].Value);
            if (string.IsNullOrWhiteSpace(fieldName)) fieldName = "（未填写字段名）";
            if (string.IsNullOrWhiteSpace(fieldType)) fieldType = "（未填写类型）";

            string message = string.Format(
                "字段数据有问题：第 {0} 行\n字段名称：{1}\n字段类型：{2}\n错误信息：{3}",
                e.RowIndex + 1,
                fieldName,
                fieldType,
                e.Exception == null ? "字段值与下拉框选项不匹配。" : e.Exception.Message);
            MessageBox.Show(this, message, "字段数据错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            // Show the field-specific message above instead of the generic grid dialog.
            e.ThrowException = false;
        }
        private void tree_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            var module = e.Node.Tag as ProtoModule;
            if (module == null) return;
            if (string.IsNullOrWhiteSpace(e.Label))
            {
                e.CancelEdit = true;
                return;
            }

            module.Name = e.Label.Trim();
            Persist();
        }
        private void addModuleButton_Click(object sender, EventArgs e)
        {
            m_Modules.Add(new ProtoModule());
            Persist();
            RefreshTree();
        }
        private void deleteModuleButton_Click(object sender, EventArgs e) => DeleteModule();
        private void addProtoButton_Click(object sender, EventArgs e) => AddProto();
        private void moveModuleUpButton_Click(object sender, EventArgs e) => MoveModule(-1);
        private void moveModuleDownButton_Click(object sender, EventArgs e) => MoveModule(1);
        private void saveProtoButton_Click(object sender, EventArgs e) => SaveProto();
        private void deleteProtoButton_Click(object sender, EventArgs e) => DeleteProto();
        private void moveFieldUpButton_Click(object sender, EventArgs e) => MoveField(-1);
        private void moveFieldDownButton_Click(object sender, EventArgs e) => MoveField(1);
        private void deleteFieldButton_Click(object sender, EventArgs e) => DeleteField();
        private void previewButton_Click(object sender, EventArgs e) => Preview();

        void AddLabel(Control p, string t, int c, int r)
        {
            var label = new Label { Text = t, TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill };
            ((TableLayoutPanel)p).Controls.Add(label, c, r);
        }
        void AddButton(Control p, string t, Action a)
        {
            var b = new Button { Text = t, AutoSize = true, Margin = new Padding(4) };
            b.Click += (s, e) => a();
            p.Controls.Add(b);
        }

        void LoadData()
        {
            DataMgr.Instance.LoadData();
            m_Modules = DataMgr.Instance.Modules;
            if (!m_Modules.Any())
            {
                m_Modules.Add(new ProtoModule { Name = "测试", Protos = new List<Proto> { new Proto { Id = 999999, EnName = "Test", CnName = "测试协议" } } });
                Persist();
            }
        }
        void Persist()
        {
            DataMgr.Instance.Persist();
        }
        
        void RefreshTree()
        {
            tree.Nodes.Clear();
            foreach (var m in m_Modules)
            {
                var n = tree.Nodes.Add(m.Name);
                n.Tag = m;
                foreach (var p in m.Protos)
                {
                    var c = n.Nodes.Add("(" + p.Id + ") " + p.CnName);
                    c.Tag = p;
                }
                n.Expand();
            }
        }
        void SelectNode(TreeNode n)
        {
            m_CurrentProto = n.Tag as Proto;
            if (m_CurrentProto == null) return;
            loading = true;
            id.Text = m_CurrentProto.Id.ToString();
            en.Text = m_CurrentProto.EnName;
            zh.Text = m_CurrentProto.CnName;
            desc.Text = m_CurrentProto.Description;
            grid.Rows.Clear();
            var typeColumn = (DataGridViewComboBoxColumn)grid.Columns[0];
            //var missingTypeMessages = new List<string>();
            int fieldRowNumber = 0;
            foreach (var f in m_CurrentProto.Fields)
            {
                fieldRowNumber++;
                if (!string.IsNullOrWhiteSpace(f.Type) && !typeColumn.Items.Contains(f.Type))
                {
                    typeColumn.Items.Add(f.Type);
                    //missingTypeMessages.Add(string.Format("第 {0} 行：字段“{1}”的类型“{2}”不在预设类型中，请自行修改。", fieldRowNumber, f.Name, f.Type));
                }

                grid.Rows.Add(f.Type, f.Name, f.Description, f.Repeated, f.LoopCount, f.Condition, f.IsResult, f.Parent);
            }
            loading = false;

            //if (missingTypeMessages.Count > 0)
            //{
            //    MessageBox.Show(
            //        this,
            //        string.Join(Environment.NewLine, missingTypeMessages),
            //        "发现未预设的字段类型",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Warning);
            //}
        }
        ProtoModule SelectedModule()
        {
            return tree.SelectedNode?.Tag as ProtoModule ?? tree.SelectedNode?.Parent?.Tag as ProtoModule;
        }
        void AddProto()
        {
            var m = SelectedModule();
            if (m == null)
            {
                MessageBox.Show("请先选择模块");
                return;
            }
            var p = new Proto { Id = m.Protos.Count == 0 ? 1001 : m.Protos.Max(x => x.Id) + 1, EnName = "NewProto", CnName = "新协议" };
            m.Protos.Add(p);
            Persist();
            RefreshTree();
            SelectNode(tree.Nodes.Cast<TreeNode>().SelectMany(x => x.Nodes.Cast<TreeNode>()).First(x => x.Tag == p));
        }
        void SaveProto(bool showMessage = true)
        {
            if (m_CurrentProto == null) return;
            int n;
            if (!int.TryParse(id.Text, out n))
            {
                MessageBox.Show("协议编号必须是数字");
                return;
            }
            m_CurrentProto.Id = n;
            m_CurrentProto.EnName = en.Text;
            m_CurrentProto.CnName = zh.Text;
            m_CurrentProto.Description = desc.Text;
            m_CurrentProto.Fields = grid.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow && r.Cells[1].Value != null).Select(r => new ProtoField { Type = Convert.ToString(r.Cells[0].Value), Name = Convert.ToString(r.Cells[1].Value), Description = Convert.ToString(r.Cells[2].Value), Repeated = Convert.ToBoolean(r.Cells[3].Value ?? false), LoopCount = Convert.ToString(r.Cells[4].Value), Condition = Convert.ToString(r.Cells[5].Value), IsResult = Convert.ToBoolean(r.Cells[6].Value ?? false), Parent = Convert.ToString(r.Cells[7].Value) }).ToList();
            Persist();
            RefreshTree();
            if (showMessage) MessageBox.Show("协议已保存");
        }
        void DeleteProto()
        {
            var m = SelectedModule();
            if (m_CurrentProto != null && m != null && MessageBox.Show("删除当前协议？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                m.Protos.Remove(m_CurrentProto);
                m_CurrentProto = null;
                Persist();
                RefreshTree();
            }
        }
        void DeleteModule()
        {
            var m = SelectedModule();
            if (m != null)
            {
                m_Modules.Remove(m);
                Persist();
                RefreshTree();
            }
        }

        void MoveModule(int d)
        {
            var m = SelectedModule();
            if (m == null) return;
            int i = m_Modules.IndexOf(m), j = i + d;
            if (j < 0 || j >= m_Modules.Count) return;
            m_Modules.RemoveAt(i);
            m_Modules.Insert(j, m);
            RefreshTree();
            Persist();
        }
        void MoveField(int d)
        {
            int sourceIndex = grid.CurrentCell?.RowIndex ?? -1;
            int targetIndex = sourceIndex + d;
            if (sourceIndex < 0 || targetIndex < 0 || targetIndex >= grid.Rows.Count - 1)
            {
                return;
            }

            int columnIndex = grid.CurrentCell.ColumnIndex;
            object[] values = grid.Rows[sourceIndex].Cells
                .Cast<DataGridViewCell>()
                .Select(cell => cell.Value)
                .ToArray();

            grid.Rows.RemoveAt(sourceIndex);
            grid.Rows.Insert(targetIndex, values);

            // Keep focus on the row that moved, at its new position.
            grid.ClearSelection();
            grid.Rows[targetIndex].Selected = true;
            grid.CurrentCell = grid.Rows[targetIndex].Cells[columnIndex];
        }
        void DeleteField()
        {
            if (grid.CurrentRow != null && !grid.CurrentRow.IsNewRow)
                grid.Rows.RemoveAt(grid.CurrentRow.Index);
        }
        void Preview()
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");

            var rows = grid.Rows
                .Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .Where(row => !string.IsNullOrWhiteSpace(Convert.ToString(row.Cells[0].Value)))
                .Where(row => !string.IsNullOrWhiteSpace(Convert.ToString(row.Cells[1].Value)))
                .ToList();

            // 先输出普通字段和作为判断条件的 bool 字段
            foreach (var row in rows)
            {
                string type = Convert.ToString(row.Cells[0].Value);
                string name = Convert.ToString(row.Cells[1].Value);
                string description = Convert.ToString(row.Cells[2].Value);
                string parentBool = Convert.ToString(row.Cells[5].Value);
                string loopParent = Convert.ToString(row.Cells[4].Value);
                string customParent = Convert.ToString(row.Cells[7].Value);

                if (string.IsNullOrWhiteSpace(parentBool)
                    && string.IsNullOrWhiteSpace(loopParent)
                    && string.IsNullOrWhiteSpace(customParent))
                {
                    AppendField(sb, type, name, description, 1);

                    var customChildren = rows.Where(child => string.Equals(
                        Convert.ToString(child.Cells[7].Value), type, StringComparison.OrdinalIgnoreCase));
                    foreach (var child in customChildren)
                    {
                        AppendField(
                            sb,
                            Convert.ToString(child.Cells[0].Value),
                            Convert.ToString(child.Cells[1].Value),
                            Convert.ToString(child.Cells[2].Value),
                            2);
                    }

                    if (Convert.ToBoolean(row.Cells[3].Value ?? false))
                    {
                        var loopChildren = rows.Where(child => string.Equals(
                            Convert.ToString(child.Cells[4].Value), name, StringComparison.OrdinalIgnoreCase));
                        if (loopChildren.Any())
                        {
                            sb.AppendFormat("\tfor (int i = 0; i < {0}; i++)\r\n", name);
                            sb.AppendLine("\t{");
                            foreach (var child in loopChildren)
                            {
                                AppendField(sb, Convert.ToString(child.Cells[0].Value), Convert.ToString(child.Cells[1].Value), Convert.ToString(child.Cells[2].Value), 2);
                            }
                            sb.AppendLine("\t}");
                        }
                    }
                }
            }

            // 按“隶属于布尔”分组，生成 if / else 分支
            var boolGroups = rows
                .Where(row => !string.IsNullOrWhiteSpace(Convert.ToString(row.Cells[5].Value)))
                .GroupBy(row => Convert.ToString(row.Cells[5].Value));

            foreach (var group in boolGroups)
            {
                string boolName = group.Key;

                var boolRow = rows.FirstOrDefault(row =>
                    string.Equals(
                        Convert.ToString(row.Cells[1].Value),
                        boolName,
                        StringComparison.OrdinalIgnoreCase));

                if (boolRow == null)
                {
                    continue;
                }

                string trueName = null;
                string falseName = null;

                foreach (var row in group)
                {
                    bool isResult = Convert.ToBoolean(row.Cells[6].Value ?? false);
                    string fieldName = Convert.ToString(row.Cells[1].Value);

                    if (isResult)
                    {
                        trueName = fieldName;
                    }
                    else
                    {
                        falseName = fieldName;
                    }
                }

                sb.AppendLine();
                sb.Append("\tif (").Append(boolName).AppendLine(")");
                sb.AppendLine("\t{");

                foreach (var row in group)
                {
                    bool isResult = Convert.ToBoolean(row.Cells[6].Value ?? false);
                    if (isResult)
                    {
                        AppendField(
                            sb,
                            Convert.ToString(row.Cells[0].Value),
                            Convert.ToString(row.Cells[1].Value),
                            Convert.ToString(row.Cells[2].Value),
                            2);
                    }
                }

                sb.AppendLine("\t}");
                sb.AppendLine("\telse");
                sb.AppendLine("\t{");

                foreach (var row in group)
                {
                    bool isResult = Convert.ToBoolean(row.Cells[6].Value ?? false);
                    if (!isResult)
                    {
                        AppendField(
                            sb,
                            Convert.ToString(row.Cells[0].Value),
                            Convert.ToString(row.Cells[1].Value),
                            Convert.ToString(row.Cells[2].Value),
                            2);
                    }
                }

                sb.AppendLine("\t}");
            }

            sb.AppendLine("}");
            preview.Text = sb.ToString();
        }

        //单个属性行添加
        void AppendField(StringBuilder sb, string type, string name, string description, int indentLevel)
        {
            sb.Append('\t', indentLevel)
                .Append(type)
                .Append(' ')
                .Append(name)
                .Append(';');

            if (!string.IsNullOrWhiteSpace(description))
            {
                sb.Append("  //").Append(description);
            }

            sb.AppendLine();
        }

        /// <summary>
        /// 获取属于这个bool项的所有属性
        /// </summary>
        /// <param name="gridViewRowList"></param>
        /// <param name="attEnBoolName"></param>
        /// <param name="boolResult"></param>
        /// <returns></returns>
        private List<DataGridViewRow> GetListGridByBoolName(DataGridViewRowCollection gridViewRowList, string attEnBoolName, bool boolResult)
        {
            List<DataGridViewRow> resultList = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in grid.Rows)
            {
                //当前参数隶属于哪个bool类型(当这个bool类型为 boolResult 这个值的时候就会使用这个参数，否则不使用)
                string name = Convert.ToString(row.Cells[5].Value);
                bool result = Convert.ToBoolean(row.Cells[6].Value);
                if (attEnBoolName == name && result == boolResult)
                {
                    resultList.Add(row);
                }
            }
            return resultList;
        }

        private void btnCreateCode_Click(object sender, EventArgs e)
        {
            //选中的协议
            if (m_CurrentProto == null) 
                return;

            //生成协议代码前先保存协议
            if (!batchGenerating) SaveProto(false);

            //test
            var path = string.Format("{0}CreateProto", Application.StartupPath);
            //判断Create文件夹是否存在,不存在则创建
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }


            StringBuilder sbr = new StringBuilder();

            //文件模版写入
            sbr.Append("using System.Collections.Generic;\r\n\r\n");
            sbr.Append("\r\n");
            sbr.Append("/// <summary>\r\n");
            sbr.Append(string.Format("/// {0}协议\r\n", m_CurrentProto.CnName));
            sbr.Append("/// <summary>\r\n");
            sbr.Append(string.Format("public struct {0}Proto : IProto\r\n", m_CurrentProto.EnName));
            sbr.Append("{\r\n");
            sbr.Append("\t/// <summary>\r\n");
            sbr.Append("\t/// 协议ID\r\n");
            sbr.Append("\t/// </summary>\r\n");
            sbr.Append(string.Format("\tpublic ushort ProtoCode {{ get {{ return {0}; }} }}\r\n", m_CurrentProto.Id.ToString()));
            sbr.Append("\r\n");

            foreach(ProtoField field in m_CurrentProto.Fields)
            {
                if (!string.IsNullOrWhiteSpace(field.Parent))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(field.LoopCount))
                {
                    sbr.AppendFormat("\tpublic List<{0}> {1}List; //{2}\r\n", field.Type, field.Name, field.Description);
                }
                else
                {
                    sbr.AppendFormat("\tpublic {0} {1}; //{2}\r\n", field.Type, field.Name, field.Description);
                }
            }

            // Emit custom type structs after the protocol fields.
            foreach (var customTypeGroup in m_CurrentProto.Fields
                .Where(field => !string.IsNullOrWhiteSpace(field.Parent))
                .GroupBy(field =>
                {
                    string parentValue = field.Parent.Trim();
                    ProtoField parentField = m_CurrentProto.Fields.FirstOrDefault(candidate =>
                        string.IsNullOrWhiteSpace(candidate.Parent)
                        && string.Equals(candidate.Name, parentValue, StringComparison.OrdinalIgnoreCase));
                    return parentField == null ? parentValue : parentField.Type;
                }, StringComparer.OrdinalIgnoreCase))
            {
                sbr.AppendFormat("\tpublic struct {0}\r\n\t{{\r\n", customTypeGroup.Key);
                foreach (ProtoField child in customTypeGroup)
                {
                    sbr.AppendFormat("\t\tpublic {0} {1}; //{2}\r\n", child.Type, child.Name, child.Description);
                }
                sbr.AppendLine("\t}");
                sbr.AppendLine();
            }
            
            sbr.Append("\r\n");

            sbr.Append("\tpublic byte[] ToArray()\r\n");
            sbr.Append("\t{\r\n");
            sbr.Append("\t\tusing (MMOMemoryStream ms = new MMOMemoryStream())\r\n");
            sbr.Append("\t\t{\r\n");

            //将ProtoCode写入
            sbr.AppendFormat("\t\t\tms.WriteUShort(ProtoCode);\r\n");

            AppendSerializationCode(sbr, false);

            sbr.Append("\r\n");
            sbr.Append("\t\t\treturn ms.ToArray();\r\n");
            sbr.Append("\t\t}\r\n");
            sbr.Append("\t}\r\n");

            sbr.Append(string.Format("\tpublic static {0}Proto GetProto(byte[] buffer)\r\n", m_CurrentProto.EnName));
            sbr.Append("\t{\r\n");
            sbr.Append(string.Format("\t\t{0}Proto proto = new {0}Proto();\r\n", m_CurrentProto.EnName));
            sbr.Append("\r\n");
            sbr.Append("\t\tusing (MMOMemoryStream ms = new MMOMemoryStream(buffer))\r\n");
            sbr.Append("\t\t{\r\n");
            foreach (ProtoField loopField in m_CurrentProto.Fields.Where(field => !string.IsNullOrWhiteSpace(field.LoopCount)))
            {
                sbr.AppendFormat("\t\t\tproto.{0}List = new List<{1}>();\r\n", loopField.Name, loopField.Type);
            }
            AppendSerializationCode(sbr, true);

            sbr.Append("\t\t\treturn proto;\r\n");
            sbr.Append("\t\t}\r\n");
            sbr.Append("\t}\r\n");
            sbr.Append("}\r\n");

            //创建文件
            using (FileStream fs = new FileStream(string.Format("{0}/{1}Proto.cs", path, m_CurrentProto.EnName), FileMode.Create))
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.Write(sbr);
                    sw.Close();
                }
                fs.Close();
                if (!batchGenerating)
                    MessageBox.Show(this, string.Format("协议代码 {0}Proto.cs  生成成功。", m_CurrentProto.EnName), "生成完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        /// <summary>
        /// 用字段名查找对应的布尔字段
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private ProtoField FindBoolField(string name)
        {
            return m_CurrentProto.Fields.FirstOrDefault(
                field => field.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                         && field.Type == "bool");
        }

        private IEnumerable<ProtoField> GetCustomParentFields()
        {
            return m_CurrentProto.Fields
                .Where(parent => string.IsNullOrWhiteSpace(parent.Parent)
                    && m_CurrentProto.Fields.Any(child => string.Equals(
                        child.Parent, parent.Type, StringComparison.OrdinalIgnoreCase)));
        }

        private void AppendSerializationCode(StringBuilder builder, bool reading)
        {
            var handledLoopFields = new HashSet<ProtoField>();

            foreach (ProtoField field in m_CurrentProto.Fields)
            {
                if (handledLoopFields.Contains(field))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(field.Condition))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(field.Parent))
                {
                    continue;
                }

                List<ProtoField> customChildren = m_CurrentProto.Fields
                    .Where(candidate => string.Equals(candidate.Parent, field.Name, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(candidate.Parent, field.Type, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (customChildren.Count > 0)
                {
                    foreach (ProtoField child in customChildren)
                    {
                        if (reading)
                        {
                            builder.AppendFormat("\t\t\tproto.{0}.{1} = ms.Read{2}();\r\n",
                                field.Name, child.Name, GetTypeName(child.Type));
                        }
                        else
                        {
                            builder.AppendFormat("\t\t\tms.Write{0}({1}.{2});\r\n",
                                GetTypeName(child.Type), field.Name, child.Name);
                        }
                    }
                    continue;
                }

                if (field.Type == "bool")
                {
                    AppendSingleFieldSerialization(builder, field, reading);
                    List<ProtoField> conditionalFields = m_CurrentProto.Fields
                        .Where(candidate => string.Equals(candidate.Condition, field.Name, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    if (conditionalFields.Count > 0)
                    {
                        AppendConditionalBranch(builder, field, conditionalFields, true, reading);
                        var falseFields = conditionalFields.Where(candidate => !candidate.IsResult).ToList();
                        if (falseFields.Count > 0)
                        {
                            builder.AppendLine("\t\t\telse");
                            builder.AppendLine("\t\t\t{");
                            foreach (ProtoField conditionalField in falseFields)
                            {
                                AppendSingleFieldSerialization(builder, conditionalField, reading, 4);
                            }
                            builder.AppendLine("\t\t\t}");
                        }
                    }
                    continue;
                }

                AppendSingleFieldSerialization(builder, field, reading);

                if (field.Repeated)
                {
                    List<ProtoField> loopFields = m_CurrentProto.Fields
                        .Where(candidate => string.Equals(candidate.LoopCount, field.Name, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    if (loopFields.Count > 0)
                    {
                        handledLoopFields.UnionWith(loopFields);
                        builder.AppendFormat("\t\t\tfor (int i = 0; i < {0}; i++)\r\n", reading ? "proto." + field.Name : field.Name);
                        builder.AppendLine("\t\t\t{");
                        foreach (ProtoField loopField in loopFields)
                        {
                            List<ProtoField> loopItemFields = m_CurrentProto.Fields
                                .Where(candidate => string.Equals(candidate.Parent, loopField.Type, StringComparison.OrdinalIgnoreCase)
                                    || string.Equals(candidate.Parent, loopField.Name, StringComparison.OrdinalIgnoreCase))
                                .ToList();

                            if (loopItemFields.Count == 0)
                            {
                                AppendSingleFieldSerialization(builder, loopField, reading, 4, "i");
                                continue;
                            }

                            string itemVariable = "item" + loopFields.IndexOf(loopField);
                            if (reading)
                            {
                                builder.AppendFormat("\t\t\t\t{0} {1} = new {0}();\r\n", loopField.Type, itemVariable);
                                foreach (ProtoField itemField in loopItemFields)
                                {
                                    builder.AppendFormat("\t\t\t\t{0}.{1} = ms.Read{2}();\r\n",
                                        itemVariable, itemField.Name, GetTypeName(itemField.Type));
                                }
                                builder.AppendFormat("\t\t\t\tproto.{0}List.Add({1});\r\n", loopField.Name, itemVariable);
                            }
                            else
                            {
                                foreach (ProtoField itemField in loopItemFields)
                                {
                                    builder.AppendFormat("\t\t\t\tms.Write{0}({1}List[i].{2});\r\n",
                                        GetTypeName(itemField.Type), loopField.Name, itemField.Name);
                                }
                            }
                        }
                        builder.AppendLine("\t\t\t}");
                    }
                }
            }
        }

        private void AppendConditionalBranch(StringBuilder builder, ProtoField boolField, List<ProtoField> fields, bool result, bool reading)
        {
            var branchFields = fields.Where(field => field.IsResult == result).ToList();

            string boolExpression = reading ? "proto." + boolField.Name : boolField.Name;
            builder.AppendFormat("\t\t\tif ({0} == {1})\r\n", boolExpression, result.ToString().ToLowerInvariant());
            builder.AppendLine("\t\t\t{");
            foreach (ProtoField field in branchFields)
            {
                AppendSingleFieldSerialization(builder, field, reading, 4);
            }
            builder.AppendLine("\t\t\t}");
        }

        private void AppendSingleFieldSerialization(StringBuilder builder, ProtoField field, bool reading, int indent = 3, string loopIndex = null)
        {
            string tabs = new string('\t', indent);
            if (reading)
            {
                if (loopIndex != null)
                    builder.AppendFormat("{0}proto.{1}List.Add(ms.Read{2}());\r\n", tabs, field.Name, GetTypeName(field.Type));
                else
                    builder.AppendFormat("{0}proto.{1} = ms.Read{2}();\r\n", tabs, field.Name, GetTypeName(field.Type));
            }
            else
            {
                string value = loopIndex == null ? field.Name : field.Name + "List[" + loopIndex + "]";
                builder.AppendFormat("{0}ms.Write{1}({2});\r\n", tabs, GetTypeName(field.Type), value);
            }
        }

        private string GetTypeName(string typeStr)
        {
            string showTypeStr;
            switch (typeStr)
            {
                case "bool":
                    showTypeStr = "Bool";
                    break;
                case "short":
                    showTypeStr = "Short";
                    break;
                case "ushort":
                    showTypeStr = "UShort";
                    break;
                case "int":
                    showTypeStr = "Int";
                    break;
                case "float":
                    showTypeStr = "Float";
                    break;
                case "double":
                    showTypeStr = "Double";
                    break;
                case "long":
                    showTypeStr = "Long";
                    break;
                case "string":
                    showTypeStr = "UTF8String";
                    break;
                default:
                    showTypeStr = string.Empty;
                    break;
            }
            return showTypeStr;
        }

        /// <summary>
        /// 一键生成所有协议代码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCreateAllCode_Click(object sender, EventArgs e)
        {
            List<Proto> allProtocols = m_Modules
                .Where(module => module.Protos != null)
                .SelectMany(module => module.Protos)
                .ToList();

            if (allProtocols.Count == 0)
            {
                MessageBox.Show(this, "当前没有可生成的协议。", "批量生成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Persist edits currently shown in the editor before generating every protocol.
            SaveProto(false);
            Proto selectedProto = m_CurrentProto;
            int generatedCount = 0;
            batchGenerating = true;
            batchValidationFailed = false;

            try
            {
                foreach (Proto proto in allProtocols)
                {
                    //每次将当前协议改成需要生成的协议，这样就可以不用修改，直接使用btnCreateCode_Click方法了
                    m_CurrentProto = proto;
                    btnCreateCode_Click(this, EventArgs.Empty);
                    if (batchValidationFailed) break;
                    generatedCount++;
                }
            }
            finally
            {
                batchGenerating = false;
                m_CurrentProto = selectedProto;
                if (selectedProto != null)
                {
                    TreeNode node = tree.Nodes.Cast<TreeNode>()
                        .SelectMany(moduleNode => moduleNode.Nodes.Cast<TreeNode>())
                        .FirstOrDefault(protoNode => protoNode.Tag == selectedProto);
                    if (node != null) SelectNode(node);
                }
            }

            if (batchValidationFailed)
            {
                MessageBox.Show(this, string.Format("已生成 {0} 个协议后停止，请修复配置错误再重试。", generatedCount),
                    "批量生成未完成", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show(this, string.Format("全部协议代码生成完成，共生成 {0} 个协议。", generatedCount),
                    "批量生成完成", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CreateProtoDef();
            }
        }

        /// <summary>
        /// 生成协议定义类
        /// </summary>
        private void CreateProtoDef()
        {
            List<Proto> allProtocols = m_Modules
               .Where(module => module.Protos != null)
               .SelectMany(module => module.Protos)
               .ToList();

            if (allProtocols.Count == 0)
            {
                MessageBox.Show(this, "当前没有可生成的协议。", "协议定义类生成失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveProto(false);
            var path = string.Format("{0}CreateProto", Application.StartupPath);
            //判断Create文件夹是否存在,不存在则创建
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }


            StringBuilder sbr = new StringBuilder();

            //文件模版写入
            sbr.Append("/// <summary>\r\n");
            sbr.Append("/// 协议编号定义\r\n");
            sbr.Append("/// </summary>\r\n");

            sbr.Append("public class ProtoCodeDef\r\n");
            sbr.Append("{\r\n");

            foreach (Proto proto in allProtocols)
            {
                sbr.Append("\t/// <summary>\r\n");
                sbr.Append(string.Format("\t/// {0}\r\n", proto.CnName));
                sbr.Append("\t/// <summary>\r\n");
                sbr.Append(string.Format("\tpublic const ushort {0} = {1};\r\n", proto.EnName, proto.Id));
            }
            sbr.Append("}\r\n");

            //创建文件
            using (FileStream fs = new FileStream(string.Format("{0}/ProtoCodeDef.cs", path), FileMode.Create))
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    sw.Write(sbr);
                    sw.Close();
                }
                fs.Close();
            }
        }

        /// <summary>
        /// 打开生成的协议目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOpenDirectory_Click(object sender, EventArgs e)
        {
            string path = string.Format("{0}CreateProto", Application.StartupPath);
            Directory.CreateDirectory(path);
            System.Diagnostics.Process.Start("explorer.exe", "\"" + path + "\"");
        }

        /// <summary>
        /// 将代码复制到另外一个目录
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCopyCode_Click(object sender, EventArgs e)
        {
            string sourceDirectory = string.Format("{0}CreateProto", Application.StartupPath);
            if (!Directory.Exists(sourceDirectory))
            {
                MessageBox.Show(this, "生成目录不存在，请先生成代码。", "复制代码", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string[] files = Directory.GetFiles(sourceDirectory, "*.cs");
                if (files.Length == 0)
                {
                    MessageBox.Show(this, "生成目录中没有代码文件。", "复制代码", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var dialog = new FolderBrowserDialog())
                {
                    dialog.Description = "请选择代码复制的目标目录";
                    dialog.ShowNewFolderButton = true;
                    string lastDirectory = Properties.Settings.Default.LastCopyDirectory;
                    if (Directory.Exists(lastDirectory))
                        dialog.SelectedPath = lastDirectory;
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;

                    string destinationDirectory = dialog.SelectedPath;
                    if (string.Equals(
                        Path.GetFullPath(sourceDirectory).TrimEnd(Path.DirectorySeparatorChar),
                        Path.GetFullPath(destinationDirectory).TrimEnd(Path.DirectorySeparatorChar),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(this, "目标目录与生成目录相同。", "复制代码", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    bool hasExistingFiles = files.Any(file => File.Exists(
                        Path.Combine(destinationDirectory, Path.GetFileName(file))));
                    if (hasExistingFiles && MessageBox.Show(this, "目标目录中存在同名代码文件，是否覆盖？",
                        "复制代码", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;

                    foreach (string file in files)
                    {
                        File.Copy(file, Path.Combine(destinationDirectory, Path.GetFileName(file)), hasExistingFiles);
                    }

                    try
                    {
                        Properties.Settings.Default.LastCopyDirectory = destinationDirectory;
                        Properties.Settings.Default.Save();
                    }
                    catch (System.Configuration.ConfigurationErrorsException ex)
                    {
                        MessageBox.Show(this, "代码已复制，但保存目标目录失败：" + ex.Message,
                            "复制代码", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show(this, string.Format("成功复制 {0} 个代码文件。", files.Length),
                        "复制代码", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, "复制代码失败：" + ex.Message, "复制代码", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, "没有访问目录或文件的权限：" + ex.Message, "复制代码", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


