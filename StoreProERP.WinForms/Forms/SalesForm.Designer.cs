namespace StoreProERP.Forms
{
    partial class SalesForm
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
            pnlTopHeader = new Panel();
            lblHeaderTitle = new Label();
            pnlMainContainer = new Panel();
            lblSaleNo = new Label();
            txtSaleNo = new TextBox();
            lblSaleDate = new Label();
            dtpSaleDate = new DateTimePicker();
            lblCustomer = new Label();
            cmbCustomer = new ComboBox();
            lblInvoiceNo = new Label();
            txtInvoiceNo = new TextBox();
            lblRemarks = new Label();
            txtRemarks = new TextBox();
            grpProduct = new GroupBox();
            lblProduct = new Label();
            cmbProduct = new ComboBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            lblSellingPrice = new Label();
            txtSellingPrice = new TextBox();
            btnAddItem = new Button();
            dgvSaleDetails = new DataGridView();
            colProduct = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colRemove = new DataGridViewButtonColumn();
            lblGrandTotal = new Label();
            pnlActionButtons = new Panel();
            btnSave = new Button();
            btnCancelSale = new Button();
            btnClose = new Button();
            lblGrandTotalText = new Label();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSaleDetails).BeginInit();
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
            pnlTopHeader.Size = new Size(834, 58);
            pnlTopHeader.TabIndex = 100;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Anchor = AnchorStyles.Top;
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(350, 13);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(139, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "SALES ENTRY";
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.AutoScroll = true;
            pnlMainContainer.Controls.Add(lblGrandTotalText);
            pnlMainContainer.Controls.Add(lblSaleNo);
            pnlMainContainer.Controls.Add(txtSaleNo);
            pnlMainContainer.Controls.Add(lblSaleDate);
            pnlMainContainer.Controls.Add(dtpSaleDate);
            pnlMainContainer.Controls.Add(lblCustomer);
            pnlMainContainer.Controls.Add(cmbCustomer);
            pnlMainContainer.Controls.Add(lblInvoiceNo);
            pnlMainContainer.Controls.Add(txtInvoiceNo);
            pnlMainContainer.Controls.Add(lblRemarks);
            pnlMainContainer.Controls.Add(txtRemarks);
            pnlMainContainer.Controls.Add(grpProduct);
            pnlMainContainer.Controls.Add(dgvSaleDetails);
            pnlMainContainer.Controls.Add(lblGrandTotal);
            pnlMainContainer.Controls.Add(pnlActionButtons);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 58);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(29, 33, 29, 33);
            pnlMainContainer.Size = new Size(834, 1077);
            pnlMainContainer.TabIndex = 101;
            // 
            // lblSaleNo
            // 
            lblSaleNo.AutoSize = true;
            lblSaleNo.Location = new Point(36, 33);
            lblSaleNo.Margin = new Padding(4, 0, 4, 0);
            lblSaleNo.Name = "lblSaleNo";
            lblSaleNo.Size = new Size(73, 25);
            lblSaleNo.TabIndex = 10;
            lblSaleNo.Text = "Sale No";
            // 
            // txtSaleNo
            // 
            txtSaleNo.Location = new Point(164, 28);
            txtSaleNo.Margin = new Padding(4, 5, 4, 5);
            txtSaleNo.Name = "txtSaleNo";
            txtSaleNo.ReadOnly = true;
            txtSaleNo.Size = new Size(170, 31);
            txtSaleNo.TabIndex = 0;
            // 
            // lblSaleDate
            // 
            lblSaleDate.AutoSize = true;
            lblSaleDate.Location = new Point(36, 87);
            lblSaleDate.Margin = new Padding(4, 0, 4, 0);
            lblSaleDate.Name = "lblSaleDate";
            lblSaleDate.Size = new Size(86, 25);
            lblSaleDate.TabIndex = 11;
            lblSaleDate.Text = "Sale Date";
            // 
            // dtpSaleDate
            // 
            dtpSaleDate.CustomFormat = "dd/MM/yyyy";
            dtpSaleDate.Format = DateTimePickerFormat.Custom;
            dtpSaleDate.Location = new Point(164, 82);
            dtpSaleDate.Margin = new Padding(4, 5, 4, 5);
            dtpSaleDate.Name = "dtpSaleDate";
            dtpSaleDate.Size = new Size(170, 31);
            dtpSaleDate.TabIndex = 1;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(36, 140);
            lblCustomer.Margin = new Padding(4, 0, 4, 0);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(89, 25);
            lblCustomer.TabIndex = 12;
            lblCustomer.Text = "Customer";
            // 
            // cmbCustomer
            // 
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(164, 135);
            cmbCustomer.Margin = new Padding(4, 5, 4, 5);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(355, 33);
            cmbCustomer.TabIndex = 2;
            // 
            // lblInvoiceNo
            // 
            lblInvoiceNo.AutoSize = true;
            lblInvoiceNo.Location = new Point(36, 193);
            lblInvoiceNo.Margin = new Padding(4, 0, 4, 0);
            lblInvoiceNo.Name = "lblInvoiceNo";
            lblInvoiceNo.Size = new Size(97, 25);
            lblInvoiceNo.TabIndex = 13;
            lblInvoiceNo.Text = "Invoice No";
            // 
            // txtInvoiceNo
            // 
            txtInvoiceNo.Location = new Point(164, 188);
            txtInvoiceNo.Margin = new Padding(4, 5, 4, 5);
            txtInvoiceNo.Name = "txtInvoiceNo";
            txtInvoiceNo.Size = new Size(213, 31);
            txtInvoiceNo.TabIndex = 3;
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Location = new Point(36, 247);
            lblRemarks.Margin = new Padding(4, 0, 4, 0);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(79, 25);
            lblRemarks.TabIndex = 14;
            lblRemarks.Text = "Remarks";
            // 
            // txtRemarks
            // 
            txtRemarks.Location = new Point(164, 242);
            txtRemarks.Margin = new Padding(4, 5, 4, 5);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(427, 31);
            txtRemarks.TabIndex = 4;
            // 
            // grpProduct
            // 
            grpProduct.Controls.Add(lblProduct);
            grpProduct.Controls.Add(cmbProduct);
            grpProduct.Controls.Add(lblQuantity);
            grpProduct.Controls.Add(txtQuantity);
            grpProduct.Controls.Add(lblSellingPrice);
            grpProduct.Controls.Add(txtSellingPrice);
            grpProduct.Controls.Add(btnAddItem);
            grpProduct.Font = new Font("Segoe UI", 9F);
            grpProduct.Location = new Point(29, 308);
            grpProduct.Margin = new Padding(4, 5, 4, 5);
            grpProduct.Name = "grpProduct";
            grpProduct.Padding = new Padding(4, 5, 4, 5);
            grpProduct.Size = new Size(771, 292);
            grpProduct.TabIndex = 5;
            grpProduct.TabStop = false;
            grpProduct.Text = "Product Details";
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(21, 50);
            lblProduct.Margin = new Padding(4, 0, 4, 0);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(74, 25);
            lblProduct.TabIndex = 10;
            lblProduct.Text = "Product";
            // 
            // cmbProduct
            // 
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(143, 45);
            cmbProduct.Margin = new Padding(4, 5, 4, 5);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(355, 33);
            cmbProduct.TabIndex = 0;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(21, 103);
            lblQuantity.Margin = new Padding(4, 0, 4, 0);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 25);
            lblQuantity.TabIndex = 11;
            lblQuantity.Text = "Quantity";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(143, 98);
            txtQuantity.Margin = new Padding(4, 5, 4, 5);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(141, 31);
            txtQuantity.TabIndex = 1;
            txtQuantity.Text = "1.000";
            // 
            // lblSellingPrice
            // 
            lblSellingPrice.AutoSize = true;
            lblSellingPrice.Location = new Point(21, 157);
            lblSellingPrice.Margin = new Padding(4, 0, 4, 0);
            lblSellingPrice.Name = "lblSellingPrice";
            lblSellingPrice.Size = new Size(106, 25);
            lblSellingPrice.TabIndex = 12;
            lblSellingPrice.Text = "Selling Price";
            // 
            // txtSellingPrice
            // 
            txtSellingPrice.Location = new Point(143, 152);
            txtSellingPrice.Margin = new Padding(4, 5, 4, 5);
            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.Size = new Size(141, 31);
            txtSellingPrice.TabIndex = 2;
            txtSellingPrice.Text = "0.00";
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(214, 217);
            btnAddItem.Margin = new Padding(4, 5, 4, 5);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(143, 50);
            btnAddItem.TabIndex = 3;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            // 
            // dgvSaleDetails
            // 
            dgvSaleDetails.AllowUserToAddRows = false;
            dgvSaleDetails.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSaleDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSaleDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSaleDetails.Columns.AddRange(new DataGridViewColumn[] { colProduct, colQty, colPrice, colTotal, colRemove });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSaleDetails.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSaleDetails.Location = new Point(29, 625);
            dgvSaleDetails.Margin = new Padding(4, 5, 4, 5);
            dgvSaleDetails.Name = "dgvSaleDetails";
            dgvSaleDetails.RowHeadersWidth = 62;
            dgvSaleDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSaleDetails.Size = new Size(771, 250);
            dgvSaleDetails.TabIndex = 6;
            // 
            // colProduct
            // 
            colProduct.HeaderText = "Product";
            colProduct.MinimumWidth = 8;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            colProduct.Width = 150;
            // 
            // colQty
            // 
            colQty.HeaderText = "Qty";
            colQty.MinimumWidth = 8;
            colQty.Name = "colQty";
            colQty.Width = 70;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 8;
            colPrice.Name = "colPrice";
            colPrice.Width = 80;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.MinimumWidth = 8;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.Width = 90;
            // 
            // colRemove
            // 
            colRemove.HeaderText = "Remove";
            colRemove.MinimumWidth = 8;
            colRemove.Name = "colRemove";
            colRemove.Text = "Remove";
            colRemove.UseColumnTextForButtonValue = true;
            colRemove.Width = 70;
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrandTotal.Location = new Point(323, 893);
            lblGrandTotal.Margin = new Padding(4, 0, 4, 0);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(59, 28);
            lblGrandTotal.TabIndex = 7;
            lblGrandTotal.Text = " 0.00";
            // 
            // pnlActionButtons
            // 
            pnlActionButtons.Controls.Add(btnSave);
            pnlActionButtons.Controls.Add(btnCancelSale);
            pnlActionButtons.Controls.Add(btnClose);
            pnlActionButtons.Location = new Point(29, 958);
            pnlActionButtons.Margin = new Padding(4, 5, 4, 5);
            pnlActionButtons.Name = "pnlActionButtons";
            pnlActionButtons.Size = new Size(771, 75);
            pnlActionButtons.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(29, 13);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(114, 50);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancelSale
            // 
            btnCancelSale.Location = new Point(164, 13);
            btnCancelSale.Margin = new Padding(4, 5, 4, 5);
            btnCancelSale.Name = "btnCancelSale";
            btnCancelSale.Size = new Size(143, 50);
            btnCancelSale.TabIndex = 1;
            btnCancelSale.Text = "Cancel Sale";
            btnCancelSale.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(329, 13);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(114, 50);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblGrandTotalText
            // 
            lblGrandTotalText.AutoSize = true;
            lblGrandTotalText.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrandTotalText.Location = new Point(182, 893);
            lblGrandTotalText.Margin = new Padding(4, 0, 4, 0);
            lblGrandTotalText.Name = "lblGrandTotalText";
            lblGrandTotalText.Size = new Size(133, 28);
            lblGrandTotalText.TabIndex = 15;
            lblGrandTotalText.Text = "Grand Total :";
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 1135);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "SalesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sales Entry";
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            pnlMainContainer.PerformLayout();
            grpProduct.ResumeLayout(false);
            grpProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSaleDetails).EndInit();
            pnlActionButtons.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlMainContainer;
        private System.Windows.Forms.Label lblSaleNo;
        private System.Windows.Forms.TextBox txtSaleNo;
        private System.Windows.Forms.Label lblSaleDate;
        private System.Windows.Forms.DateTimePicker dtpSaleDate;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblInvoiceNo;
        private System.Windows.Forms.TextBox txtInvoiceNo;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.GroupBox grpProduct;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblSellingPrice;
        private System.Windows.Forms.TextBox txtSellingPrice;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvSaleDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewButtonColumn colRemove;
        private System.Windows.Forms.Label lblGrandTotal;
        private System.Windows.Forms.Panel pnlActionButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancelSale;
        private System.Windows.Forms.Button btnClose;
        private Label lblGrandTotalText;
    }
}