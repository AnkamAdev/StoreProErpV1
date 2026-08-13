namespace StoreProERP.Forms
{
    partial class SalesListForm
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlTopHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlMainContainer = new Panel();
            grpSearch = new GroupBox();
            lblSaleNoSearch = new Label();
            txtSaleNoSearch = new TextBox();
            lblCustomerSearch = new Label();
            cmbCustomerSearch = new ComboBox();
            lblFromDate = new Label();
            dtpFromDate = new DateTimePicker();
            lblToDate = new Label();
            dtpToDate = new DateTimePicker();
            chkIncludeCancelled = new CheckBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            dgvSales = new DataGridView();
            lblRecordCount = new Label();
            pnlActionButtons = new Panel();
            btnView = new Button();
            btnCancelSale = new Button();
            btnPrintInvoice = new Button();
            btnClose = new Button();
            btnSalesReturn = new Button();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            pnlActionButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopHeader
            // 
            pnlTopHeader.BackColor = Color.LightGray;
            pnlTopHeader.Controls.Add(lblHeaderTitle);
            pnlTopHeader.Dock = DockStyle.Top;
            pnlTopHeader.Location = new Point(0, 0);
            pnlTopHeader.Margin = new Padding(4, 5, 4, 5);
            pnlTopHeader.Name = "pnlTopHeader";
            pnlTopHeader.Size = new Size(977, 58);
            pnlTopHeader.TabIndex = 100;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Anchor = AnchorStyles.Top;
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(429, 13);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(114, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "SALES LIST";
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.Controls.Add(grpSearch);
            pnlMainContainer.Controls.Add(dgvSales);
            pnlMainContainer.Controls.Add(lblRecordCount);
            pnlMainContainer.Controls.Add(pnlActionButtons);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 58);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(21, 25, 21, 25);
            pnlMainContainer.Size = new Size(977, 777);
            pnlMainContainer.TabIndex = 101;
            pnlMainContainer.Paint += pnlMainContainer_Paint;
            // 
            // grpSearch
            // 
            grpSearch.Controls.Add(lblSaleNoSearch);
            grpSearch.Controls.Add(txtSaleNoSearch);
            grpSearch.Controls.Add(lblCustomerSearch);
            grpSearch.Controls.Add(cmbCustomerSearch);
            grpSearch.Controls.Add(lblFromDate);
            grpSearch.Controls.Add(dtpFromDate);
            grpSearch.Controls.Add(lblToDate);
            grpSearch.Controls.Add(dtpToDate);
            grpSearch.Controls.Add(chkIncludeCancelled);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(btnRefresh);
            grpSearch.Dock = DockStyle.Top;
            grpSearch.Location = new Point(21, 25);
            grpSearch.Margin = new Padding(4, 5, 4, 5);
            grpSearch.Name = "grpSearch";
            grpSearch.Padding = new Padding(4, 5, 4, 5);
            grpSearch.Size = new Size(935, 253);
            grpSearch.TabIndex = 0;
            grpSearch.TabStop = false;
            grpSearch.Text = "Search";
            // 
            // lblSaleNoSearch
            // 
            lblSaleNoSearch.AutoSize = true;
            lblSaleNoSearch.Location = new Point(29, 33);
            lblSaleNoSearch.Margin = new Padding(4, 0, 4, 0);
            lblSaleNoSearch.Name = "lblSaleNoSearch";
            lblSaleNoSearch.Size = new Size(73, 25);
            lblSaleNoSearch.TabIndex = 0;
            lblSaleNoSearch.Text = "Sale No";
            // 
            // txtSaleNoSearch
            // 
            txtSaleNoSearch.Location = new Point(129, 28);
            txtSaleNoSearch.Margin = new Padding(4, 5, 4, 5);
            txtSaleNoSearch.Name = "txtSaleNoSearch";
            txtSaleNoSearch.Size = new Size(184, 31);
            txtSaleNoSearch.TabIndex = 1;
            // 
            // lblCustomerSearch
            // 
            lblCustomerSearch.AutoSize = true;
            lblCustomerSearch.Location = new Point(343, 33);
            lblCustomerSearch.Margin = new Padding(4, 0, 4, 0);
            lblCustomerSearch.Name = "lblCustomerSearch";
            lblCustomerSearch.Size = new Size(89, 25);
            lblCustomerSearch.TabIndex = 2;
            lblCustomerSearch.Text = "Customer";
            // 
            // cmbCustomerSearch
            // 
            cmbCustomerSearch.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomerSearch.FormattingEnabled = true;
            cmbCustomerSearch.Location = new Point(443, 28);
            cmbCustomerSearch.Margin = new Padding(4, 5, 4, 5);
            cmbCustomerSearch.Name = "cmbCustomerSearch";
            cmbCustomerSearch.Size = new Size(284, 33);
            cmbCustomerSearch.TabIndex = 3;
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Location = new Point(29, 91);
            lblFromDate.Margin = new Padding(4, 0, 4, 0);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(96, 25);
            lblFromDate.TabIndex = 4;
            lblFromDate.Text = "From Date";
            // 
            // dtpFromDate
            // 
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.Location = new Point(129, 86);
            dtpFromDate.Margin = new Padding(4, 5, 4, 5);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(184, 31);
            dtpFromDate.TabIndex = 5;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Location = new Point(343, 91);
            lblToDate.Margin = new Padding(4, 0, 4, 0);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(72, 25);
            lblToDate.TabIndex = 6;
            lblToDate.Text = "To Date";
            // 
            // dtpToDate
            // 
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.Location = new Point(443, 86);
            dtpToDate.Margin = new Padding(4, 5, 4, 5);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(184, 31);
            dtpToDate.TabIndex = 7;
            // 
            // chkIncludeCancelled
            // 
            chkIncludeCancelled.AutoSize = true;
            chkIncludeCancelled.Location = new Point(29, 134);
            chkIncludeCancelled.Margin = new Padding(4, 5, 4, 5);
            chkIncludeCancelled.Name = "chkIncludeCancelled";
            chkIncludeCancelled.Size = new Size(175, 29);
            chkIncludeCancelled.TabIndex = 8;
            chkIncludeCancelled.Text = "Include Cancelled";
            chkIncludeCancelled.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(29, 182);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(121, 50);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(164, 182);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(121, 50);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.BackgroundColor = Color.White;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvSales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvSales.DefaultCellStyle = dataGridViewCellStyle4;
            dgvSales.Location = new Point(18, 302);
            dgvSales.Margin = new Padding(4, 5, 4, 5);
            dgvSales.MultiSelect = false;
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersWidth = 62;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(934, 298);
            dgvSales.TabIndex = 1;
            dgvSales.CellDoubleClick += dgvSales_CellDoubleClick;
            dgvSales.CellFormatting += dgvSales_CellFormatting;
            dgvSales.SelectionChanged += dgvSales_SelectionChanged;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9F);
            lblRecordCount.Location = new Point(18, 625);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(99, 25);
            lblRecordCount.TabIndex = 2;
            lblRecordCount.Text = "Records : 0";
            // 
            // pnlActionButtons
            // 
            pnlActionButtons.Controls.Add(btnSalesReturn);
            pnlActionButtons.Controls.Add(btnView);
            pnlActionButtons.Controls.Add(btnCancelSale);
            pnlActionButtons.Controls.Add(btnPrintInvoice);
            pnlActionButtons.Controls.Add(btnClose);
            pnlActionButtons.Location = new Point(18, 675);
            pnlActionButtons.Margin = new Padding(4, 5, 4, 5);
            pnlActionButtons.Name = "pnlActionButtons";
            pnlActionButtons.Size = new Size(934, 75);
            pnlActionButtons.TabIndex = 3;
            // 
            // btnView
            // 
            btnView.Location = new Point(0, 13);
            btnView.Margin = new Padding(4, 5, 4, 5);
            btnView.Name = "btnView";
            btnView.Size = new Size(121, 50);
            btnView.TabIndex = 0;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnCancelSale
            // 
            btnCancelSale.Location = new Point(136, 13);
            btnCancelSale.Margin = new Padding(4, 5, 4, 5);
            btnCancelSale.Name = "btnCancelSale";
            btnCancelSale.Size = new Size(143, 50);
            btnCancelSale.TabIndex = 1;
            btnCancelSale.Text = "Cancel Sale";
            btnCancelSale.UseVisualStyleBackColor = true;
            btnCancelSale.Click += btnCancelSale_Click;
            // 
            // btnPrintInvoice
            // 
            btnPrintInvoice.Location = new Point(293, 13);
            btnPrintInvoice.Margin = new Padding(4, 5, 4, 5);
            btnPrintInvoice.Name = "btnPrintInvoice";
            btnPrintInvoice.Size = new Size(121, 50);
            btnPrintInvoice.TabIndex = 2;
            btnPrintInvoice.Text = "Print Invoice";
            btnPrintInvoice.UseVisualStyleBackColor = true;
            btnPrintInvoice.Click += btnPrintInvoice_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(429, 13);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(121, 50);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnSalesReturn
            // 
            btnSalesReturn.Location = new Point(741, 13);
            btnSalesReturn.Name = "btnSalesReturn";
            btnSalesReturn.Size = new Size(141, 50);
            btnSalesReturn.TabIndex = 4;
            btnSalesReturn.Text = "Sales Return";
            btnSalesReturn.UseVisualStyleBackColor = true;
            btnSalesReturn.Click += btnSalesReturn_Click;
            // 
            // SalesListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(977, 835);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "SalesListForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sales List";
            WindowState = FormWindowState.Maximized;
            Load += SalesListForm_Load;
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            pnlMainContainer.PerformLayout();
            grpSearch.ResumeLayout(false);
            grpSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            pnlActionButtons.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlMainContainer;
        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.Label lblSaleNoSearch;
        private System.Windows.Forms.TextBox txtSaleNoSearch;
        private System.Windows.Forms.Label lblCustomerSearch;
        private System.Windows.Forms.ComboBox cmbCustomerSearch;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.CheckBox chkIncludeCancelled;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Panel pnlActionButtons;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnCancelSale;
        private System.Windows.Forms.Button btnPrintInvoice;
        private System.Windows.Forms.Button btnClose;
        private Button btnSalesReturn;
    }
}