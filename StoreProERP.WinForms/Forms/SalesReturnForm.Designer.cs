namespace StoreProERP.Forms
{
    partial class SalesReturnForm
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblHeaderTitle = new Label();
            pnlHeaderSeparator = new Panel();
            lblReturnNoLabel = new Label();
            lblReturnNo = new Label();
            lblReturnDateLabel = new Label();
            lblReturnDate = new Label();
            lblOriginalSaleLabel = new Label();
            cboOriginalSale = new ComboBox();
            lblCustomerLabel = new Label();
            lblCustomer = new Label();
            lblSaleNoLabel = new Label();
            lblSaleNo = new Label();
            pnlDetailsSeparator = new Panel();
            dgvReturnDetails = new DataGridView();
            ProductName = new DataGridViewTextBoxColumn();
            SoldQuantity = new DataGridViewTextBoxColumn();
            AlreadyReturnedQuantity = new DataGridViewTextBoxColumn();
            ReturnableQuantity = new DataGridViewTextBoxColumn();
            ReturnQuantity = new DataGridViewTextBoxColumn();
            SellingPrice = new DataGridViewTextBoxColumn();
            LineTotal = new DataGridViewTextBoxColumn();
            pnlFooterSeparator = new Panel();
            lblRemarksLabel = new Label();
            txtRemarks = new TextBox();
            lblTotalAmount = new Label();
            btnSave = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReturnDetails).BeginInit();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(400, 25);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(167, 30);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "SALES RETURN";
            // 
            // pnlHeaderSeparator
            // 
            pnlHeaderSeparator.BackColor = Color.LightGray;
            pnlHeaderSeparator.Location = new Point(29, 70);
            pnlHeaderSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlHeaderSeparator.Name = "pnlHeaderSeparator";
            pnlHeaderSeparator.Size = new Size(914, 2);
            pnlHeaderSeparator.TabIndex = 1;
            // 
            // lblReturnNoLabel
            // 
            lblReturnNoLabel.AutoSize = true;
            lblReturnNoLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReturnNoLabel.Location = new Point(29, 97);
            lblReturnNoLabel.Margin = new Padding(4, 0, 4, 0);
            lblReturnNoLabel.Name = "lblReturnNoLabel";
            lblReturnNoLabel.Size = new Size(105, 25);
            lblReturnNoLabel.TabIndex = 2;
            lblReturnNoLabel.Text = "Return No:";
            // 
            // lblReturnNo
            // 
            lblReturnNo.AutoSize = true;
            lblReturnNo.Location = new Point(150, 97);
            lblReturnNo.Margin = new Padding(4, 0, 4, 0);
            lblReturnNo.Name = "lblReturnNo";
            lblReturnNo.Size = new Size(100, 25);
            lblReturnNo.TabIndex = 3;
            lblReturnNo.Text = "SR-000001";
            // 
            // lblReturnDateLabel
            // 
            lblReturnDateLabel.AutoSize = true;
            lblReturnDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReturnDateLabel.Location = new Point(543, 97);
            lblReturnDateLabel.Margin = new Padding(4, 0, 4, 0);
            lblReturnDateLabel.Name = "lblReturnDateLabel";
            lblReturnDateLabel.Size = new Size(120, 25);
            lblReturnDateLabel.TabIndex = 4;
            lblReturnDateLabel.Text = "Return Date:";
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Location = new Point(664, 97);
            lblReturnDate.Margin = new Padding(4, 0, 4, 0);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(106, 25);
            lblReturnDate.TabIndex = 5;
            lblReturnDate.Text = "13-08-2026";
            // 
            // lblOriginalSaleLabel
            // 
            lblOriginalSaleLabel.AutoSize = true;
            lblOriginalSaleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOriginalSaleLabel.Location = new Point(29, 153);
            lblOriginalSaleLabel.Margin = new Padding(4, 0, 4, 0);
            lblOriginalSaleLabel.Name = "lblOriginalSaleLabel";
            lblOriginalSaleLabel.Size = new Size(125, 25);
            lblOriginalSaleLabel.TabIndex = 6;
            lblOriginalSaleLabel.Text = "Original Sale:";
            // 
            // cboOriginalSale
            // 
            cboOriginalSale.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOriginalSale.FormattingEnabled = true;
            cboOriginalSale.Location = new Point(150, 148);
            cboOriginalSale.Margin = new Padding(4, 5, 4, 5);
            cboOriginalSale.Name = "cboOriginalSale";
            cboOriginalSale.Size = new Size(313, 33);
            cboOriginalSale.TabIndex = 7;
            // 
            // lblCustomerLabel
            // 
            lblCustomerLabel.AutoSize = true;
            lblCustomerLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerLabel.Location = new Point(29, 210);
            lblCustomerLabel.Margin = new Padding(4, 0, 4, 0);
            lblCustomerLabel.Name = "lblCustomerLabel";
            lblCustomerLabel.Size = new Size(99, 25);
            lblCustomerLabel.TabIndex = 8;
            lblCustomerLabel.Text = "Customer:";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(150, 210);
            lblCustomer.Margin = new Padding(4, 0, 4, 0);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(106, 25);
            lblCustomer.TabIndex = 9;
            lblCustomer.Text = "ABC Traders";
            // 
            // lblSaleNoLabel
            // 
            lblSaleNoLabel.AutoSize = true;
            lblSaleNoLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSaleNoLabel.Location = new Point(29, 250);
            lblSaleNoLabel.Margin = new Padding(4, 0, 4, 0);
            lblSaleNoLabel.Name = "lblSaleNoLabel";
            lblSaleNoLabel.Size = new Size(82, 25);
            lblSaleNoLabel.TabIndex = 10;
            lblSaleNoLabel.Text = "Sale No:";
            // 
            // lblSaleNo
            // 
            lblSaleNo.AutoSize = true;
            lblSaleNo.Location = new Point(150, 250);
            lblSaleNo.Margin = new Padding(4, 0, 4, 0);
            lblSaleNo.Name = "lblSaleNo";
            lblSaleNo.Size = new Size(109, 25);
            lblSaleNo.TabIndex = 11;
            lblSaleNo.Text = "SAL-000125";
            // 
            // pnlDetailsSeparator
            // 
            pnlDetailsSeparator.BackColor = Color.LightGray;
            pnlDetailsSeparator.Location = new Point(29, 300);
            pnlDetailsSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlDetailsSeparator.Name = "pnlDetailsSeparator";
            pnlDetailsSeparator.Size = new Size(914, 2);
            pnlDetailsSeparator.TabIndex = 12;
            // 
            // dgvReturnDetails
            // 
            dgvReturnDetails.AllowUserToAddRows = false;
            dgvReturnDetails.AllowUserToDeleteRows = false;
            dgvReturnDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReturnDetails.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReturnDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReturnDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReturnDetails.Columns.AddRange(new DataGridViewColumn[] { ProductName, SoldQuantity, AlreadyReturnedQuantity, ReturnableQuantity, ReturnQuantity, SellingPrice, LineTotal });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReturnDetails.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReturnDetails.Location = new Point(29, 325);
            dgvReturnDetails.Margin = new Padding(4, 5, 4, 5);
            dgvReturnDetails.MultiSelect = false;
            dgvReturnDetails.Name = "dgvReturnDetails";
            dgvReturnDetails.RowHeadersVisible = false;
            dgvReturnDetails.RowHeadersWidth = 62;
            dgvReturnDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReturnDetails.Size = new Size(914, 300);
            dgvReturnDetails.TabIndex = 13;
            dgvReturnDetails.CellValueChanged += dgvReturnDetails_CellValueChanged;
            // 
            // ProductName
            // 
            ProductName.HeaderText = "Product";
            ProductName.MinimumWidth = 8;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            // 
            // SoldQuantity
            // 
            SoldQuantity.HeaderText = "Sold Qty";
            SoldQuantity.MinimumWidth = 8;
            SoldQuantity.Name = "SoldQuantity";
            SoldQuantity.ReadOnly = true;
            // 
            // AlreadyReturnedQuantity
            // 
            AlreadyReturnedQuantity.HeaderText = "Returned";
            AlreadyReturnedQuantity.MinimumWidth = 8;
            AlreadyReturnedQuantity.Name = "AlreadyReturnedQuantity";
            AlreadyReturnedQuantity.ReadOnly = true;
            // 
            // ReturnableQuantity
            // 
            ReturnableQuantity.HeaderText = "Returnable";
            ReturnableQuantity.MinimumWidth = 8;
            ReturnableQuantity.Name = "ReturnableQuantity";
            ReturnableQuantity.ReadOnly = true;
            // 
            // ReturnQuantity
            // 
            ReturnQuantity.HeaderText = "Return Qty";
            ReturnQuantity.MinimumWidth = 8;
            ReturnQuantity.Name = "ReturnQuantity";
            // 
            // SellingPrice
            // 
            SellingPrice.HeaderText = "Price";
            SellingPrice.MinimumWidth = 8;
            SellingPrice.Name = "SellingPrice";
            SellingPrice.ReadOnly = true;
            // 
            // LineTotal
            // 
            LineTotal.HeaderText = "Amount";
            LineTotal.MinimumWidth = 8;
            LineTotal.Name = "LineTotal";
            LineTotal.ReadOnly = true;
            // 
            // pnlFooterSeparator
            // 
            pnlFooterSeparator.BackColor = Color.LightGray;
            pnlFooterSeparator.Location = new Point(29, 650);
            pnlFooterSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlFooterSeparator.Name = "pnlFooterSeparator";
            pnlFooterSeparator.Size = new Size(914, 2);
            pnlFooterSeparator.TabIndex = 14;
            // 
            // lblRemarksLabel
            // 
            lblRemarksLabel.AutoSize = true;
            lblRemarksLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRemarksLabel.Location = new Point(29, 683);
            lblRemarksLabel.Margin = new Padding(4, 0, 4, 0);
            lblRemarksLabel.Name = "lblRemarksLabel";
            lblRemarksLabel.Size = new Size(90, 25);
            lblRemarksLabel.TabIndex = 15;
            lblRemarksLabel.Text = "Remarks:";
            // 
            // txtRemarks
            // 
            txtRemarks.Location = new Point(121, 678);
            txtRemarks.Margin = new Padding(4, 5, 4, 5);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(820, 31);
            txtRemarks.TabIndex = 16;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalAmount.Location = new Point(700, 737);
            lblTotalAmount.Margin = new Padding(4, 0, 4, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(161, 30);
            lblTotalAmount.TabIndex = 17;
            lblTotalAmount.Text = "Total: R450.00";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(300, 783);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(171, 53);
            btnSave.TabIndex = 18;
            btnSave.Text = "Save Return";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(486, 783);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(129, 53);
            btnClose.TabIndex = 19;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // SalesReturnForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(971, 867);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(lblTotalAmount);
            Controls.Add(txtRemarks);
            Controls.Add(lblRemarksLabel);
            Controls.Add(pnlFooterSeparator);
            Controls.Add(dgvReturnDetails);
            Controls.Add(pnlDetailsSeparator);
            Controls.Add(lblSaleNo);
            Controls.Add(lblSaleNoLabel);
            Controls.Add(lblCustomer);
            Controls.Add(lblCustomerLabel);
            Controls.Add(cboOriginalSale);
            Controls.Add(lblOriginalSaleLabel);
            Controls.Add(lblReturnDate);
            Controls.Add(lblReturnDateLabel);
            Controls.Add(lblReturnNo);
            Controls.Add(lblReturnNoLabel);
            Controls.Add(pnlHeaderSeparator);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SalesReturnForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sales Return";
            WindowState = FormWindowState.Maximized;
            Load += SalesReturnForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReturnDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlHeaderSeparator;
        private System.Windows.Forms.Label lblReturnNoLabel;
        private System.Windows.Forms.Label lblReturnNo;
        private System.Windows.Forms.Label lblReturnDateLabel;
        private System.Windows.Forms.Label lblReturnDate;
        private System.Windows.Forms.Label lblOriginalSaleLabel;
        private System.Windows.Forms.ComboBox cboOriginalSale;
        private System.Windows.Forms.Label lblCustomerLabel;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblSaleNoLabel;
        private System.Windows.Forms.Label lblSaleNo;
        private System.Windows.Forms.Panel pnlDetailsSeparator;
        private System.Windows.Forms.DataGridView dgvReturnDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoldQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlreadyReturnedQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReturnableQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReturnQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn SellingPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn LineTotal;
        private System.Windows.Forms.Panel pnlFooterSeparator;
        private System.Windows.Forms.Label lblRemarksLabel;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}