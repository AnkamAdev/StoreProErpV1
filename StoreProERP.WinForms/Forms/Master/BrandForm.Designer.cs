namespace StoreProERP.Forms.Master
{
    partial class BrandForm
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
            pnlTopHeader = new Panel();
            lblHeaderTitle = new Label();
            btnHeaderClose = new Button();
            pnlMainContainer = new Panel();
            grpBrandInfo = new GroupBox();
            lblBrandCode = new Label();
            txtBrandCode = new TextBox();
            lblBrandName = new Label();
            txtBrandName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            chkIsActive = new CheckBox();
            pnlActionButtons = new Panel();
            btnSave = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnNew = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            pnlSearch = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            grpBrandList = new GroupBox();
            dgvBrands = new DataGridView();
            lblRecordCount = new Label();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpBrandInfo.SuspendLayout();
            pnlActionButtons.SuspendLayout();
            pnlSearch.SuspendLayout();
            grpBrandList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBrands).BeginInit();
            SuspendLayout();
            // 
            // pnlTopHeader
            // 
            pnlTopHeader.BackColor = Color.LightGray;
            pnlTopHeader.Controls.Add(lblHeaderTitle);
            pnlTopHeader.Controls.Add(btnHeaderClose);
            pnlTopHeader.Dock = DockStyle.Top;
            pnlTopHeader.Location = new Point(0, 0);
            pnlTopHeader.Margin = new Padding(4, 5, 4, 5);
            pnlTopHeader.Name = "pnlTopHeader";
            pnlTopHeader.Size = new Size(1120, 58);
            pnlTopHeader.TabIndex = 100;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(14, 13);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(140, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Brand Master";
            // 
            // btnHeaderClose
            // 
            btnHeaderClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHeaderClose.FlatStyle = FlatStyle.Flat;
            btnHeaderClose.Location = new Point(1070, 8);
            btnHeaderClose.Margin = new Padding(4, 5, 4, 5);
            btnHeaderClose.Name = "btnHeaderClose";
            btnHeaderClose.Size = new Size(36, 42);
            btnHeaderClose.TabIndex = 1;
            btnHeaderClose.Text = "X";
            btnHeaderClose.UseVisualStyleBackColor = true;
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.AutoScroll = true;
            pnlMainContainer.Controls.Add(grpBrandInfo);
            pnlMainContainer.Controls.Add(pnlActionButtons);
            pnlMainContainer.Controls.Add(pnlSearch);
            pnlMainContainer.Controls.Add(grpBrandList);
            pnlMainContainer.Controls.Add(lblRecordCount);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 58);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(21, 25, 21, 25);
            pnlMainContainer.Size = new Size(1120, 992);
            pnlMainContainer.TabIndex = 101;
            // 
            // grpBrandInfo
            // 
            grpBrandInfo.Controls.Add(lblBrandCode);
            grpBrandInfo.Controls.Add(txtBrandCode);
            grpBrandInfo.Controls.Add(lblBrandName);
            grpBrandInfo.Controls.Add(txtBrandName);
            grpBrandInfo.Controls.Add(lblDescription);
            grpBrandInfo.Controls.Add(txtDescription);
            grpBrandInfo.Controls.Add(chkIsActive);
            grpBrandInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBrandInfo.Location = new Point(21, 17);
            grpBrandInfo.Margin = new Padding(4, 5, 4, 5);
            grpBrandInfo.Name = "grpBrandInfo";
            grpBrandInfo.Padding = new Padding(4, 5, 4, 5);
            grpBrandInfo.Size = new Size(1057, 300);
            grpBrandInfo.TabIndex = 0;
            grpBrandInfo.TabStop = false;
            grpBrandInfo.Text = "Brand Information";
            // 
            // lblBrandCode
            // 
            lblBrandCode.AutoSize = true;
            lblBrandCode.Font = new Font("Segoe UI", 9F);
            lblBrandCode.Location = new Point(21, 50);
            lblBrandCode.Margin = new Padding(4, 0, 4, 0);
            lblBrandCode.Name = "lblBrandCode";
            lblBrandCode.Size = new Size(114, 25);
            lblBrandCode.TabIndex = 10;
            lblBrandCode.Text = "Brand Code :";
            // 
            // txtBrandCode
            // 
            txtBrandCode.Font = new Font("Segoe UI", 9F);
            txtBrandCode.Location = new Point(171, 45);
            txtBrandCode.Margin = new Padding(4, 5, 4, 5);
            txtBrandCode.Name = "txtBrandCode";
            txtBrandCode.Size = new Size(170, 31);
            txtBrandCode.TabIndex = 0;
            txtBrandCode.Text = "BRD0001";
            // 
            // lblBrandName
            // 
            lblBrandName.AutoSize = true;
            lblBrandName.Font = new Font("Segoe UI", 9F);
            lblBrandName.Location = new Point(21, 108);
            lblBrandName.Margin = new Padding(4, 0, 4, 0);
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Size = new Size(119, 25);
            lblBrandName.TabIndex = 11;
            lblBrandName.Text = "Brand Name :";
            // 
            // txtBrandName
            // 
            txtBrandName.Font = new Font("Segoe UI", 9F);
            txtBrandName.Location = new Point(171, 103);
            txtBrandName.Margin = new Padding(4, 5, 4, 5);
            txtBrandName.Name = "txtBrandName";
            txtBrandName.Size = new Size(355, 31);
            txtBrandName.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.Location = new Point(21, 167);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(111, 25);
            lblDescription.TabIndex = 12;
            lblDescription.Text = "Description :";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9F);
            txtDescription.Location = new Point(171, 162);
            txtDescription.Margin = new Padding(4, 5, 4, 5);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(498, 64);
            txtDescription.TabIndex = 2;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI", 9F);
            chkIsActive.Location = new Point(171, 245);
            chkIsActive.Margin = new Padding(4, 5, 4, 5);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(86, 29);
            chkIsActive.TabIndex = 3;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // pnlActionButtons
            // 
            pnlActionButtons.Controls.Add(btnSave);
            pnlActionButtons.Controls.Add(btnUpdate);
            pnlActionButtons.Controls.Add(btnDelete);
            pnlActionButtons.Controls.Add(btnNew);
            pnlActionButtons.Controls.Add(btnRefresh);
            pnlActionButtons.Controls.Add(btnClose);
            pnlActionButtons.Location = new Point(21, 333);
            pnlActionButtons.Margin = new Padding(4, 5, 4, 5);
            pnlActionButtons.Name = "pnlActionButtons";
            pnlActionButtons.Size = new Size(1057, 75);
            pnlActionButtons.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(14, 13);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 50);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(136, 13);
            btnUpdate.Margin = new Padding(4, 5, 4, 5);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(107, 50);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(257, 13);
            btnDelete.Margin = new Padding(4, 5, 4, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(107, 50);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(379, 13);
            btnNew.Margin = new Padding(4, 5, 4, 5);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(107, 50);
            btnNew.TabIndex = 7;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(500, 13);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(107, 50);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(621, 13);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(107, 50);
            btnClose.TabIndex = 9;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Location = new Point(21, 425);
            pnlSearch.Margin = new Padding(4, 5, 4, 5);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1057, 58);
            pnlSearch.TabIndex = 2;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F);
            lblSearch.Location = new Point(7, 13);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(73, 25);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search :";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Location = new Point(93, 8);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(498, 31);
            txtSearch.TabIndex = 10;
            // 
            // grpBrandList
            // 
            grpBrandList.Controls.Add(dgvBrands);
            grpBrandList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBrandList.Location = new Point(21, 492);
            grpBrandList.Margin = new Padding(4, 5, 4, 5);
            grpBrandList.Name = "grpBrandList";
            grpBrandList.Padding = new Padding(4, 5, 4, 5);
            grpBrandList.Size = new Size(1057, 367);
            grpBrandList.TabIndex = 3;
            grpBrandList.TabStop = false;
            grpBrandList.Text = "Brand List";
            // 
            // dgvBrands
            // 
            dgvBrands.AllowUserToAddRows = false;
            dgvBrands.BackgroundColor = Color.White;
            dgvBrands.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBrands.Dock = DockStyle.Fill;
            dgvBrands.Font = new Font("Segoe UI", 9F);
            dgvBrands.Location = new Point(4, 31);
            dgvBrands.Margin = new Padding(4, 5, 4, 5);
            dgvBrands.Name = "dgvBrands";
            dgvBrands.ReadOnly = true;
            dgvBrands.RowHeadersWidth = 62;
            dgvBrands.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBrands.Size = new Size(1049, 331);
            dgvBrands.TabIndex = 11;
            dgvBrands.CellClick += dgvBrands_CellClick;
            dgvBrands.CellDoubleClick += dgvBrands_CellDoubleClick;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9F);
            lblRecordCount.Location = new Point(21, 875);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(99, 25);
            lblRecordCount.TabIndex = 4;
            lblRecordCount.Text = "Records : 0";
            // 
            // BrandForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1120, 1050);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "BrandForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Brand Master";
            WindowState = FormWindowState.Maximized;
            Load += BrandForm_Load;
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            pnlMainContainer.PerformLayout();
            grpBrandInfo.ResumeLayout(false);
            grpBrandInfo.PerformLayout();
            pnlActionButtons.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpBrandList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBrands).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
            private System.Windows.Forms.Label lblHeaderTitle;
            private System.Windows.Forms.Button btnHeaderClose;
            private System.Windows.Forms.Panel pnlMainContainer;
            private System.Windows.Forms.GroupBox grpBrandInfo;
            private System.Windows.Forms.Label lblBrandCode;
            private System.Windows.Forms.TextBox txtBrandCode;
            private System.Windows.Forms.Label lblBrandName;
            private System.Windows.Forms.TextBox txtBrandName;
            private System.Windows.Forms.Label lblDescription;
            private System.Windows.Forms.TextBox txtDescription;
            private System.Windows.Forms.CheckBox chkIsActive;
            private System.Windows.Forms.Panel pnlActionButtons;
            private System.Windows.Forms.Button btnSave;
            private System.Windows.Forms.Button btnUpdate;
            private System.Windows.Forms.Button btnDelete;
            private System.Windows.Forms.Button btnNew;
            private System.Windows.Forms.Button btnRefresh;
            private System.Windows.Forms.Button btnClose;
            private System.Windows.Forms.Panel pnlSearch;
            private System.Windows.Forms.Label lblSearch;
            private System.Windows.Forms.TextBox txtSearch;
            private System.Windows.Forms.GroupBox grpBrandList;
            private System.Windows.Forms.DataGridView dgvBrands;
            private System.Windows.Forms.Label lblRecordCount;
        }
    
}