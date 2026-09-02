namespace StoreProERP.Forms
{
   
    partial class SalesReturnsListForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblHeaderTitle = new Label();
            pnlHeaderSeparator = new Panel();
            labelSearch = new Label();
            txtSearch = new TextBox();
            labelFromDate = new Label();
            dtpFromDate = new DateTimePicker();
            labelToDate = new Label();
            dtpToDate = new DateTimePicker();
            btnSearch = new Button();
            btnClear = new Button();
            btnRefresh = new Button();
            pnlFilterSeparator = new Panel();
            dgvSalesReturns = new DataGridView();
            pnlGridSeparator = new Panel();
            btnView = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSalesReturns).BeginInit();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Anchor = AnchorStyles.Top;
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(621, 25);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(197, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "SALES RETURNS";
            // 
            // pnlHeaderSeparator
            // 
            pnlHeaderSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeaderSeparator.BackColor = Color.LightGray;
            pnlHeaderSeparator.Location = new Point(29, 75);
            pnlHeaderSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlHeaderSeparator.Name = "pnlHeaderSeparator";
            pnlHeaderSeparator.Size = new Size(1371, 2);
            pnlHeaderSeparator.TabIndex = 1;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelSearch.Location = new Point(29, 108);
            labelSearch.Margin = new Padding(4, 0, 4, 0);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(74, 25);
            labelSearch.TabIndex = 2;
            labelSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(121, 103);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(427, 31);
            txtSearch.TabIndex = 3;
            // 
            // labelFromDate
            // 
            labelFromDate.AutoSize = true;
            labelFromDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelFromDate.Location = new Point(29, 167);
            labelFromDate.Margin = new Padding(4, 0, 4, 0);
            labelFromDate.Name = "labelFromDate";
            labelFromDate.Size = new Size(105, 25);
            labelFromDate.TabIndex = 4;
            labelFromDate.Text = "From Date:";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(136, 160);
            dtpFromDate.Margin = new Padding(4, 5, 4, 5);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(170, 31);
            dtpFromDate.TabIndex = 5;
            // 
            // labelToDate
            // 
            labelToDate.AutoSize = true;
            labelToDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelToDate.Location = new Point(343, 167);
            labelToDate.Margin = new Padding(4, 0, 4, 0);
            labelToDate.Name = "labelToDate";
            labelToDate.Size = new Size(82, 25);
            labelToDate.TabIndex = 6;
            labelToDate.Text = "To Date:";
            // 
            // dtpToDate
            // 
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(429, 160);
            dtpToDate.Margin = new Padding(4, 5, 4, 5);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(170, 31);
            dtpToDate.TabIndex = 7;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(257, 225);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(129, 50);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(400, 225);
            btnClear.Margin = new Padding(4, 5, 4, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(129, 50);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(543, 225);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(129, 50);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // pnlFilterSeparator
            // 
            pnlFilterSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterSeparator.BackColor = Color.LightGray;
            pnlFilterSeparator.Location = new Point(29, 300);
            pnlFilterSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlFilterSeparator.Name = "pnlFilterSeparator";
            pnlFilterSeparator.Size = new Size(1371, 2);
            pnlFilterSeparator.TabIndex = 11;
            // 
            // dgvSalesReturns
            // 
            dgvSalesReturns.AllowUserToAddRows = false;
            dgvSalesReturns.AllowUserToDeleteRows = false;
            dgvSalesReturns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSalesReturns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSalesReturns.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSalesReturns.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSalesReturns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalesReturns.Location = new Point(29, 325);
            dgvSalesReturns.Margin = new Padding(4, 5, 4, 5);
            dgvSalesReturns.MultiSelect = false;
            dgvSalesReturns.Name = "dgvSalesReturns";
            dgvSalesReturns.ReadOnly = true;
            dgvSalesReturns.RowHeadersVisible = false;
            dgvSalesReturns.RowHeadersWidth = 62;
            dgvSalesReturns.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSalesReturns.Size = new Size(1371, 533);
            dgvSalesReturns.TabIndex = 12;
            // 
            // pnlGridSeparator
            // 
            pnlGridSeparator.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGridSeparator.BackColor = Color.LightGray;
            pnlGridSeparator.Location = new Point(29, 883);
            pnlGridSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlGridSeparator.Name = "pnlGridSeparator";
            pnlGridSeparator.Size = new Size(1371, 2);
            pnlGridSeparator.TabIndex = 13;
            // 
            // btnView
            // 
            btnView.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnView.Location = new Point(1086, 908);
            btnView.Margin = new Padding(4, 5, 4, 5);
            btnView.Name = "btnView";
            btnView.Size = new Size(143, 58);
            btnView.TabIndex = 14;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1257, 908);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(143, 58);
            btnClose.TabIndex = 15;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // SalesReturnsListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(1429, 1000);
            Controls.Add(btnClose);
            Controls.Add(btnView);
            Controls.Add(pnlGridSeparator);
            Controls.Add(dgvSalesReturns);
            Controls.Add(pnlFilterSeparator);
            Controls.Add(btnRefresh);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(dtpToDate);
            Controls.Add(labelToDate);
            Controls.Add(dtpFromDate);
            Controls.Add(labelFromDate);
            Controls.Add(txtSearch);
            Controls.Add(labelSearch);
            Controls.Add(pnlHeaderSeparator);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1205, 796);
            Name = "SalesReturnsListForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sales Returns";
            WindowState = FormWindowState.Maximized;
            Load += SalesReturnsListForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSalesReturns).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlHeaderSeparator;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label labelToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlFilterSeparator;
        private System.Windows.Forms.DataGridView dgvSalesReturns;
        private System.Windows.Forms.Panel pnlGridSeparator;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnClose;
    }
}