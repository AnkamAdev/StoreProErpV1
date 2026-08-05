namespace StoreProERP.Forms
{
    partial class RestoreDatabaseForm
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
            lblBackupFile = new Label();
            txtBackupFile = new TextBox();
            btnBrowse = new Button();
            btnRestore = new Button();
            btnClose = new Button();
            openFileDialog1 = new OpenFileDialog();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(29, 25);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(194, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Restore Database";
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
            // lblBackupFile
            // 
            lblBackupFile.AutoSize = true;
            lblBackupFile.Location = new Point(29, 103);
            lblBackupFile.Margin = new Padding(4, 0, 4, 0);
            lblBackupFile.Name = "lblBackupFile";
            lblBackupFile.Size = new Size(100, 25);
            lblBackupFile.TabIndex = 2;
            lblBackupFile.Text = "Backup File";
            // 
            // txtBackupFile
            // 
            txtBackupFile.Location = new Point(29, 142);
            txtBackupFile.Margin = new Padding(4, 5, 4, 5);
            txtBackupFile.Name = "txtBackupFile";
            txtBackupFile.ReadOnly = true;
            txtBackupFile.Size = new Size(548, 31);
            txtBackupFile.TabIndex = 3;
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
            // btnRestore
            // 
            btnRestore.Location = new Point(179, 242);
            btnRestore.Margin = new Padding(4, 5, 4, 5);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(186, 53);
            btnRestore.TabIndex = 5;
            btnRestore.Text = "Restore Database";
            btnRestore.UseVisualStyleBackColor = true;
            btnRestore.Click += btnRestore_Click;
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
            // openFileDialog1
            // 
            openFileDialog1.Filter = "SQL Server Backup Files (*.bak)|*.bak|All Files (*.*)|*.*";
            openFileDialog1.Title = "Select Database Backup File";
            // 
            // RestoreDatabaseForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(743, 350);
            Controls.Add(btnClose);
            Controls.Add(btnRestore);
            Controls.Add(btnBrowse);
            Controls.Add(txtBackupFile);
            Controls.Add(lblBackupFile);
            Controls.Add(pnlHeaderSeparator);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RestoreDatabaseForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Restore Database";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
            private System.Windows.Forms.Panel pnlHeaderSeparator;
            private System.Windows.Forms.Label lblBackupFile;
            private System.Windows.Forms.TextBox txtBackupFile;
            private System.Windows.Forms.Button btnBrowse;
            private System.Windows.Forms.Button btnRestore;
            private System.Windows.Forms.Button btnClose;
            private System.Windows.Forms.OpenFileDialog openFileDialog1;
        
    }
}