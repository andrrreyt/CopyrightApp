namespace CopyrightApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Button btnOpenFile;
        private Button btnOpenDirectory;
        private DataGridView filesTable;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnOpenFile = new System.Windows.Forms.Button();
            this.btnOpenDirectory = new System.Windows.Forms.Button();
            this.filesTable = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.filesTable)).BeginInit();
            this.SuspendLayout();
            
            this.btnOpenFile.Location = new System.Drawing.Point(12, 12);
            this.btnOpenFile.Name = "btnOpenFile";
            this.btnOpenFile.Size = new System.Drawing.Size(120, 30);
            this.btnOpenFile.TabIndex = 0;
            this.btnOpenFile.Text = "Open...";
            this.btnOpenFile.UseVisualStyleBackColor = true;
            this.btnOpenFile.Click += new System.EventHandler(this.btnOpenFile_Click);
            

            this.btnOpenDirectory.Location = new System.Drawing.Point(138, 12);
            this.btnOpenDirectory.Name = "btnOpenDirectory";
            this.btnOpenDirectory.Size = new System.Drawing.Size(120, 30);
            this.btnOpenDirectory.TabIndex = 1;
            this.btnOpenDirectory.Text = "Open directory...";
            this.btnOpenDirectory.UseVisualStyleBackColor = true;
            this.btnOpenDirectory.Click += new System.EventHandler(this.btnOpenDirectory_Click);
            
            
            this.filesTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filesTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.filesTable.Location = new System.Drawing.Point(12, 48);
            this.filesTable.Name = "filesTable";
            this.filesTable.Size = new System.Drawing.Size(760, 400);
            this.filesTable.TabIndex = 2;
            
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.filesTable);
            this.Controls.Add(this.btnOpenDirectory);
            this.Controls.Add(this.btnOpenFile);
            this.Name = "MainForm";
            this.Text = "Копирайтер";
            ((System.ComponentModel.ISupportInitialize)(this.filesTable)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
