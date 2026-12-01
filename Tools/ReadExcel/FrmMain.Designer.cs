namespace ReadExcel
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxConvert = new System.Windows.Forms.GroupBox();
            this.btnGenerateByte = new System.Windows.Forms.Button();
            this.btnSelectExcel = new System.Windows.Forms.Button();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.groupTest = new System.Windows.Forms.GroupBox();
            this.btnSelectAsFile = new System.Windows.Forms.Button();
            this.txtFileData = new System.Windows.Forms.TextBox();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.openDataFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.groupBoxConvert.SuspendLayout();
            this.groupTest.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxConvert
            // 
            this.groupBoxConvert.Controls.Add(this.btnGenerateByte);
            this.groupBoxConvert.Controls.Add(this.btnSelectExcel);
            this.groupBoxConvert.Controls.Add(this.txtFilePath);
            this.groupBoxConvert.Location = new System.Drawing.Point(12, 12);
            this.groupBoxConvert.Name = "groupBoxConvert";
            this.groupBoxConvert.Size = new System.Drawing.Size(776, 261);
            this.groupBoxConvert.TabIndex = 0;
            this.groupBoxConvert.TabStop = false;
            this.groupBoxConvert.Text = "选择文件进行转换";
            // 
            // btnGenerateByte
            // 
            this.btnGenerateByte.Location = new System.Drawing.Point(162, 226);
            this.btnGenerateByte.Name = "btnGenerateByte";
            this.btnGenerateByte.Size = new System.Drawing.Size(150, 23);
            this.btnGenerateByte.TabIndex = 2;
            this.btnGenerateByte.Text = "生成Byte文件";
            this.btnGenerateByte.UseVisualStyleBackColor = true;
            this.btnGenerateByte.Click += new System.EventHandler(this.btnGenerateByte_Click);
            // 
            // btnSelectExcel
            // 
            this.btnSelectExcel.Location = new System.Drawing.Point(6, 226);
            this.btnSelectExcel.Name = "btnSelectExcel";
            this.btnSelectExcel.Size = new System.Drawing.Size(150, 23);
            this.btnSelectExcel.TabIndex = 1;
            this.btnSelectExcel.Text = "选择Excel文件";
            this.btnSelectExcel.UseVisualStyleBackColor = true;
            this.btnSelectExcel.Click += new System.EventHandler(this.btnSelectExcel_Click);
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(6, 20);
            this.txtFilePath.Multiline = true;
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFilePath.Size = new System.Drawing.Size(764, 200);
            this.txtFilePath.TabIndex = 0;
            // 
            // groupTest
            // 
            this.groupTest.Controls.Add(this.btnSelectAsFile);
            this.groupTest.Controls.Add(this.txtFileData);
            this.groupTest.Location = new System.Drawing.Point(12, 305);
            this.groupTest.Name = "groupTest";
            this.groupTest.Size = new System.Drawing.Size(776, 255);
            this.groupTest.TabIndex = 3;
            this.groupTest.TabStop = false;
            this.groupTest.Text = "选择文件进行转换";
            // 
            // btnSelectAsFile
            // 
            this.btnSelectAsFile.Location = new System.Drawing.Point(6, 226);
            this.btnSelectAsFile.Name = "btnSelectAsFile";
            this.btnSelectAsFile.Size = new System.Drawing.Size(150, 23);
            this.btnSelectAsFile.TabIndex = 1;
            this.btnSelectAsFile.Text = "选择data文件";
            this.btnSelectAsFile.UseVisualStyleBackColor = true;
            this.btnSelectAsFile.Click += new System.EventHandler(this.btnSelectAsFile_Click);
            // 
            // txtFileData
            // 
            this.txtFileData.Location = new System.Drawing.Point(6, 20);
            this.txtFileData.Multiline = true;
            this.txtFileData.Name = "txtFileData";
            this.txtFileData.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFileData.Size = new System.Drawing.Size(764, 200);
            this.txtFileData.TabIndex = 0;
            // 
            // openFileDialog
            // 
            this.openFileDialog.FileName = "openFileDialog";
            // 
            // openDataFileDialog
            // 
            this.openDataFileDialog.FileName = "openDataFileDialog";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(806, 617);
            this.Controls.Add(this.groupTest);
            this.Controls.Add(this.groupBoxConvert);
            this.Name = "FrmMain";
            this.Text = "主窗体";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmMain_FormClosed);
            this.groupBoxConvert.ResumeLayout(false);
            this.groupBoxConvert.PerformLayout();
            this.groupTest.ResumeLayout(false);
            this.groupTest.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxConvert;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnGenerateByte;
        private System.Windows.Forms.Button btnSelectExcel;
        private System.Windows.Forms.GroupBox groupTest;
        private System.Windows.Forms.Button btnSelectAsFile;
        private System.Windows.Forms.TextBox txtFileData;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.OpenFileDialog openDataFileDialog;
    }
}