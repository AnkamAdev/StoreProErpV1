namespace StoreProERP.Forms.Master
{
    partial class UnitForm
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
            grpUnitInfo = new GroupBox();
            lblUnitCode = new Label();
            txtUnitCode = new TextBox();
            lblUnitName = new Label();
            txtUnitName = new TextBox();
            lblShortName = new Label();
            txtShortName = new TextBox();
            lblDecimalPlaces = new Label();
            nudDecimalPlaces = new NumericUpDown();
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
            grpUnitList = new GroupBox();
            dgvUnits = new DataGridView();
            lblRecordCount = new Label();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpUnitInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDecimalPlaces).BeginInit();
            pnlActionButtons.SuspendLayout();
            pnlSearch.SuspendLayout();
            grpUnitList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUnits).BeginInit();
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
            lblHeaderTitle.Size = new Size(124, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Unit Master";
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
            pnlMainContainer.Controls.Add(grpUnitInfo);
            pnlMainContainer.Controls.Add(pnlActionButtons);
            pnlMainContainer.Controls.Add(pnlSearch);
            pnlMainContainer.Controls.Add(grpUnitList);
            pnlMainContainer.Controls.Add(lblRecordCount);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 58);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(21, 25, 21, 25);
            pnlMainContainer.Size = new Size(1120, 1044);
            pnlMainContainer.TabIndex = 101;
            // 
            // grpUnitInfo
            // 
            grpUnitInfo.Controls.Add(lblUnitCode);
            grpUnitInfo.Controls.Add(txtUnitCode);
            grpUnitInfo.Controls.Add(lblUnitName);
            grpUnitInfo.Controls.Add(txtUnitName);
            grpUnitInfo.Controls.Add(lblShortName);
            grpUnitInfo.Controls.Add(txtShortName);
            grpUnitInfo.Controls.Add(lblDecimalPlaces);
            grpUnitInfo.Controls.Add(nudDecimalPlaces);
            grpUnitInfo.Controls.Add(lblDescription);
            grpUnitInfo.Controls.Add(txtDescription);
            grpUnitInfo.Controls.Add(chkIsActive);
            grpUnitInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpUnitInfo.Location = new Point(21, 17);
            grpUnitInfo.Margin = new Padding(4, 5, 4, 5);
            grpUnitInfo.Name = "grpUnitInfo";
            grpUnitInfo.Padding = new Padding(4, 5, 4, 5);
            grpUnitInfo.Size = new Size(1057, 400);
            grpUnitInfo.TabIndex = 0;
            grpUnitInfo.TabStop = false;
            grpUnitInfo.Text = "Unit Information";
            // 
            // lblUnitCode
            // 
            lblUnitCode.AutoSize = true;
            lblUnitCode.Font = new Font("Segoe UI", 9F);
            lblUnitCode.Location = new Point(21, 50);
            lblUnitCode.Margin = new Padding(4, 0, 4, 0);
            lblUnitCode.Name = "lblUnitCode";
            lblUnitCode.Size = new Size(100, 25);
            lblUnitCode.TabIndex = 10;
            lblUnitCode.Text = "Unit Code :";
            // 
            // txtUnitCode
            // 
            txtUnitCode.Font = new Font("Segoe UI", 9F);
            txtUnitCode.Location = new Point(171, 45);
            txtUnitCode.Margin = new Padding(4, 5, 4, 5);
            txtUnitCode.Name = "txtUnitCode";
            txtUnitCode.Size = new Size(170, 31);
            txtUnitCode.TabIndex = 0;
            txtUnitCode.Text = "UNT0001";
            // 
            // lblUnitName
            // 
            lblUnitName.AutoSize = true;
            lblUnitName.Font = new Font("Segoe UI", 9F);
            lblUnitName.Location = new Point(21, 108);
            lblUnitName.Margin = new Padding(4, 0, 4, 0);
            lblUnitName.Name = "lblUnitName";
            lblUnitName.Size = new Size(105, 25);
            lblUnitName.TabIndex = 11;
            lblUnitName.Text = "Unit Name :";
            // 
            // txtUnitName
            // 
            txtUnitName.Font = new Font("Segoe UI", 9F);
            txtUnitName.Location = new Point(171, 103);
            txtUnitName.Margin = new Padding(4, 5, 4, 5);
            txtUnitName.Name = "txtUnitName";
            txtUnitName.Size = new Size(355, 31);
            txtUnitName.TabIndex = 1;
            // 
            // lblShortName
            // 
            lblShortName.AutoSize = true;
            lblShortName.Font = new Font("Segoe UI", 9F);
            lblShortName.Location = new Point(21, 167);
            lblShortName.Margin = new Padding(4, 0, 4, 0);
            lblShortName.Name = "lblShortName";
            lblShortName.Size = new Size(116, 25);
            lblShortName.TabIndex = 12;
            lblShortName.Text = "Short Name :";
            // 
            // txtShortName
            // 
            txtShortName.Font = new Font("Segoe UI", 9F);
            txtShortName.Location = new Point(171, 162);
            txtShortName.Margin = new Padding(4, 5, 4, 5);
            txtShortName.Name = "txtShortName";
            txtShortName.Size = new Size(170, 31);
            txtShortName.TabIndex = 2;
            // 
            // lblDecimalPlaces
            // 
            lblDecimalPlaces.AutoSize = true;
            lblDecimalPlaces.Font = new Font("Segoe UI", 9F);
            lblDecimalPlaces.Location = new Point(21, 225);
            lblDecimalPlaces.Margin = new Padding(4, 0, 4, 0);
            lblDecimalPlaces.Name = "lblDecimalPlaces";
            lblDecimalPlaces.Size = new Size(137, 25);
            lblDecimalPlaces.TabIndex = 13;
            lblDecimalPlaces.Text = "Decimal Places :";
            // 
            // nudDecimalPlaces
            // 
            nudDecimalPlaces.Font = new Font("Segoe UI", 9F);
            nudDecimalPlaces.Location = new Point(171, 220);
            nudDecimalPlaces.Margin = new Padding(4, 5, 4, 5);
            nudDecimalPlaces.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            nudDecimalPlaces.Name = "nudDecimalPlaces";
            nudDecimalPlaces.Size = new Size(86, 31);
            nudDecimalPlaces.TabIndex = 3;
            nudDecimalPlaces.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.Location = new Point(21, 283);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(111, 25);
            lblDescription.TabIndex = 14;
            lblDescription.Text = "Description :";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9F);
            txtDescription.Location = new Point(171, 278);
            txtDescription.Margin = new Padding(4, 5, 4, 5);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(498, 64);
            txtDescription.TabIndex = 4;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI", 9F);
            chkIsActive.Location = new Point(171, 353);
            chkIsActive.Margin = new Padding(4, 5, 4, 5);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(86, 29);
            chkIsActive.TabIndex = 5;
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
            pnlActionButtons.Location = new Point(21, 433);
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
            btnSave.TabIndex = 6;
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
            btnUpdate.TabIndex = 7;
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
            btnDelete.TabIndex = 8;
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
            btnNew.TabIndex = 9;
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
            btnRefresh.TabIndex = 10;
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
            btnClose.TabIndex = 11;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Location = new Point(21, 525);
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
            txtSearch.TabIndex = 12;
            // 
            // grpUnitList
            // 
            grpUnitList.Controls.Add(dgvUnits);
            grpUnitList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpUnitList.Location = new Point(21, 592);
            grpUnitList.Margin = new Padding(4, 5, 4, 5);
            grpUnitList.Name = "grpUnitList";
            grpUnitList.Padding = new Padding(4, 5, 4, 5);
            grpUnitList.Size = new Size(1057, 333);
            grpUnitList.TabIndex = 3;
            grpUnitList.TabStop = false;
            grpUnitList.Text = "Unit List";
            // 
            // dgvUnits
            // 
            dgvUnits.AllowUserToAddRows = false;
            dgvUnits.BackgroundColor = Color.White;
            dgvUnits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUnits.Dock = DockStyle.Fill;
            dgvUnits.Font = new Font("Segoe UI", 9F);
            dgvUnits.Location = new Point(4, 31);
            dgvUnits.Margin = new Padding(4, 5, 4, 5);
            dgvUnits.Name = "dgvUnits";
            dgvUnits.ReadOnly = true;
            dgvUnits.RowHeadersWidth = 62;
            dgvUnits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUnits.Size = new Size(1049, 297);
            dgvUnits.TabIndex = 13;
            dgvUnits.CellClick += dgvUnits_CellClick;
            dgvUnits.CellDoubleClick += dgvUnits_CellDoubleClick;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9F);
            lblRecordCount.Location = new Point(21, 942);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(99, 25);
            lblRecordCount.TabIndex = 4;
            lblRecordCount.Text = "Records : 0";
            // 
            // UnitForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1120, 1102);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "UnitForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Unit Master";
            WindowState = FormWindowState.Maximized;
            Load += UnitForm_Load;
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            pnlMainContainer.PerformLayout();
            grpUnitInfo.ResumeLayout(false);
            grpUnitInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDecimalPlaces).EndInit();
            pnlActionButtons.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpUnitList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUnits).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Button btnHeaderClose;
        private System.Windows.Forms.Panel pnlMainContainer;
        private System.Windows.Forms.GroupBox grpUnitInfo;
        private System.Windows.Forms.Label lblUnitCode;
        private System.Windows.Forms.TextBox txtUnitCode;
        private System.Windows.Forms.Label lblUnitName;
        private System.Windows.Forms.TextBox txtUnitName;
        private System.Windows.Forms.Label lblShortName;
        private System.Windows.Forms.TextBox txtShortName;
        private System.Windows.Forms.Label lblDecimalPlaces;
        private System.Windows.Forms.NumericUpDown nudDecimalPlaces;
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
        private System.Windows.Forms.GroupBox grpUnitList;
        private System.Windows.Forms.DataGridView dgvUnits;
        private System.Windows.Forms.Label lblRecordCount;
    }
}