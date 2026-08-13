namespace StoreProERP.Forms
{
    partial class PurchaseListForm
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
            lblRecordCount = new Label();
            grpSearchFilters = new GroupBox();
            lblPurchaseNo = new Label();
            txtSearchPurchaseNo = new TextBox();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblFromDate = new Label();
            dtpFromDate = new DateTimePicker();
            lblToDate = new Label();
            dtpToDate = new DateTimePicker();
            chkIncludeCancelled = new CheckBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            grpGridArea = new GroupBox();
            dgvPurchases = new DataGridView();
            pnlFooterButtons = new Panel();
            btnPurchaseReturn = new Button();
            btnView = new Button();
            btnCancelPurchase = new Button();
            btnPrint = new Button();
            btnClose = new Button();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpSearchFilters.SuspendLayout();
            grpGridArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchases).BeginInit();
            pnlFooterButtons.SuspendLayout();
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
            lblHeaderTitle.Size = new Size(136, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Purchase List";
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
            pnlMainContainer.Controls.Add(lblRecordCount);
            pnlMainContainer.Controls.Add(grpSearchFilters);
            pnlMainContainer.Controls.Add(grpGridArea);
            pnlMainContainer.Controls.Add(pnlFooterButtons);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 58);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(21, 25, 21, 25);
            pnlMainContainer.Size = new Size(1120, 877);
            pnlMainContainer.TabIndex = 101;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Location = new Point(25, 668);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(75, 25);
            lblRecordCount.TabIndex = 14;
            lblRecordCount.Text = "Records";
            // 
            // grpSearchFilters
            // 
            grpSearchFilters.Controls.Add(lblPurchaseNo);
            grpSearchFilters.Controls.Add(txtSearchPurchaseNo);
            grpSearchFilters.Controls.Add(lblSupplier);
            grpSearchFilters.Controls.Add(cmbSupplier);
            grpSearchFilters.Controls.Add(lblFromDate);
            grpSearchFilters.Controls.Add(dtpFromDate);
            grpSearchFilters.Controls.Add(lblToDate);
            grpSearchFilters.Controls.Add(dtpToDate);
            grpSearchFilters.Controls.Add(chkIncludeCancelled);
            grpSearchFilters.Controls.Add(btnSearch);
            grpSearchFilters.Controls.Add(btnRefresh);
            grpSearchFilters.Font = new Font("Segoe UI", 9F);
            grpSearchFilters.Location = new Point(21, 17);
            grpSearchFilters.Margin = new Padding(4, 5, 4, 5);
            grpSearchFilters.Name = "grpSearchFilters";
            grpSearchFilters.Padding = new Padding(4, 5, 4, 5);
            grpSearchFilters.Size = new Size(1057, 217);
            grpSearchFilters.TabIndex = 0;
            grpSearchFilters.TabStop = false;
            // 
            // lblPurchaseNo
            // 
            lblPurchaseNo.AutoSize = true;
            lblPurchaseNo.Location = new Point(21, 42);
            lblPurchaseNo.Margin = new Padding(4, 0, 4, 0);
            lblPurchaseNo.Name = "lblPurchaseNo";
            lblPurchaseNo.Size = new Size(120, 25);
            lblPurchaseNo.TabIndex = 10;
            lblPurchaseNo.Text = "Purchase No :";
            // 
            // txtSearchPurchaseNo
            // 
            txtSearchPurchaseNo.Location = new Point(143, 37);
            txtSearchPurchaseNo.Margin = new Padding(4, 5, 4, 5);
            txtSearchPurchaseNo.Name = "txtSearchPurchaseNo";
            txtSearchPurchaseNo.Size = new Size(170, 31);
            txtSearchPurchaseNo.TabIndex = 0;
            txtSearchPurchaseNo.KeyDown += txtSearchPurchaseNo_KeyDown;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(343, 42);
            lblSupplier.Margin = new Padding(4, 0, 4, 0);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(86, 25);
            lblSupplier.TabIndex = 11;
            lblSupplier.Text = "Supplier :";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(431, 37);
            cmbSupplier.Margin = new Padding(4, 5, 4, 5);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(313, 33);
            cmbSupplier.TabIndex = 1;
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Location = new Point(21, 97);
            lblFromDate.Margin = new Padding(4, 0, 4, 0);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(63, 25);
            lblFromDate.TabIndex = 12;
            lblFromDate.Text = "From :";
            // 
            // dtpFromDate
            // 
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.Location = new Point(86, 92);
            dtpFromDate.Margin = new Padding(4, 5, 4, 5);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(155, 31);
            dtpFromDate.TabIndex = 2;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Location = new Point(264, 97);
            lblToDate.Margin = new Padding(4, 0, 4, 0);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(39, 25);
            lblToDate.TabIndex = 13;
            lblToDate.Text = "To :";
            // 
            // dtpToDate
            // 
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.Location = new Point(307, 92);
            dtpToDate.Margin = new Padding(4, 5, 4, 5);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(155, 31);
            dtpToDate.TabIndex = 3;
            // 
            // chkIncludeCancelled
            // 
            chkIncludeCancelled.AutoSize = true;
            chkIncludeCancelled.Checked = true;
            chkIncludeCancelled.CheckState = CheckState.Checked;
            chkIncludeCancelled.Location = new Point(493, 95);
            chkIncludeCancelled.Margin = new Padding(4, 5, 4, 5);
            chkIncludeCancelled.Name = "chkIncludeCancelled";
            chkIncludeCancelled.Size = new Size(175, 29);
            chkIncludeCancelled.TabIndex = 4;
            chkIncludeCancelled.Text = "Include Cancelled";
            chkIncludeCancelled.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(214, 150);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(114, 47);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(343, 150);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(114, 47);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // grpGridArea
            // 
            grpGridArea.Controls.Add(dgvPurchases);
            grpGridArea.Font = new Font("Segoe UI", 9F);
            grpGridArea.Location = new Point(21, 253);
            grpGridArea.Margin = new Padding(4, 5, 4, 5);
            grpGridArea.Name = "grpGridArea";
            grpGridArea.Padding = new Padding(4, 5, 4, 5);
            grpGridArea.Size = new Size(1057, 410);
            grpGridArea.TabIndex = 1;
            grpGridArea.TabStop = false;
            // 
            // dgvPurchases
            // 
            dgvPurchases.AllowUserToAddRows = false;
            dgvPurchases.AllowUserToDeleteRows = false;
            dgvPurchases.BackgroundColor = Color.White;
            dgvPurchases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPurchases.Dock = DockStyle.Fill;
            dgvPurchases.Location = new Point(4, 29);
            dgvPurchases.Margin = new Padding(4, 5, 4, 5);
            dgvPurchases.Name = "dgvPurchases";
            dgvPurchases.ReadOnly = true;
            dgvPurchases.RowHeadersWidth = 62;
            dgvPurchases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchases.Size = new Size(1049, 376);
            dgvPurchases.TabIndex = 0;
            dgvPurchases.CellContentClick += dgvPurchases_CellContentClick;
            dgvPurchases.CellDoubleClick += dgvPurchases_CellDoubleClick;
            dgvPurchases.DataBindingComplete += dgvPurchases_DataBindingComplete;
            dgvPurchases.RowPrePaint += dgvPurchases_RowPrePaint;
            dgvPurchases.SelectionChanged += dgvPurchases_SelectionChanged;
            // 
            // pnlFooterButtons
            // 
            pnlFooterButtons.Controls.Add(btnPurchaseReturn);
            pnlFooterButtons.Controls.Add(btnView);
            pnlFooterButtons.Controls.Add(btnCancelPurchase);
            pnlFooterButtons.Controls.Add(btnPrint);
            pnlFooterButtons.Controls.Add(btnClose);
            pnlFooterButtons.Location = new Point(21, 757);
            pnlFooterButtons.Margin = new Padding(4, 5, 4, 5);
            pnlFooterButtons.Name = "pnlFooterButtons";
            pnlFooterButtons.Size = new Size(1053, 75);
            pnlFooterButtons.TabIndex = 2;
            // 
            // btnPurchaseReturn
            // 
            btnPurchaseReturn.Location = new Point(814, 14);
            btnPurchaseReturn.Name = "btnPurchaseReturn";
            btnPurchaseReturn.Size = new Size(157, 50);
            btnPurchaseReturn.TabIndex = 4;
            btnPurchaseReturn.Text = "Purchase Return";
            btnPurchaseReturn.UseVisualStyleBackColor = true;
            btnPurchaseReturn.Click += btnPurchaseReturn_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(61, 14);
            btnView.Margin = new Padding(4, 5, 4, 5);
            btnView.Name = "btnView";
            btnView.Size = new Size(114, 50);
            btnView.TabIndex = 0;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnCancelPurchase
            // 
            btnCancelPurchase.Location = new Point(189, 14);
            btnCancelPurchase.Margin = new Padding(4, 5, 4, 5);
            btnCancelPurchase.Name = "btnCancelPurchase";
            btnCancelPurchase.Size = new Size(171, 50);
            btnCancelPurchase.TabIndex = 1;
            btnCancelPurchase.Text = "Cancel Purchase";
            btnCancelPurchase.UseVisualStyleBackColor = true;
            btnCancelPurchase.Click += btnCancelPurchase_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(375, 14);
            btnPrint.Margin = new Padding(4, 5, 4, 5);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(114, 50);
            btnPrint.TabIndex = 2;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(503, 14);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(114, 50);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // PurchaseListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 935);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "PurchaseListForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Purchase List";
            WindowState = FormWindowState.Maximized;
            Load += PurchaseListForm_Load;
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            pnlMainContainer.PerformLayout();
            grpSearchFilters.ResumeLayout(false);
            grpSearchFilters.PerformLayout();
            grpGridArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPurchases).EndInit();
            pnlFooterButtons.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Button btnHeaderClose;
        private System.Windows.Forms.Panel pnlMainContainer;
        private System.Windows.Forms.GroupBox grpSearchFilters;
        private System.Windows.Forms.Label lblPurchaseNo;
        private System.Windows.Forms.TextBox txtSearchPurchaseNo;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.CheckBox chkIncludeCancelled;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpGridArea;
        private System.Windows.Forms.DataGridView dgvPurchases;
        private System.Windows.Forms.Panel pnlFooterButtons;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnCancelPurchase;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClose;
        private Label lblRecordCount;
        private Button btnPurchaseReturn;
    }
}