namespace StoreProERP.Forms
{
    partial class StockMovementListForm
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
            lblProduct = new Label();
            cmbProduct = new ComboBox();
            lblMovementType = new Label();
            cmbMovementType = new ComboBox();
            lblFromDate = new Label();
            dtpFromDate = new DateTimePicker();
            lblToDate = new Label();
            dtpToDate = new DateTimePicker();
            btnSearch = new Button();
            btnReset = new Button();
            btnRefresh = new Button();
            pnlFilterSeparator = new Panel();
            dgvStockMovements = new DataGridView();
            pnlGridSeparator = new Panel();
            lblRecordCount = new Label();
            txtReferenceNo = new TextBox();
            lblStockReferenceNo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStockMovements).BeginInit();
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
            lblHeaderTitle.Size = new Size(296, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Stock Movement History";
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
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProduct.Location = new Point(29, 108);
            lblProduct.Margin = new Padding(4, 0, 4, 0);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(84, 25);
            lblProduct.TabIndex = 2;
            lblProduct.Text = "Product:";
            // 
            // cmbProduct
            // 
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(114, 103);
            cmbProduct.Margin = new Padding(4, 5, 4, 5);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(284, 33);
            cmbProduct.TabIndex = 3;
            // 
            // lblMovementType
            // 
            lblMovementType.AutoSize = true;
            lblMovementType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMovementType.Location = new Point(443, 108);
            lblMovementType.Margin = new Padding(4, 0, 4, 0);
            lblMovementType.Name = "lblMovementType";
            lblMovementType.Size = new Size(155, 25);
            lblMovementType.TabIndex = 4;
            lblMovementType.Text = "Movement Type:";
            // 
            // cmbMovementType
            // 
            cmbMovementType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMovementType.FormattingEnabled = true;
            cmbMovementType.Location = new Point(593, 103);
            cmbMovementType.Margin = new Padding(4, 5, 4, 5);
            cmbMovementType.Name = "cmbMovementType";
            cmbMovementType.Size = new Size(213, 33);
            cmbMovementType.TabIndex = 5;
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFromDate.Location = new Point(29, 167);
            lblFromDate.Margin = new Padding(4, 0, 4, 0);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(105, 25);
            lblFromDate.TabIndex = 6;
            lblFromDate.Text = "From Date:";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(136, 160);
            dtpFromDate.Margin = new Padding(4, 5, 4, 5);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(170, 31);
            dtpFromDate.TabIndex = 7;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblToDate.Location = new Point(343, 167);
            lblToDate.Margin = new Padding(4, 0, 4, 0);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(82, 25);
            lblToDate.TabIndex = 8;
            lblToDate.Text = "To Date:";
            // 
            // dtpToDate
            // 
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(429, 160);
            dtpToDate.Margin = new Padding(4, 5, 4, 5);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(170, 31);
            dtpToDate.TabIndex = 9;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(29, 225);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(129, 50);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(171, 225);
            btnReset.Margin = new Padding(4, 5, 4, 5);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(129, 50);
            btnReset.TabIndex = 11;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(314, 225);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(129, 50);
            btnRefresh.TabIndex = 12;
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
            pnlFilterSeparator.TabIndex = 13;
            // 
            // dgvStockMovements
            // 
            dgvStockMovements.AllowUserToAddRows = false;
            dgvStockMovements.AllowUserToDeleteRows = false;
            dgvStockMovements.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStockMovements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStockMovements.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStockMovements.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStockMovements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStockMovements.Location = new Point(29, 325);
            dgvStockMovements.Margin = new Padding(4, 5, 4, 5);
            dgvStockMovements.MultiSelect = false;
            dgvStockMovements.Name = "dgvStockMovements";
            dgvStockMovements.ReadOnly = true;
            dgvStockMovements.RowHeadersVisible = false;
            dgvStockMovements.RowHeadersWidth = 62;
            dgvStockMovements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockMovements.Size = new Size(1371, 550);
            dgvStockMovements.TabIndex = 14;
            // 
            // pnlGridSeparator
            // 
            pnlGridSeparator.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGridSeparator.BackColor = Color.LightGray;
            pnlGridSeparator.Location = new Point(29, 900);
            pnlGridSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlGridSeparator.Name = "pnlGridSeparator";
            pnlGridSeparator.Size = new Size(1371, 2);
            pnlGridSeparator.TabIndex = 15;
            // 
            // lblRecordCount
            // 
            lblRecordCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecordCount.Location = new Point(29, 925);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(147, 25);
            lblRecordCount.TabIndex = 16;
            lblRecordCount.Text = "Total Records: 0";
            // 
            // txtReferenceNo
            // 
            txtReferenceNo.Location = new Point(1002, 108);
            txtReferenceNo.Name = "txtReferenceNo";
            txtReferenceNo.Size = new Size(268, 31);
            txtReferenceNo.TabIndex = 17;
            // 
            // lblStockReferenceNo
            // 
            lblStockReferenceNo.AutoSize = true;
            lblStockReferenceNo.Location = new Point(875, 109);
            lblStockReferenceNo.Name = "lblStockReferenceNo";
            lblStockReferenceNo.Size = new Size(121, 25);
            lblStockReferenceNo.TabIndex = 18;
            lblStockReferenceNo.Text = "Reference No:";
            // 
            // StockMovementListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1429, 983);
            Controls.Add(lblStockReferenceNo);
            Controls.Add(txtReferenceNo);
            Controls.Add(lblRecordCount);
            Controls.Add(pnlGridSeparator);
            Controls.Add(dgvStockMovements);
            Controls.Add(pnlFilterSeparator);
            Controls.Add(btnRefresh);
            Controls.Add(btnReset);
            Controls.Add(btnSearch);
            Controls.Add(dtpToDate);
            Controls.Add(lblToDate);
            Controls.Add(dtpFromDate);
            Controls.Add(lblFromDate);
            Controls.Add(cmbMovementType);
            Controls.Add(lblMovementType);
            Controls.Add(cmbProduct);
            Controls.Add(lblProduct);
            Controls.Add(pnlHeaderSeparator);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1205, 796);
            Name = "StockMovementListForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Stock Movement History";
            WindowState = FormWindowState.Maximized;
            Load += StockMovementListForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStockMovements).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlHeaderSeparator;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblMovementType;
        private System.Windows.Forms.ComboBox cmbMovementType;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlFilterSeparator;
        private System.Windows.Forms.DataGridView dgvStockMovements;
        private System.Windows.Forms.Panel pnlGridSeparator;
        private System.Windows.Forms.Label lblRecordCount;
        private TextBox txtReferenceNo;
        private Label lblStockReferenceNo;
    }
}