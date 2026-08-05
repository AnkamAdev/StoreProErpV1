namespace StoreProERP.Forms
{
    partial class BackupDatabaseForm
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
            lblHeaderTitle = new Label();
            pnlHeaderSeparator = new Panel();
            lblFolder = new Label();
            txtFolder = new TextBox();
            btnBrowse = new Button();
            btnBackup = new Button();
            btnClose = new Button();
            folderBrowserDialog1 = new FolderBrowserDialog();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(29, 25);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(192, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Backup Database";
            // 
            // pnlHeaderSeparator
            // 
            pnlHeaderSeparator.BackColor = Color.LightGray;
            pnlHeaderSeparator.Location = new Point(29, 70);
            pnlHeaderSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlHeaderSeparator.Name = "pnlHeaderSeparator";
            pnlHeaderSeparator.Size = new Size(686, 2);
            pnlHeaderSeparator.TabIndex = 1;
            // 
            // lblFolder
            // 
            lblFolder.AutoSize = true;
            lblFolder.Location = new Point(29, 103);
            lblFolder.Margin = new Padding(4, 0, 4, 0);
            lblFolder.Name = "lblFolder";
            lblFolder.Size = new Size(124, 25);
            lblFolder.TabIndex = 2;
            lblFolder.Text = "Backup Folder";
            // 
            // txtFolder
            // 
            txtFolder.Location = new Point(29, 142);
            txtFolder.Margin = new Padding(4, 5, 4, 5);
            txtFolder.Name = "txtFolder";
            txtFolder.ReadOnly = true;
            txtFolder.Size = new Size(548, 31);
            txtFolder.TabIndex = 3;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(593, 140);
            btnBrowse.Margin = new Padding(4, 5, 4, 5);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(121, 42);
            btnBrowse.TabIndex = 4;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnBackup
            // 
            btnBackup.Location = new Point(179, 242);
            btnBackup.Margin = new Padding(4, 5, 4, 5);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(186, 53);
            btnBackup.TabIndex = 5;
            btnBackup.Text = "Backup Database";
            btnBackup.UseVisualStyleBackColor = true;
            btnBackup.Click += btnBackup_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(379, 242);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(129, 53);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // BackupDatabaseForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(743, 350);
            Controls.Add(btnClose);
            Controls.Add(btnBackup);
            Controls.Add(btnBrowse);
            Controls.Add(txtFolder);
            Controls.Add(lblFolder);
            Controls.Add(pnlHeaderSeparator);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BackupDatabaseForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Database Backup";
            Load += BackupDatabaseForm_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlHeaderSeparator;
        private System.Windows.Forms.Label lblFolder;
        private System.Windows.Forms.TextBox txtFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    }
}