namespace StoreProERP.Forms
{
    partial class AboutForm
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
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlTopSeparator = new System.Windows.Forms.Panel();
            this.tblInformation = new System.Windows.Forms.TableLayoutPanel();
            this.lblVersionHeader = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblBuildDateHeader = new System.Windows.Forms.Label();
            this.lblBuildDate = new System.Windows.Forms.Label();
            this.lblDotNetHeader = new System.Windows.Forms.Label();
            this.lblDotNet = new System.Windows.Forms.Label();
            this.lblCompanyHeader = new System.Windows.Forms.Label();
            this.lblCompany = new System.Windows.Forms.Label();
            this.lblDatabaseHeader = new System.Windows.Forms.Label();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.lblServerHeader = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.lblCurrentUserHeader = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblLoginHeader = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.pnlBottomSeparator = new System.Windows.Forms.Panel();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.lblDeveloper = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.tblInformation.SuspendLayout();
            this.SuspendLayout();
            // 
            // picLogo
            // 
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.Location = new System.Drawing.Point(20, 15);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(48, 48);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(80, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(109, 21);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "StorePro ERP";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lblSubtitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblSubtitle.Location = new System.Drawing.Point(80, 40);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(232, 15);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Inventory && Billing Management System";
            // 
            // pnlTopSeparator
            // 
            this.pnlTopSeparator.BackColor = System.Drawing.Color.LightGray;
            this.pnlTopSeparator.Location = new System.Drawing.Point(20, 75);
            this.pnlTopSeparator.Name = "pnlTopSeparator";
            this.pnlTopSeparator.Size = new System.Drawing.Size(560, 1);
            this.pnlTopSeparator.TabIndex = 3;
            // 
            // tblInformation
            // 
            this.tblInformation.ColumnCount = 2;
            this.tblInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tblInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblInformation.Controls.Add(this.lblVersionHeader, 0, 0);
            this.tblInformation.Controls.Add(this.lblVersion, 1, 0);
            this.tblInformation.Controls.Add(this.lblBuildDateHeader, 0, 1);
            this.tblInformation.Controls.Add(this.lblBuildDate, 1, 1);
            this.tblInformation.Controls.Add(this.lblDotNetHeader, 0, 2);
            this.tblInformation.Controls.Add(this.lblDotNet, 1, 2);
            this.tblInformation.Controls.Add(this.lblCompanyHeader, 0, 3);
            this.tblInformation.Controls.Add(this.lblCompany, 1, 3);
            this.tblInformation.Controls.Add(this.lblDatabaseHeader, 0, 4);
            this.tblInformation.Controls.Add(this.lblDatabase, 1, 4);
            this.tblInformation.Controls.Add(this.lblServerHeader, 0, 5);
            this.tblInformation.Controls.Add(this.lblServer, 1, 5);
            this.tblInformation.Controls.Add(this.lblCurrentUserHeader, 0, 6);
            this.tblInformation.Controls.Add(this.lblCurrentUser, 1, 6);
            this.tblInformation.Controls.Add(this.lblLoginHeader, 0, 7);
            this.tblInformation.Controls.Add(this.lblLogin, 1, 7);
            this.tblInformation.Location = new System.Drawing.Point(20, 90);
            this.tblInformation.Name = "tblInformation";
            this.tblInformation.RowCount = 8;
            this.tblInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tblInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tblInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tblInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tblInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tblInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tblInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tblInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tblInformation.Size = new System.Drawing.Size(560, 184);
            this.tblInformation.TabIndex = 4;
            // 
            // lblVersionHeader
            // 
            this.lblVersionHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblVersionHeader.AutoSize = true;
            this.lblVersionHeader.Location = new System.Drawing.Point(0, 3);
            this.lblVersionHeader.Name = "lblVersionHeader";
            this.lblVersionHeader.Size = new System.Drawing.Size(46, 15);
            this.lblVersionHeader.TabIndex = 0;
            this.lblVersionHeader.Text = "Version";
            // 
            // lblVersion
            // 
            this.lblVersion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(123, 3);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(40, 15);
            this.lblVersion.TabIndex = 1;
            this.lblVersion.Text = ": 1.0.0";
            // 
            // lblBuildDateHeader
            // 
            this.lblBuildDateHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBuildDateHeader.AutoSize = true;
            this.lblBuildDateHeader.Location = new System.Drawing.Point(0, 25);
            this.lblBuildDateHeader.Name = "lblBuildDateHeader";
            this.lblBuildDateHeader.Size = new System.Drawing.Size(61, 15);
            this.lblBuildDateHeader.TabIndex = 2;
            this.lblBuildDateHeader.Text = "Build Date";
            // 
            // lblBuildDate
            // 
            this.lblBuildDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBuildDate.AutoSize = true;
            this.lblBuildDate.Location = new System.Drawing.Point(123, 25);
            this.lblBuildDate.Name = "lblBuildDate";
            this.lblBuildDate.Size = new System.Drawing.Size(81, 15);
            this.lblBuildDate.TabIndex = 3;
            this.lblBuildDate.Text = ": 05-Aug-2026";
            // 
            // lblDotNetHeader
            // 
            this.lblDotNetHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDotNetHeader.AutoSize = true;
            this.lblDotNetHeader.Location = new System.Drawing.Point(0, 49);
            this.lblDotNetHeader.Name = "lblDotNetHeader";
            this.lblDotNetHeader.Size = new System.Drawing.Size(78, 15);
            this.lblDotNetHeader.TabIndex = 4;
            this.lblDotNetHeader.Text = ".NET Runtime";
            // 
            // lblDotNet
            // 
            this.lblDotNet.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDotNet.AutoSize = true;
            this.lblDotNet.Location = new System.Drawing.Point(123, 49);
            this.lblDotNet.Name = "lblDotNet";
            this.lblDotNet.Size = new System.Drawing.Size(59, 15);
            this.lblDotNet.TabIndex = 5;
            this.lblDotNet.Text = ": .NET 8.0";
            // 
            // lblCompanyHeader
            // 
            this.lblCompanyHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCompanyHeader.AutoSize = true;
            this.lblCompanyHeader.Location = new System.Drawing.Point(0, 73);
            this.lblCompanyHeader.Name = "lblCompanyHeader";
            this.lblCompanyHeader.Size = new System.Drawing.Size(59, 15);
            this.lblCompanyHeader.TabIndex = 6;
            this.lblCompanyHeader.Text = "Company";
            // 
            // lblCompany
            // 
            this.lblCompany.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCompany.AutoSize = true;
            this.lblCompany.Location = new System.Drawing.Point(123, 73);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(77, 15);
            this.lblCompany.TabIndex = 7;
            this.lblCompany.Text = ": ABC Traders";
            // 
            // lblDatabaseHeader
            // 
            this.lblDatabaseHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDatabaseHeader.AutoSize = true;
            this.lblDatabaseHeader.Location = new System.Drawing.Point(0, 95);
            this.lblDatabaseHeader.Name = "lblDatabaseHeader";
            this.lblDatabaseHeader.Size = new System.Drawing.Size(55, 15);
            this.lblDatabaseHeader.TabIndex = 8;
            this.lblDatabaseHeader.Text = "Database";
            // 
            // lblDatabase
            // 
            this.lblDatabase.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(123, 95);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(81, 15);
            this.lblDatabase.TabIndex = 9;
            this.lblDatabase.Text = ": StoreProERP";
            // 
            // lblServerHeader
            // 
            this.lblServerHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblServerHeader.AutoSize = true;
            this.lblServerHeader.Location = new System.Drawing.Point(0, 119);
            this.lblServerHeader.Name = "lblServerHeader";
            this.lblServerHeader.Size = new System.Drawing.Size(61, 15);
            this.lblServerHeader.TabIndex = 10;
            this.lblServerHeader.Text = "SQL Server";
            // 
            // lblServer
            // 
            this.lblServer.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblServer.AutoSize = true;
            this.lblServer.Location = new System.Drawing.Point(123, 119);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(91, 15);
            this.lblServer.TabIndex = 11;
            this.lblServer.Text = ": .\\SQLEXPRESS";
            // 
            // lblCurrentUserHeader
            // 
            this.lblCurrentUserHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCurrentUserHeader.AutoSize = true;
            this.lblCurrentUserHeader.Location = new System.Drawing.Point(0, 143);
            this.lblCurrentUserHeader.Name = "lblCurrentUserHeader";
            this.lblCurrentUserHeader.Size = new System.Drawing.Size(72, 15);
            this.lblCurrentUserHeader.TabIndex = 12;
            this.lblCurrentUserHeader.Text = "Current User";
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCurrentUser.AutoSize = true;
            this.lblCurrentUser.Location = new System.Drawing.Point(123, 143);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(129, 15);
            this.lblCurrentUser.TabIndex = 13;
            this.lblCurrentUser.Text = ": System Administrator";
            // 
            // lblLoginHeader
            // 
            this.lblLoginHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLoginHeader.AutoSize = true;
            this.lblLoginHeader.Location = new System.Drawing.Point(0, 165);
            this.lblLoginHeader.Name = "lblLoginHeader";
            this.lblLoginHeader.Size = new System.Drawing.Size(76, 15);
            this.lblLoginHeader.TabIndex = 14;
            this.lblLoginHeader.Text = "Logged In As";
            // 
            // lblLogin
            // 
            this.lblLogin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(123, 165);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(48, 15);
            this.lblLogin.TabIndex = 15;
            this.lblLogin.Text = ": admin";
            // 
            // pnlBottomSeparator
            // 
            this.pnlBottomSeparator.BackColor = System.Drawing.Color.LightGray;
            this.pnlBottomSeparator.Location = new System.Drawing.Point(20, 288);
            this.pnlBottomSeparator.Name = "pnlBottomSeparator";
            this.pnlBottomSeparator.Size = new System.Drawing.Size(560, 1);
            this.pnlBottomSeparator.TabIndex = 5;
            // 
            // lblCopyright
            // 
            this.lblCopyright.AutoSize = true;
            this.lblCopyright.Location = new System.Drawing.Point(20, 305);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(121, 15);
            this.lblCopyright.TabIndex = 6;
            this.lblCopyright.Text = "© 2026 StorePro ERP";
            // 
            // lblDeveloper
            // 
            this.lblDeveloper.AutoSize = true;
            this.lblDeveloper.Location = new System.Drawing.Point(20, 328);
            this.lblDeveloper.Name = "lblDeveloper";
            this.lblDeveloper.Size = new System.Drawing.Size(130, 15);
            this.lblDeveloper.TabIndex = 7;
            this.lblDeveloper.Text = "Developed by Ankam A";
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(252, 365);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 32);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // AboutForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(600, 430);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblDeveloper);
            this.Controls.Add(this.lblCopyright);
            this.Controls.Add(this.pnlBottomSeparator);
            this.Controls.Add(this.tblInformation);
            this.Controls.Add(this.pnlTopSeparator);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.picLogo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "About StorePro ERP";
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.tblInformation.ResumeLayout(false);
            this.tblInformation.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlTopSeparator;
        private System.Windows.Forms.TableLayoutPanel tblInformation;
        private System.Windows.Forms.Label lblVersionHeader;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblBuildDateHeader;
        private System.Windows.Forms.Label lblBuildDate;
        private System.Windows.Forms.Label lblDotNetHeader;
        private System.Windows.Forms.Label lblDotNet;
        private System.Windows.Forms.Label lblCompanyHeader;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.Label lblDatabaseHeader;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.Label lblServerHeader;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.Label lblCurrentUserHeader;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblLoginHeader;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Panel pnlBottomSeparator;
        private System.Windows.Forms.Label lblCopyright;
        private System.Windows.Forms.Label lblDeveloper;
        private System.Windows.Forms.Button btnClose;
    }
}