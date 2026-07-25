namespace StoreProERP.Forms.Master
{
   
        partial class CategoryForm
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
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            chkIsActive = new CheckBox();
            btnNew = new Button();
            btnSave = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dgvCategories = new DataGridView();
            colCategoryId = new DataGridViewTextBoxColumn();
            colCategoryName = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colIsActive = new DataGridViewCheckBoxColumn();
            lblRecordCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(20, 20);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(149, 25);
            lblCategoryName.TabIndex = 0;
            lblCategoryName.Text = "Category Name *";
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(20, 48);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(300, 31);
            txtCategoryName.TabIndex = 1;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 80);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(102, 25);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(20, 108);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(300, 31);
            txtDescription.TabIndex = 3;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(20, 140);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(86, 29);
            chkIsActive.TabIndex = 4;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(12, 175);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(75, 28);
            btnNew.TabIndex = 5;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(103, 175);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 28);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(184, 175);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 28);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(276, 175);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 28);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(357, 175);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 28);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(455, 175);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 28);
            btnClose.TabIndex = 10;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(20, 230);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(73, 25);
            lblSearch.TabIndex = 11;
            lblSearch.Text = "Search :";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 250);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 31);
            txtSearch.TabIndex = 12;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.AllowUserToResizeRows = false;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Columns.AddRange(new DataGridViewColumn[] { colCategoryId, colCategoryName, colDescription, colIsActive });
            dgvCategories.Location = new Point(20, 287);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersWidth = 62;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(769, 200);
            dgvCategories.TabIndex = 13;
            dgvCategories.CellClick += dgvCategories_CellClick;
            dgvCategories.CellDoubleClick += dgvCategories_CellDoubleClick;
            // 
            // colCategoryId
            // 
            colCategoryId.DataPropertyName = "CategoryId";
            colCategoryId.HeaderText = "ID";
            colCategoryId.MinimumWidth = 8;
            colCategoryId.Name = "colCategoryId";
            colCategoryId.ReadOnly = true;
            colCategoryId.Width = 70;
            // 
            // colCategoryName
            // 
            colCategoryName.DataPropertyName = "CategoryName";
            colCategoryName.HeaderText = "Category Name";
            colCategoryName.MinimumWidth = 8;
            colCategoryName.Name = "colCategoryName";
            colCategoryName.ReadOnly = true;
            colCategoryName.Width = 220;
            // 
            // colDescription
            // 
            colDescription.DataPropertyName = "Description";
            colDescription.HeaderText = "Description";
            colDescription.MinimumWidth = 8;
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            colDescription.Width = 250;
            // 
            // colIsActive
            // 
            colIsActive.DataPropertyName = "IsActive";
            colIsActive.HeaderText = "Active";
            colIsActive.MinimumWidth = 8;
            colIsActive.Name = "colIsActive";
            colIsActive.ReadOnly = true;
            colIsActive.Width = 70;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Location = new Point(38, 496);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(59, 25);
            lblRecordCount.TabIndex = 14;
            lblRecordCount.Text = "label1";
            // 
            // CategoryForm
            // 
            ClientSize = new Size(886, 553);
            Controls.Add(lblRecordCount);
            Controls.Add(dgvCategories);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnSave);
            Controls.Add(btnNew);
            Controls.Add(chkIsActive);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(lblCategoryName);
            Name = "CategoryForm";
            Text = "Category Form";
            Load += CategoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCategoryName;
            private System.Windows.Forms.TextBox txtCategoryName;
            private System.Windows.Forms.Label lblDescription;
            private System.Windows.Forms.TextBox txtDescription;
            private System.Windows.Forms.CheckBox chkIsActive;
            private System.Windows.Forms.Button btnNew;
            private System.Windows.Forms.Button btnSave;
            private System.Windows.Forms.Button btnUpdate;
            private System.Windows.Forms.Button btnDelete;
            private System.Windows.Forms.Button btnRefresh;
            private System.Windows.Forms.Button btnClose;
            private System.Windows.Forms.Label lblSearch;
            private System.Windows.Forms.TextBox txtSearch;
            private System.Windows.Forms.DataGridView dgvCategories;
            private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryId;
            private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryName;
            private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
            private System.Windows.Forms.DataGridViewCheckBoxColumn colIsActive;
        private Label lblRecordCount;
    }
}