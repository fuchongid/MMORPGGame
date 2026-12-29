using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProtoGenerator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer mainSplit;
        private DataGridView grid;
        private TextBox id;
        private TextBox en;
        private TextBox zh;
        private TextBox desc;
        private TextBox preview;
        private Button addModuleButton;
        private Button deleteModuleButton;
        private Button addProtoButton;
        private Button moveModuleUpButton;
        private Button moveModuleDownButton;
        private Button saveProtoButton;
        private Button deleteProtoButton;
        private Button moveFieldUpButton;
        private Button moveFieldDownButton;
        private Button deleteFieldButton;
        private Button previewButton;
        private Label idLabel, enLabel, zhLabel, descLabel;
        private FlowLayoutPanel protoButtonPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.tree = new System.Windows.Forms.TreeView();
            this.treeTitle = new System.Windows.Forms.Label();
            this.moduleButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.addModuleButton = new System.Windows.Forms.Button();
            this.deleteModuleButton = new System.Windows.Forms.Button();
            this.protoButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.moveModuleUpButton = new System.Windows.Forms.Button();
            this.moveModuleDownButton = new System.Windows.Forms.Button();
            this.addProtoButton = new System.Windows.Forms.Button();
            this.rightLayout = new System.Windows.Forms.TableLayoutPanel();
            this.structTitle = new System.Windows.Forms.Label();
            this.infoLayout = new System.Windows.Forms.TableLayoutPanel();
            this.idLabel = new System.Windows.Forms.Label();
            this.en = new System.Windows.Forms.TextBox();
            this.zhLabel = new System.Windows.Forms.Label();
            this.zh = new System.Windows.Forms.TextBox();
            this.descLabel = new System.Windows.Forms.Label();
            this.desc = new System.Windows.Forms.TextBox();
            this.protoButtonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.deleteProtoButton = new System.Windows.Forms.Button();
            this.saveProtoButton = new System.Windows.Forms.Button();
            this.id = new System.Windows.Forms.TextBox();
            this.enLabel = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.Type = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Repeated = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsResult = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bottomLayout = new System.Windows.Forms.TableLayoutPanel();
            this.fieldActions = new System.Windows.Forms.FlowLayoutPanel();
            this.moveFieldUpButton = new System.Windows.Forms.Button();
            this.moveFieldDownButton = new System.Windows.Forms.Button();
            this.deleteFieldButton = new System.Windows.Forms.Button();
            this.previewButton = new System.Windows.Forms.Button();
            this.btnOpenDirectory = new System.Windows.Forms.Button();
            this.btnCopyCode = new System.Windows.Forms.Button();
            this.btnCreateCode = new System.Windows.Forms.Button();
            this.btnCreateAllCode = new System.Windows.Forms.Button();
            this.preview = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.moduleButtons.SuspendLayout();
            this.protoButtons.SuspendLayout();
            this.rightLayout.SuspendLayout();
            this.infoLayout.SuspendLayout();
            this.protoButtonPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.bottomLayout.SuspendLayout();
            this.fieldActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainSplit
            // 
            this.mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.mainSplit.Location = new System.Drawing.Point(0, 0);
            this.mainSplit.Name = "mainSplit";
            // 
            // mainSplit.Panel1
            // 
            this.mainSplit.Panel1.Controls.Add(this.leftPanel);
            // 
            // mainSplit.Panel2
            // 
            this.mainSplit.Panel2.Controls.Add(this.rightLayout);
            this.mainSplit.Size = new System.Drawing.Size(1200, 800);
            this.mainSplit.SplitterDistance = 281;
            this.mainSplit.TabIndex = 0;
            // 
            // leftPanel
            // 
            this.leftPanel.Controls.Add(this.tree);
            this.leftPanel.Controls.Add(this.treeTitle);
            this.leftPanel.Controls.Add(this.moduleButtons);
            this.leftPanel.Controls.Add(this.protoButtons);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(8);
            this.leftPanel.Size = new System.Drawing.Size(281, 800);
            this.leftPanel.TabIndex = 0;
            // 
            // tree
            // 
            this.tree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tree.LabelEdit = true;
            this.tree.Location = new System.Drawing.Point(8, 36);
            this.tree.Name = "tree";
            this.tree.Size = new System.Drawing.Size(265, 659);
            this.tree.TabIndex = 1;
            this.tree.AfterLabelEdit += new System.Windows.Forms.NodeLabelEditEventHandler(this.tree_AfterLabelEdit);
            this.tree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tree_AfterSelect);
            // 
            // treeTitle
            // 
            this.treeTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.treeTitle.Location = new System.Drawing.Point(8, 8);
            this.treeTitle.Name = "treeTitle";
            this.treeTitle.Size = new System.Drawing.Size(265, 28);
            this.treeTitle.TabIndex = 0;
            this.treeTitle.Text = "协议树";
            // 
            // moduleButtons
            // 
            this.moduleButtons.Controls.Add(this.addModuleButton);
            this.moduleButtons.Controls.Add(this.deleteModuleButton);
            this.moduleButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.moduleButtons.Location = new System.Drawing.Point(8, 695);
            this.moduleButtons.Name = "moduleButtons";
            this.moduleButtons.Size = new System.Drawing.Size(265, 36);
            this.moduleButtons.TabIndex = 2;
            // 
            // addModuleButton
            // 
            this.addModuleButton.AutoSize = true;
            this.addModuleButton.Location = new System.Drawing.Point(3, 3);
            this.addModuleButton.Name = "addModuleButton";
            this.addModuleButton.Size = new System.Drawing.Size(75, 23);
            this.addModuleButton.TabIndex = 0;
            this.addModuleButton.Text = "添加模块";
            this.addModuleButton.Click += new System.EventHandler(this.addModuleButton_Click);
            // 
            // deleteModuleButton
            // 
            this.deleteModuleButton.AutoSize = true;
            this.deleteModuleButton.Location = new System.Drawing.Point(84, 3);
            this.deleteModuleButton.Name = "deleteModuleButton";
            this.deleteModuleButton.Size = new System.Drawing.Size(87, 23);
            this.deleteModuleButton.TabIndex = 1;
            this.deleteModuleButton.Text = "删除选定模块";
            this.deleteModuleButton.Click += new System.EventHandler(this.deleteModuleButton_Click);
            // 
            // protoButtons
            // 
            this.protoButtons.Controls.Add(this.moveModuleUpButton);
            this.protoButtons.Controls.Add(this.moveModuleDownButton);
            this.protoButtons.Controls.Add(this.addProtoButton);
            this.protoButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.protoButtons.Location = new System.Drawing.Point(8, 731);
            this.protoButtons.Name = "protoButtons";
            this.protoButtons.Size = new System.Drawing.Size(265, 61);
            this.protoButtons.TabIndex = 3;
            // 
            // moveModuleUpButton
            // 
            this.moveModuleUpButton.AutoSize = true;
            this.moveModuleUpButton.Location = new System.Drawing.Point(3, 3);
            this.moveModuleUpButton.Name = "moveModuleUpButton";
            this.moveModuleUpButton.Size = new System.Drawing.Size(80, 23);
            this.moveModuleUpButton.TabIndex = 1;
            this.moveModuleUpButton.Text = "上移模块";
            this.moveModuleUpButton.Click += new System.EventHandler(this.moveModuleUpButton_Click);
            // 
            // moveModuleDownButton
            // 
            this.moveModuleDownButton.AutoSize = true;
            this.moveModuleDownButton.Location = new System.Drawing.Point(89, 3);
            this.moveModuleDownButton.Name = "moveModuleDownButton";
            this.moveModuleDownButton.Size = new System.Drawing.Size(80, 23);
            this.moveModuleDownButton.TabIndex = 2;
            this.moveModuleDownButton.Text = "下移模块";
            this.moveModuleDownButton.Click += new System.EventHandler(this.moveModuleDownButton_Click);
            // 
            // addProtoButton
            // 
            this.addProtoButton.AutoSize = true;
            this.addProtoButton.Location = new System.Drawing.Point(175, 3);
            this.addProtoButton.Name = "addProtoButton";
            this.addProtoButton.Size = new System.Drawing.Size(80, 23);
            this.addProtoButton.TabIndex = 0;
            this.addProtoButton.Text = "添加协议";
            this.addProtoButton.Click += new System.EventHandler(this.addProtoButton_Click);
            // 
            // rightLayout
            // 
            this.rightLayout.ColumnCount = 1;
            this.rightLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 899F));
            this.rightLayout.Controls.Add(this.structTitle, 0, 0);
            this.rightLayout.Controls.Add(this.infoLayout, 0, 1);
            this.rightLayout.Controls.Add(this.grid, 0, 2);
            this.rightLayout.Controls.Add(this.bottomLayout, 0, 3);
            this.rightLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightLayout.Location = new System.Drawing.Point(0, 0);
            this.rightLayout.Name = "rightLayout";
            this.rightLayout.Padding = new System.Windows.Forms.Padding(8);
            this.rightLayout.RowCount = 3;
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.55944F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 59.44056F));
            this.rightLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.rightLayout.Size = new System.Drawing.Size(915, 800);
            this.rightLayout.TabIndex = 0;
            // 
            // structTitle
            // 
            this.structTitle.Location = new System.Drawing.Point(11, 8);
            this.structTitle.Name = "structTitle";
            this.structTitle.Size = new System.Drawing.Size(94, 23);
            this.structTitle.TabIndex = 0;
            this.structTitle.Text = "协议结构";
            // 
            // infoLayout
            // 
            this.infoLayout.ColumnCount = 3;
            this.infoLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.infoLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.infoLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.infoLayout.Controls.Add(this.idLabel, 0, 0);
            this.infoLayout.Controls.Add(this.en, 1, 1);
            this.infoLayout.Controls.Add(this.zhLabel, 0, 2);
            this.infoLayout.Controls.Add(this.zh, 1, 2);
            this.infoLayout.Controls.Add(this.descLabel, 0, 3);
            this.infoLayout.Controls.Add(this.desc, 1, 3);
            this.infoLayout.Controls.Add(this.protoButtonPanel, 2, 0);
            this.infoLayout.Controls.Add(this.id, 1, 0);
            this.infoLayout.Controls.Add(this.enLabel, 0, 1);
            this.infoLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infoLayout.Location = new System.Drawing.Point(11, 41);
            this.infoLayout.Name = "infoLayout";
            this.infoLayout.RowCount = 4;
            this.infoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.infoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.infoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.infoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.infoLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.infoLayout.Size = new System.Drawing.Size(893, 214);
            this.infoLayout.TabIndex = 0;
            // 
            // idLabel
            // 
            this.idLabel.Location = new System.Drawing.Point(3, 0);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(94, 30);
            this.idLabel.TabIndex = 0;
            this.idLabel.Text = "协议编号";
            this.idLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // en
            // 
            this.en.Location = new System.Drawing.Point(103, 33);
            this.en.Name = "en";
            this.en.Size = new System.Drawing.Size(400, 21);
            this.en.TabIndex = 3;
            // 
            // zhLabel
            // 
            this.zhLabel.Location = new System.Drawing.Point(3, 60);
            this.zhLabel.Name = "zhLabel";
            this.zhLabel.Size = new System.Drawing.Size(94, 30);
            this.zhLabel.TabIndex = 4;
            this.zhLabel.Text = "中文名称";
            this.zhLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // zh
            // 
            this.zh.Location = new System.Drawing.Point(103, 63);
            this.zh.Name = "zh";
            this.zh.Size = new System.Drawing.Size(400, 21);
            this.zh.TabIndex = 5;
            // 
            // descLabel
            // 
            this.descLabel.Location = new System.Drawing.Point(3, 90);
            this.descLabel.Name = "descLabel";
            this.descLabel.Size = new System.Drawing.Size(94, 20);
            this.descLabel.TabIndex = 6;
            this.descLabel.Text = "协议描述";
            this.descLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // desc
            // 
            this.desc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.desc.Location = new System.Drawing.Point(103, 93);
            this.desc.Multiline = true;
            this.desc.Name = "desc";
            this.desc.Size = new System.Drawing.Size(607, 118);
            this.desc.TabIndex = 7;
            // 
            // protoButtonPanel
            // 
            this.protoButtonPanel.Controls.Add(this.deleteProtoButton);
            this.protoButtonPanel.Controls.Add(this.saveProtoButton);
            this.protoButtonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.protoButtonPanel.Location = new System.Drawing.Point(716, 3);
            this.protoButtonPanel.Name = "protoButtonPanel";
            this.protoButtonPanel.Size = new System.Drawing.Size(174, 24);
            this.protoButtonPanel.TabIndex = 8;
            this.protoButtonPanel.WrapContents = false;
            // 
            // deleteProtoButton
            // 
            this.deleteProtoButton.AutoSize = true;
            this.deleteProtoButton.Location = new System.Drawing.Point(3, 3);
            this.deleteProtoButton.Name = "deleteProtoButton";
            this.deleteProtoButton.Size = new System.Drawing.Size(75, 22);
            this.deleteProtoButton.TabIndex = 1;
            this.deleteProtoButton.Text = "删除协议";
            this.deleteProtoButton.Click += new System.EventHandler(this.deleteProtoButton_Click);
            // 
            // saveProtoButton
            // 
            this.saveProtoButton.AutoSize = true;
            this.saveProtoButton.Location = new System.Drawing.Point(84, 3);
            this.saveProtoButton.Name = "saveProtoButton";
            this.saveProtoButton.Size = new System.Drawing.Size(75, 22);
            this.saveProtoButton.TabIndex = 0;
            this.saveProtoButton.Text = "保存协议";
            this.saveProtoButton.Click += new System.EventHandler(this.saveProtoButton_Click);
            // 
            // id
            // 
            this.id.Location = new System.Drawing.Point(103, 3);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(400, 21);
            this.id.TabIndex = 1;
            // 
            // enLabel
            // 
            this.enLabel.Location = new System.Drawing.Point(3, 30);
            this.enLabel.Name = "enLabel";
            this.enLabel.Size = new System.Drawing.Size(94, 30);
            this.enLabel.TabIndex = 2;
            this.enLabel.Text = "英文名称";
            this.enLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grid
            // 
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Type,
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.Repeated,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.IsResult,
            this.dataGridViewTextBoxColumn5});
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Location = new System.Drawing.Point(11, 261);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(893, 317);
            this.grid.TabIndex = 1;
            this.grid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellValueChanged);
            this.grid.CurrentCellDirtyStateChanged += new System.EventHandler(this.grid_CurrentCellDirtyStateChanged);
            this.grid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grid_DataError);
            // 
            // Type
            // 
            this.Type.HeaderText = "字段类型";
            this.Type.Items.AddRange(new object[] {
            "bool",
            "short",
            "ushort",
            "int",
            "float",
            "double",
            "long",
            "string",
            "自定义"});
            this.Type.Name = "Type";
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "字段名称";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "字段描述";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // Repeated
            // 
            this.Repeated.HeaderText = "循环此项";
            this.Repeated.Name = "Repeated";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "隶属循环项";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "隶属于布尔";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // IsResult
            // 
            this.IsResult.HeaderText = "布尔结果";
            this.IsResult.Name = "IsResult";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "隶属于自定义";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // bottomLayout
            // 
            this.bottomLayout.ColumnCount = 2;
            this.bottomLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 308F));
            this.bottomLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bottomLayout.Controls.Add(this.fieldActions, 0, 0);
            this.bottomLayout.Controls.Add(this.preview, 1, 0);
            this.bottomLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bottomLayout.Location = new System.Drawing.Point(11, 584);
            this.bottomLayout.Name = "bottomLayout";
            this.bottomLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 215F));
            this.bottomLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 215F));
            this.bottomLayout.Size = new System.Drawing.Size(893, 205);
            this.bottomLayout.TabIndex = 2;
            // 
            // fieldActions
            // 
            this.fieldActions.Controls.Add(this.moveFieldUpButton);
            this.fieldActions.Controls.Add(this.moveFieldDownButton);
            this.fieldActions.Controls.Add(this.deleteFieldButton);
            this.fieldActions.Controls.Add(this.previewButton);
            this.fieldActions.Controls.Add(this.btnOpenDirectory);
            this.fieldActions.Controls.Add(this.btnCopyCode);
            this.fieldActions.Controls.Add(this.btnCreateCode);
            this.fieldActions.Controls.Add(this.btnCreateAllCode);
            this.fieldActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.fieldActions.Location = new System.Drawing.Point(3, 3);
            this.fieldActions.Name = "fieldActions";
            this.fieldActions.Size = new System.Drawing.Size(302, 170);
            this.fieldActions.TabIndex = 0;
            // 
            // moveFieldUpButton
            // 
            this.moveFieldUpButton.AutoSize = true;
            this.moveFieldUpButton.Location = new System.Drawing.Point(3, 3);
            this.moveFieldUpButton.Name = "moveFieldUpButton";
            this.moveFieldUpButton.Size = new System.Drawing.Size(90, 23);
            this.moveFieldUpButton.TabIndex = 0;
            this.moveFieldUpButton.Text = "上移字段";
            this.moveFieldUpButton.Click += new System.EventHandler(this.moveFieldUpButton_Click);
            // 
            // moveFieldDownButton
            // 
            this.moveFieldDownButton.AutoSize = true;
            this.moveFieldDownButton.Location = new System.Drawing.Point(99, 3);
            this.moveFieldDownButton.Name = "moveFieldDownButton";
            this.moveFieldDownButton.Size = new System.Drawing.Size(90, 23);
            this.moveFieldDownButton.TabIndex = 1;
            this.moveFieldDownButton.Text = "下移字段";
            this.moveFieldDownButton.Click += new System.EventHandler(this.moveFieldDownButton_Click);
            // 
            // deleteFieldButton
            // 
            this.deleteFieldButton.AutoSize = true;
            this.deleteFieldButton.Location = new System.Drawing.Point(195, 3);
            this.deleteFieldButton.Name = "deleteFieldButton";
            this.deleteFieldButton.Size = new System.Drawing.Size(90, 23);
            this.deleteFieldButton.TabIndex = 2;
            this.deleteFieldButton.Text = "删除字段";
            this.deleteFieldButton.Click += new System.EventHandler(this.deleteFieldButton_Click);
            // 
            // previewButton
            // 
            this.previewButton.AutoSize = true;
            this.previewButton.Location = new System.Drawing.Point(3, 32);
            this.previewButton.Name = "previewButton";
            this.previewButton.Size = new System.Drawing.Size(77, 23);
            this.previewButton.TabIndex = 3;
            this.previewButton.Text = "预览";
            this.previewButton.Click += new System.EventHandler(this.previewButton_Click);
            // 
            // btnOpenDirectory
            // 
            this.btnOpenDirectory.Location = new System.Drawing.Point(86, 32);
            this.btnOpenDirectory.Name = "btnOpenDirectory";
            this.btnOpenDirectory.Size = new System.Drawing.Size(90, 23);
            this.btnOpenDirectory.TabIndex = 4;
            this.btnOpenDirectory.Text = "打开生成目录";
            this.btnOpenDirectory.UseVisualStyleBackColor = true;
            this.btnOpenDirectory.Click += new System.EventHandler(this.btnOpenDirectory_Click);
            // 
            // btnCopyCode
            // 
            this.btnCopyCode.Location = new System.Drawing.Point(182, 32);
            this.btnCopyCode.Name = "btnCopyCode";
            this.btnCopyCode.Size = new System.Drawing.Size(103, 23);
            this.btnCopyCode.TabIndex = 5;
            this.btnCopyCode.Text = "复制代码至目录";
            this.btnCopyCode.UseVisualStyleBackColor = true;
            this.btnCopyCode.Click += new System.EventHandler(this.btnCopyCode_Click);
            // 
            // btnCreateCode
            // 
            this.btnCreateCode.AutoSize = true;
            this.btnCreateCode.Location = new System.Drawing.Point(3, 61);
            this.btnCreateCode.Name = "btnCreateCode";
            this.btnCreateCode.Size = new System.Drawing.Size(141, 23);
            this.btnCreateCode.TabIndex = 4;
            this.btnCreateCode.Text = "生成协议代码";
            this.btnCreateCode.Click += new System.EventHandler(this.btnCreateCode_Click);
            // 
            // btnCreateAllCode
            // 
            this.btnCreateAllCode.AutoSize = true;
            this.btnCreateAllCode.Location = new System.Drawing.Point(150, 61);
            this.btnCreateAllCode.Name = "btnCreateAllCode";
            this.btnCreateAllCode.Size = new System.Drawing.Size(135, 23);
            this.btnCreateAllCode.TabIndex = 3;
            this.btnCreateAllCode.Text = "一键生成全部协议代码";
            this.btnCreateAllCode.Click += new System.EventHandler(this.btnCreateAllCode_Click);
            // 
            // preview
            // 
            this.preview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.preview.Location = new System.Drawing.Point(311, 3);
            this.preview.Multiline = true;
            this.preview.Name = "preview";
            this.preview.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.preview.Size = new System.Drawing.Size(579, 209);
            this.preview.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.mainSplit);
            this.MinimumSize = new System.Drawing.Size(1050, 680);
            this.Name = "Form1";
            this.Text = "MMO 协议管理器";
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
            this.mainSplit.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.moduleButtons.ResumeLayout(false);
            this.moduleButtons.PerformLayout();
            this.protoButtons.ResumeLayout(false);
            this.protoButtons.PerformLayout();
            this.rightLayout.ResumeLayout(false);
            this.infoLayout.ResumeLayout(false);
            this.infoLayout.PerformLayout();
            this.protoButtonPanel.ResumeLayout(false);
            this.protoButtonPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.bottomLayout.ResumeLayout(false);
            this.bottomLayout.PerformLayout();
            this.fieldActions.ResumeLayout(false);
            this.fieldActions.PerformLayout();
            this.ResumeLayout(false);

        }

        private Panel leftPanel;
        private Label treeTitle;
        private FlowLayoutPanel moduleButtons;
        private FlowLayoutPanel protoButtons;
        private Label structTitle;
        private TableLayoutPanel rightLayout;
        private TableLayoutPanel infoLayout;
        private DataGridViewComboBoxColumn Type;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewCheckBoxColumn Repeated;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewCheckBoxColumn IsResult;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private TableLayoutPanel bottomLayout;
        private FlowLayoutPanel fieldActions;
        private TreeView tree;
        private Button btnCreateCode;
        private Button btnCreateAllCode;
        private Button btnOpenDirectory;
        private Button btnCopyCode;
    }
}
