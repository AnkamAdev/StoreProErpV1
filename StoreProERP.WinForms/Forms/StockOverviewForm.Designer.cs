namespace StoreProERP.Forms
{ 
    partial class StockOverviewForm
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
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnClear = new Button();
            btnRefresh = new Button();
            pnlFilterSeparator = new Panel();
            dgvStockOverview = new DataGridView();
            pnlFooterSeparator = new Panel();
            lblRecordCount = new Label();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStockOverview).BeginInit();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Anchor = AnchorStyles.Top;
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(571, 25);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(283, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Current Stock Overview";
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
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.Location = new Point(29, 108);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(74, 25);
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(107, 103);
            txtSearch.Margin = new Padding(4, 5, 4, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(427, 31);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(808, 97);
            btnClear.Margin = new Padding(4, 5, 4, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(129, 47);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(995, 95);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(129, 47);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // pnlFilterSeparator
            // 
            pnlFilterSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterSeparator.BackColor = Color.LightGray;
            pnlFilterSeparator.Location = new Point(29, 167);
            pnlFilterSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlFilterSeparator.Name = "pnlFilterSeparator";
            pnlFilterSeparator.Size = new Size(1371, 2);
            pnlFilterSeparator.TabIndex = 6;
            // 
            // dgvStockOverview
            // 
            dgvStockOverview.AllowUserToAddRows = false;
            dgvStockOverview.AllowUserToDeleteRows = false;
            dgvStockOverview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStockOverview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStockOverview.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStockOverview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStockOverview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStockOverview.Location = new Point(29, 192);
            dgvStockOverview.Margin = new Padding(4, 5, 4, 5);
            dgvStockOverview.MultiSelect = false;
            dgvStockOverview.Name = "dgvStockOverview";
            dgvStockOverview.ReadOnly = true;
            dgvStockOverview.RowHeadersVisible = false;
            dgvStockOverview.RowHeadersWidth = 62;
            dgvStockOverview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockOverview.Size = new Size(1371, 683);
            dgvStockOverview.TabIndex = 7;
            dgvStockOverview.CellFormatting += dgvStockOverview_CellFormatting;
            // 
            // pnlFooterSeparator
            // 
            pnlFooterSeparator.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlFooterSeparator.BackColor = Color.LightGray;
            pnlFooterSeparator.Location = new Point(29, 900);
            pnlFooterSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlFooterSeparator.Name = "pnlFooterSeparator";
            pnlFooterSeparator.Size = new Size(1371, 2);
            pnlFooterSeparator.TabIndex = 8;
            // 
            // lblRecordCount
            // 
            lblRecordCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecordCount.Location = new Point(29, 925);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(154, 25);
            lblRecordCount.TabIndex = 9;
            lblRecordCount.Text = "Total Products: 0";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(604, 95);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(129, 47);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // StockOverviewForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1429, 983);
            Controls.Add(btnSearch);
            Controls.Add(lblRecordCount);
            Controls.Add(pnlFooterSeparator);
            Controls.Add(dgvStockOverview);
            Controls.Add(pnlFilterSeparator);
            Controls.Add(btnRefresh);
            Controls.Add(btnClear);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(pnlHeaderSeparator);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1133, 796);
            Name = "StockOverviewForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Current Stock Overview";
            WindowState = FormWindowState.Maximized;
            Load += StockOverviewForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStockOverview).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlHeaderSeparator;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlFilterSeparator;
        private System.Windows.Forms.DataGridView dgvStockOverview;
        private System.Windows.Forms.Panel pnlFooterSeparator;
        private System.Windows.Forms.Label lblRecordCount;
        private Button btnSearch;
    }
}