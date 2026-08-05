namespace StoreProERP.Forms
{
    partial class ConnectionSettingsForm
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
            lblServer = new Label();
            txtServer = new TextBox();
            lblDatabase = new Label();
            txtDatabase = new TextBox();
            lblAuthentication = new Label();
            rdoWindows = new RadioButton();
            rdoSql = new RadioButton();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnTest = new Button();
            btnSave = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(250, 33);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(324, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Database Connection Settings";
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(57, 105);
            lblServer.Margin = new Padding(4, 0, 4, 0);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(113, 25);
            lblServer.TabIndex = 1;
            lblServer.Text = "Server Name";
            // 
            // txtServer
            // 
            txtServer.Location = new Point(214, 100);
            txtServer.Margin = new Padding(4, 5, 4, 5);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(498, 31);
            txtServer.TabIndex = 2;
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.Location = new Point(57, 163);
            lblDatabase.Margin = new Padding(4, 0, 4, 0);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(138, 25);
            lblDatabase.TabIndex = 3;
            lblDatabase.Text = "Database Name";
            // 
            // txtDatabase
            // 
            txtDatabase.Location = new Point(214, 158);
            txtDatabase.Margin = new Padding(4, 5, 4, 5);
            txtDatabase.Name = "txtDatabase";
            txtDatabase.Size = new Size(498, 31);
            txtDatabase.TabIndex = 4;
            // 
            // lblAuthentication
            // 
            lblAuthentication.AutoSize = true;
            lblAuthentication.Location = new Point(57, 222);
            lblAuthentication.Margin = new Padding(4, 0, 4, 0);
            lblAuthentication.Name = "lblAuthentication";
            lblAuthentication.Size = new Size(127, 25);
            lblAuthentication.TabIndex = 5;
            lblAuthentication.Text = "Authentication";
            // 
            // rdoWindows
            // 
            rdoWindows.AutoSize = true;
            rdoWindows.Checked = true;
            rdoWindows.Location = new Point(214, 218);
            rdoWindows.Margin = new Padding(4, 5, 4, 5);
            rdoWindows.Name = "rdoWindows";
            rdoWindows.Size = new Size(231, 29);
            rdoWindows.TabIndex = 6;
            rdoWindows.TabStop = true;
            rdoWindows.Text = "Windows Authentication";
            rdoWindows.UseVisualStyleBackColor = true;
            rdoWindows.CheckedChanged += rdoWindows_CheckedChanged;
            // 
            // rdoSql
            // 
            rdoSql.AutoSize = true;
            rdoSql.Location = new Point(214, 260);
            rdoSql.Margin = new Padding(4, 5, 4, 5);
            rdoSql.Name = "rdoSql";
            rdoSql.Size = new Size(243, 29);
            rdoSql.TabIndex = 7;
            rdoSql.Text = "SQL Server Authentication";
            rdoSql.UseVisualStyleBackColor = true;
            rdoSql.CheckedChanged += rdoSql_CheckedChanged;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(57, 322);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(99, 25);
            lblUser.TabIndex = 8;
            lblUser.Text = "User Name";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(214, 317);
            txtUser.Margin = new Padding(4, 5, 4, 5);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(498, 31);
            txtUser.TabIndex = 9;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(57, 380);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(87, 25);
            lblPassword.TabIndex = 10;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(214, 375);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(498, 31);
            txtPassword.TabIndex = 11;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnTest
            // 
            btnTest.Location = new Point(179, 458);
            btnTest.Margin = new Padding(4, 5, 4, 5);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(171, 50);
            btnTest.TabIndex = 12;
            btnTest.Text = "Test Connection";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.Click += btnTest_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(364, 458);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(121, 50);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(500, 458);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(121, 50);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ConnectionSettingsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(800, 567);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(btnTest);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Controls.Add(rdoSql);
            Controls.Add(rdoWindows);
            Controls.Add(lblAuthentication);
            Controls.Add(txtDatabase);
            Controls.Add(lblDatabase);
            Controls.Add(txtServer);
            Controls.Add(lblServer);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConnectionSettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Database Connection Settings";
            Load += ConnectionSettingsForm_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label lblAuthentication;
        private System.Windows.Forms.RadioButton rdoWindows;
        private System.Windows.Forms.RadioButton rdoSql;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}