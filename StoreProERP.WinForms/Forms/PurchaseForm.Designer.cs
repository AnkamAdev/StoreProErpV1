namespace StoreProERP.Forms
{
   partial class PurchaseForm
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
            grpPurchaseHeader = new GroupBox();
            lblPurchaseNo = new Label();
            txtPurchaseNo = new TextBox();
            lblPurchaseDate = new Label();
            dtpPurchaseDate = new DateTimePicker();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblInvoiceNo = new Label();
            txtInvoiceNo = new TextBox();
            lblRemarks = new Label();
            txtRemarks = new TextBox();
            grpProductEntry = new GroupBox();
            lblProduct = new Label();
            cmbProduct = new ComboBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            lblPrice = new Label();
            txtPurchasePrice = new TextBox();
            btnAddItem = new Button();
            grpGridDetails = new GroupBox();
            dgvPurchaseDetails = new DataGridView();
            pnlFooter = new Panel();
            lblTotalAmount = new Label();
            pnlActionButtons = new Panel();
            btnNew = new Button();
            btnSave = new Button();
            btnCancelPurchase = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            lblPurchaseFrmCurrencySymbol = new Label();
            lblPurchaseTotalText = new Label();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpPurchaseHeader.SuspendLayout();
            grpProductEntry.SuspendLayout();
            grpGridDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseDetails).BeginInit();
            pnlFooter.SuspendLayout();
            pnlActionButtons.SuspendLayout();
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
            lblHeaderTitle.Size = new Size(171, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Purchase Invoice";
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
            pnlMainContainer.Controls.Add(grpPurchaseHeader);
            pnlMainContainer.Controls.Add(grpProductEntry);
            pnlMainContainer.Controls.Add(grpGridDetails);
            pnlMainContainer.Controls.Add(pnlFooter);
            pnlMainContainer.Controls.Add(pnlActionButtons);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 58);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(21, 25, 21, 25);
            pnlMainContainer.Size = new Size(1120, 1200);
            pnlMainContainer.TabIndex = 101;
            // 
            // grpPurchaseHeader
            // 
            grpPurchaseHeader.Controls.Add(lblPurchaseNo);
            grpPurchaseHeader.Controls.Add(txtPurchaseNo);
            grpPurchaseHeader.Controls.Add(lblPurchaseDate);
            grpPurchaseHeader.Controls.Add(dtpPurchaseDate);
            grpPurchaseHeader.Controls.Add(lblSupplier);
            grpPurchaseHeader.Controls.Add(cmbSupplier);
            grpPurchaseHeader.Controls.Add(lblInvoiceNo);
            grpPurchaseHeader.Controls.Add(txtInvoiceNo);
            grpPurchaseHeader.Controls.Add(lblRemarks);
            grpPurchaseHeader.Controls.Add(txtRemarks);
            grpPurchaseHeader.Font = new Font("Segoe UI", 9F);
            grpPurchaseHeader.Location = new Point(21, 17);
            grpPurchaseHeader.Margin = new Padding(4, 5, 4, 5);
            grpPurchaseHeader.Name = "grpPurchaseHeader";
            grpPurchaseHeader.Padding = new Padding(4, 5, 4, 5);
            grpPurchaseHeader.Size = new Size(1057, 267);
            grpPurchaseHeader.TabIndex = 0;
            grpPurchaseHeader.TabStop = false;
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
            // txtPurchaseNo
            // 
            txtPurchaseNo.Location = new Point(157, 37);
            txtPurchaseNo.Margin = new Padding(4, 5, 4, 5);
            txtPurchaseNo.Name = "txtPurchaseNo";
            txtPurchaseNo.Size = new Size(184, 31);
            txtPurchaseNo.TabIndex = 0;
            txtPurchaseNo.Text = "PUR000001";
            // 
            // lblPurchaseDate
            // 
            lblPurchaseDate.AutoSize = true;
            lblPurchaseDate.Location = new Point(400, 42);
            lblPurchaseDate.Margin = new Padding(4, 0, 4, 0);
            lblPurchaseDate.Name = "lblPurchaseDate";
            lblPurchaseDate.Size = new Size(133, 25);
            lblPurchaseDate.TabIndex = 11;
            lblPurchaseDate.Text = "Purchase Date :";
            // 
            // dtpPurchaseDate
            // 
            dtpPurchaseDate.CustomFormat = "dd-MM-yyyy";
            dtpPurchaseDate.Format = DateTimePickerFormat.Custom;
            dtpPurchaseDate.Location = new Point(543, 37);
            dtpPurchaseDate.Margin = new Padding(4, 5, 4, 5);
            dtpPurchaseDate.Name = "dtpPurchaseDate";
            dtpPurchaseDate.Size = new Size(170, 31);
            dtpPurchaseDate.TabIndex = 1;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(21, 97);
            lblSupplier.Margin = new Padding(4, 0, 4, 0);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(121, 25);
            lblSupplier.TabIndex = 12;
            lblSupplier.Text = "Supplier        :";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(157, 92);
            cmbSupplier.Margin = new Padding(4, 5, 4, 5);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(555, 33);
            cmbSupplier.TabIndex = 2;
            // 
            // lblInvoiceNo
            // 
            lblInvoiceNo.AutoSize = true;
            lblInvoiceNo.Location = new Point(21, 152);
            lblInvoiceNo.Margin = new Padding(4, 0, 4, 0);
            lblInvoiceNo.Name = "lblInvoiceNo";
            lblInvoiceNo.Size = new Size(121, 25);
            lblInvoiceNo.TabIndex = 13;
            lblInvoiceNo.Text = "Invoice No    :";
            // 
            // txtInvoiceNo
            // 
            txtInvoiceNo.Location = new Point(157, 147);
            txtInvoiceNo.Margin = new Padding(4, 5, 4, 5);
            txtInvoiceNo.Name = "txtInvoiceNo";
            txtInvoiceNo.Size = new Size(355, 31);
            txtInvoiceNo.TabIndex = 3;
            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Location = new Point(21, 207);
            lblRemarks.Margin = new Padding(4, 0, 4, 0);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(118, 25);
            lblRemarks.TabIndex = 14;
            lblRemarks.Text = "Remarks       :";
            // 
            // txtRemarks
            // 
            txtRemarks.Location = new Point(157, 202);
            txtRemarks.Margin = new Padding(4, 5, 4, 5);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(555, 36);
            txtRemarks.TabIndex = 4;
            txtRemarks.TextChanged += txtRemarks_TextChanged;
            // 
            // grpProductEntry
            // 
            grpProductEntry.Controls.Add(lblProduct);
            grpProductEntry.Controls.Add(cmbProduct);
            grpProductEntry.Controls.Add(lblQuantity);
            grpProductEntry.Controls.Add(txtQuantity);
            grpProductEntry.Controls.Add(lblPrice);
            grpProductEntry.Controls.Add(txtPurchasePrice);
            grpProductEntry.Controls.Add(btnAddItem);
            grpProductEntry.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpProductEntry.Location = new Point(21, 300);
            grpProductEntry.Margin = new Padding(4, 5, 4, 5);
            grpProductEntry.Name = "grpProductEntry";
            grpProductEntry.Padding = new Padding(4, 5, 4, 5);
            grpProductEntry.Size = new Size(1057, 300);
            grpProductEntry.TabIndex = 1;
            grpProductEntry.TabStop = false;
            grpProductEntry.Text = "Product Information";
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Font = new Font("Segoe UI", 9F);
            lblProduct.Location = new Point(21, 53);
            lblProduct.Margin = new Padding(4, 0, 4, 0);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(74, 25);
            lblProduct.TabIndex = 10;
            lblProduct.Text = "Product";
            // 
            // cmbProduct
            // 
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.Font = new Font("Segoe UI", 9F);
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(136, 48);
            cmbProduct.Margin = new Padding(4, 5, 4, 5);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(355, 33);
            cmbProduct.TabIndex = 5;
            cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 9F);
            lblQuantity.Location = new Point(21, 117);
            lblQuantity.Margin = new Padding(4, 0, 4, 0);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 25);
            lblQuantity.TabIndex = 11;
            lblQuantity.Text = "Quantity";
            // 
            // txtQuantity
            // 
            txtQuantity.Font = new Font("Segoe UI", 9F);
            txtQuantity.Location = new Point(136, 112);
            txtQuantity.Margin = new Padding(4, 5, 4, 5);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(141, 31);
            txtQuantity.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F);
            lblPrice.Location = new Point(21, 180);
            lblPrice.Margin = new Padding(4, 0, 4, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(49, 25);
            lblPrice.TabIndex = 12;
            lblPrice.Text = "Price";
            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.Font = new Font("Segoe UI", 9F);
            txtPurchasePrice.Location = new Point(136, 175);
            txtPurchasePrice.Margin = new Padding(4, 5, 4, 5);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.Size = new Size(141, 31);
            txtPurchasePrice.TabIndex = 7;
            // 
            // btnAddItem
            // 
            btnAddItem.Font = new Font("Segoe UI", 9F);
            btnAddItem.Location = new Point(136, 237);
            btnAddItem.Margin = new Padding(4, 5, 4, 5);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(143, 47);
            btnAddItem.TabIndex = 8;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // grpGridDetails
            // 
            grpGridDetails.Controls.Add(dgvPurchaseDetails);
            grpGridDetails.Font = new Font("Segoe UI", 9F);
            grpGridDetails.Location = new Point(21, 617);
            grpGridDetails.Margin = new Padding(4, 5, 4, 5);
            grpGridDetails.Name = "grpGridDetails";
            grpGridDetails.Padding = new Padding(4, 5, 4, 5);
            grpGridDetails.Size = new Size(1057, 300);
            grpGridDetails.TabIndex = 2;
            grpGridDetails.TabStop = false;
            // 
            // dgvPurchaseDetails
            // 
            dgvPurchaseDetails.AllowUserToAddRows = false;
            dgvPurchaseDetails.BackgroundColor = Color.White;
            dgvPurchaseDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPurchaseDetails.Dock = DockStyle.Fill;
            dgvPurchaseDetails.Location = new Point(4, 29);
            dgvPurchaseDetails.Margin = new Padding(4, 5, 4, 5);
            dgvPurchaseDetails.Name = "dgvPurchaseDetails";
            dgvPurchaseDetails.RowHeadersWidth = 62;
            dgvPurchaseDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseDetails.Size = new Size(1049, 266);
            dgvPurchaseDetails.TabIndex = 9;
            dgvPurchaseDetails.CellClick += dgvPurchaseDetails_CellClick;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(lblPurchaseTotalText);
            pnlFooter.Controls.Add(lblPurchaseFrmCurrencySymbol);
            pnlFooter.Controls.Add(lblTotalAmount);
            pnlFooter.Location = new Point(21, 925);
            pnlFooter.Margin = new Padding(4, 5, 4, 5);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1057, 67);
            pnlFooter.TabIndex = 3;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalAmount.Location = new Point(832, 17);
            lblTotalAmount.Margin = new Padding(4, 0, 4, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(211, 30);
            lblTotalAmount.TabIndex = 0;
            lblTotalAmount.Text = "Total :  R 12,500.00";
            lblTotalAmount.Click += lblTotalAmount_Click;
            // 
            // pnlActionButtons
            // 
            pnlActionButtons.Controls.Add(btnNew);
            pnlActionButtons.Controls.Add(btnSave);
            pnlActionButtons.Controls.Add(btnCancelPurchase);
            pnlActionButtons.Controls.Add(btnRefresh);
            pnlActionButtons.Controls.Add(btnClose);
            pnlActionButtons.Location = new Point(21, 1008);
            pnlActionButtons.Margin = new Padding(4, 5, 4, 5);
            pnlActionButtons.Name = "pnlActionButtons";
            pnlActionButtons.Size = new Size(1057, 75);
            pnlActionButtons.TabIndex = 4;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(14, 13);
            btnNew.Margin = new Padding(4, 5, 4, 5);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(107, 50);
            btnNew.TabIndex = 10;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(136, 13);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 50);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancelPurchase
            // 
            btnCancelPurchase.Location = new Point(257, 5);
            btnCancelPurchase.Margin = new Padding(4, 5, 4, 5);
            btnCancelPurchase.Name = "btnCancelPurchase";
            btnCancelPurchase.Size = new Size(171, 65);
            btnCancelPurchase.TabIndex = 12;
            btnCancelPurchase.Text = "Cancel Purchase not working";
            btnCancelPurchase.UseVisualStyleBackColor = true;
            btnCancelPurchase.Click += btnCancelPurchase_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(443, 13);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(107, 50);
            btnRefresh.TabIndex = 13;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(564, 13);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(107, 50);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblPurchaseFrmCurrencySymbol
            // 
            lblPurchaseFrmCurrencySymbol.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPurchaseFrmCurrencySymbol.AutoSize = true;
            lblPurchaseFrmCurrencySymbol.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPurchaseFrmCurrencySymbol.Location = new Point(791, 17);
            lblPurchaseFrmCurrencySymbol.Margin = new Padding(4, 0, 4, 0);
            lblPurchaseFrmCurrencySymbol.Name = "lblPurchaseFrmCurrencySymbol";
            lblPurchaseFrmCurrencySymbol.Size = new Size(33, 30);
            lblPurchaseFrmCurrencySymbol.TabIndex = 2;
            lblPurchaseFrmCurrencySymbol.Text = "R.";
            // 
            // lblPurchaseTotalText
            // 
            lblPurchaseTotalText.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPurchaseTotalText.AutoSize = true;
            lblPurchaseTotalText.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPurchaseTotalText.Location = new Point(701, 17);
            lblPurchaseTotalText.Margin = new Padding(4, 0, 4, 0);
            lblPurchaseTotalText.Name = "lblPurchaseTotalText";
            lblPurchaseTotalText.Size = new Size(82, 30);
            lblPurchaseTotalText.TabIndex = 3;
            lblPurchaseTotalText.Text = "Total : ";
            // 
            // PurchaseForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1120, 1258);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "PurchaseForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Purchase Invoice";
            WindowState = FormWindowState.Maximized;
            Load += PurchaseForm_Load;
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            grpPurchaseHeader.ResumeLayout(false);
            grpPurchaseHeader.PerformLayout();
            grpProductEntry.ResumeLayout(false);
            grpProductEntry.PerformLayout();
            grpGridDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseDetails).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlActionButtons.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Button btnHeaderClose;
        private System.Windows.Forms.Panel pnlMainContainer;
        private System.Windows.Forms.GroupBox grpPurchaseHeader;
        private System.Windows.Forms.Label lblPurchaseNo;
        private System.Windows.Forms.TextBox txtPurchaseNo;
        private System.Windows.Forms.Label lblPurchaseDate;
        private System.Windows.Forms.DateTimePicker dtpPurchaseDate;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblInvoiceNo;
        private System.Windows.Forms.TextBox txtInvoiceNo;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.GroupBox grpProductEntry;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPurchasePrice;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.GroupBox grpGridDetails;
        private System.Windows.Forms.DataGridView dgvPurchaseDetails;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Panel pnlActionButtons;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancelPurchase;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
        private Label lblPurchaseTotalText;
        private Label lblPurchaseFrmCurrencySymbol;
    }
}
