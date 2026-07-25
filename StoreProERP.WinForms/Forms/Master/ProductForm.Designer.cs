namespace StoreProERP.Forms.Master
{
    partial class ProductForm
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
            lblTitle = new Label();
            lblProductCode = new Label();
            txtProductCode = new TextBox();
            lblProductCodeReadOnly = new Label();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblPurchasePrice = new Label();
            nudPurchasePrice = new NumericUpDown();
            lblSellingPrice = new Label();
            nudSellingPrice = new NumericUpDown();
            lblReorderLevel = new Label();
            nudReorderLevel = new NumericUpDown();
            lblCurrentStock = new Label();
            txtCurrentStock = new TextBox();
            lblCurrentStockReadOnly = new Label();
            chkIsActive = new CheckBox();
            btnNew = new Button();
            btnSave = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dgvProducts = new DataGridView();
            lblRecordCount = new Label();
            grpBoxProductInformation = new GroupBox();
            grpBoxPricingInventry = new GroupBox();
            grpBoxProductList = new GroupBox();
            picProduct = new PictureBox();
            btnBrowseImage = new Button();
            btnRemoveImage = new Button();
            txtImagePath = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudPurchasePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSellingPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudReorderLevel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            grpBoxProductInformation.SuspendLayout();
            grpBoxPricingInventry.SuspendLayout();
            grpBoxProductList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(20, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(263, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Product Management";
            // 
            // lblProductCode
            // 
            lblProductCode.AutoSize = true;
            lblProductCode.Location = new Point(22, 22);
            lblProductCode.Name = "lblProductCode";
            lblProductCode.Size = new Size(121, 25);
            lblProductCode.TabIndex = 29;
            lblProductCode.Text = "Product Code";
            // 
            // txtProductCode
            // 
            txtProductCode.Location = new Point(25, 51);
            txtProductCode.Name = "txtProductCode";
            txtProductCode.ReadOnly = true;
            txtProductCode.Size = new Size(180, 31);
            txtProductCode.TabIndex = 1;
            txtProductCode.Text = "PRD000001";
            // 
            // lblProductCodeReadOnly
            // 
            lblProductCodeReadOnly.AutoSize = true;
            lblProductCodeReadOnly.ForeColor = Color.Gray;
            lblProductCodeReadOnly.Location = new Point(212, 54);
            lblProductCodeReadOnly.Name = "lblProductCodeReadOnly";
            lblProductCodeReadOnly.Size = new Size(103, 25);
            lblProductCodeReadOnly.TabIndex = 28;
            lblProductCodeReadOnly.Text = "(Read Only)";
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(22, 86);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(139, 25);
            lblProductName.TabIndex = 27;
            lblProductName.Text = "Product Name *";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(186, 88);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(350, 31);
            txtProductName.TabIndex = 2;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(22, 129);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(97, 25);
            lblCategory.TabIndex = 26;
            lblCategory.Text = "Category *";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(186, 129);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(350, 33);
            cmbCategory.TabIndex = 3;
            // 
            // lblBarcode
            // 
            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(22, 166);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(76, 25);
            lblBarcode.TabIndex = 25;
            lblBarcode.Text = "Barcode";
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(186, 168);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(350, 31);
            txtBarcode.TabIndex = 4;
            // 
            // lblPurchasePrice
            // 
            lblPurchasePrice.AutoSize = true;
            lblPurchasePrice.Location = new Point(17, 27);
            lblPurchasePrice.Name = "lblPurchasePrice";
            lblPurchasePrice.Size = new Size(124, 25);
            lblPurchasePrice.TabIndex = 24;
            lblPurchasePrice.Text = "Purchase Price";
            // 
            // nudPurchasePrice
            // 
            nudPurchasePrice.DecimalPlaces = 2;
            nudPurchasePrice.Location = new Point(186, 30);
            nudPurchasePrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudPurchasePrice.Name = "nudPurchasePrice";
            nudPurchasePrice.Size = new Size(120, 31);
            nudPurchasePrice.TabIndex = 5;
            // 
            // lblSellingPrice
            // 
            lblSellingPrice.AutoSize = true;
            lblSellingPrice.Location = new Point(13, 74);
            lblSellingPrice.Name = "lblSellingPrice";
            lblSellingPrice.Size = new Size(106, 25);
            lblSellingPrice.TabIndex = 23;
            lblSellingPrice.Text = "Selling Price";
            // 
            // nudSellingPrice
            // 
            nudSellingPrice.DecimalPlaces = 2;
            nudSellingPrice.Location = new Point(182, 74);
            nudSellingPrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudSellingPrice.Name = "nudSellingPrice";
            nudSellingPrice.Size = new Size(120, 31);
            nudSellingPrice.TabIndex = 6;
            // 
            // lblReorderLevel
            // 
            lblReorderLevel.AutoSize = true;
            lblReorderLevel.Location = new Point(17, 114);
            lblReorderLevel.Name = "lblReorderLevel";
            lblReorderLevel.Size = new Size(118, 25);
            lblReorderLevel.TabIndex = 22;
            lblReorderLevel.Text = "Reorder Level";
            // 
            // nudReorderLevel
            // 
            nudReorderLevel.Location = new Point(182, 114);
            nudReorderLevel.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudReorderLevel.Name = "nudReorderLevel";
            nudReorderLevel.Size = new Size(120, 31);
            nudReorderLevel.TabIndex = 7;
            // 
            // lblCurrentStock
            // 
            lblCurrentStock.AutoSize = true;
            lblCurrentStock.Location = new Point(17, 153);
            lblCurrentStock.Name = "lblCurrentStock";
            lblCurrentStock.Size = new Size(118, 25);
            lblCurrentStock.TabIndex = 21;
            lblCurrentStock.Text = "Current Stock";
            // 
            // txtCurrentStock
            // 
            txtCurrentStock.Location = new Point(20, 173);
            txtCurrentStock.Name = "txtCurrentStock";
            txtCurrentStock.ReadOnly = true;
            txtCurrentStock.Size = new Size(120, 31);
            txtCurrentStock.TabIndex = 8;
            txtCurrentStock.Text = "0";
            // 
            // lblCurrentStockReadOnly
            // 
            lblCurrentStockReadOnly.AutoSize = true;
            lblCurrentStockReadOnly.ForeColor = Color.Gray;
            lblCurrentStockReadOnly.Location = new Point(147, 176);
            lblCurrentStockReadOnly.Name = "lblCurrentStockReadOnly";
            lblCurrentStockReadOnly.Size = new Size(103, 25);
            lblCurrentStockReadOnly.TabIndex = 20;
            lblCurrentStockReadOnly.Text = "(Read Only)";
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(20, 252);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(86, 29);
            chkIsActive.TabIndex = 9;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(15, 481);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(70, 30);
            btnNew.TabIndex = 10;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(91, 481);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(70, 30);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(167, 481);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(70, 30);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(243, 481);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 30);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Deactivate";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(329, 481);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(70, 30);
            btnRefresh.TabIndex = 14;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(405, 481);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(70, 30);
            btnClose.TabIndex = 15;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(6, 27);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(64, 25);
            lblSearch.TabIndex = 19;
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(9, 47);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(460, 31);
            txtSearch.TabIndex = 16;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(9, 87);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(460, 150);
            dgvProducts.TabIndex = 17;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Location = new Point(6, 252);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(208, 25);
            lblRecordCount.TabIndex = 18;
            lblRecordCount.Text = "Showing 0 of 0 Products";
            // 
            // grpBoxProductInformation
            // 
            grpBoxProductInformation.Controls.Add(txtProductCode);
            grpBoxProductInformation.Controls.Add(lblProductCode);
            grpBoxProductInformation.Controls.Add(lblProductCodeReadOnly);
            grpBoxProductInformation.Controls.Add(lblProductName);
            grpBoxProductInformation.Controls.Add(txtProductName);
            grpBoxProductInformation.Controls.Add(lblCategory);
            grpBoxProductInformation.Controls.Add(cmbCategory);
            grpBoxProductInformation.Controls.Add(lblBarcode);
            grpBoxProductInformation.Controls.Add(txtBarcode);
            grpBoxProductInformation.Location = new Point(20, 39);
            grpBoxProductInformation.Name = "grpBoxProductInformation";
            grpBoxProductInformation.Size = new Size(616, 210);
            grpBoxProductInformation.TabIndex = 30;
            grpBoxProductInformation.TabStop = false;
            grpBoxProductInformation.Text = "Product Information";
            grpBoxProductInformation.Enter += grpBoxProductInformation_Enter;
            // 
            // grpBoxPricingInventry
            // 
            grpBoxPricingInventry.Controls.Add(lblPurchasePrice);
            grpBoxPricingInventry.Controls.Add(nudPurchasePrice);
            grpBoxPricingInventry.Controls.Add(lblSellingPrice);
            grpBoxPricingInventry.Controls.Add(nudSellingPrice);
            grpBoxPricingInventry.Controls.Add(lblReorderLevel);
            grpBoxPricingInventry.Controls.Add(nudReorderLevel);
            grpBoxPricingInventry.Controls.Add(lblCurrentStock);
            grpBoxPricingInventry.Controls.Add(txtCurrentStock);
            grpBoxPricingInventry.Controls.Add(lblCurrentStockReadOnly);
            grpBoxPricingInventry.Controls.Add(chkIsActive);
            grpBoxPricingInventry.Location = new Point(20, 255);
            grpBoxPricingInventry.Name = "grpBoxPricingInventry";
            grpBoxPricingInventry.Size = new Size(360, 220);
            grpBoxPricingInventry.TabIndex = 31;
            grpBoxPricingInventry.TabStop = false;
            grpBoxPricingInventry.Text = "Pricing & Inventory  ";
            // 
            // grpBoxProductList
            // 
            grpBoxProductList.Controls.Add(lblSearch);
            grpBoxProductList.Controls.Add(txtSearch);
            grpBoxProductList.Controls.Add(dgvProducts);
            grpBoxProductList.Controls.Add(lblRecordCount);
            grpBoxProductList.Location = new Point(15, 526);
            grpBoxProductList.Name = "grpBoxProductList";
            grpBoxProductList.Size = new Size(553, 291);
            grpBoxProductList.TabIndex = 32;
            grpBoxProductList.TabStop = false;
            grpBoxProductList.Text = "Product List ";
            // 
            // picProduct
            // 
            picProduct.BorderStyle = BorderStyle.FixedSingle;
            picProduct.Location = new Point(428, 264);
            picProduct.Name = "picProduct";
            picProduct.Size = new Size(180, 180);
            picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            picProduct.TabIndex = 33;
            picProduct.TabStop = false;
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.Location = new Point(614, 350);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(112, 34);
            btnBrowseImage.TabIndex = 34;
            btnBrowseImage.Text = "Browse";
            btnBrowseImage.UseVisualStyleBackColor = true;
            btnBrowseImage.Click += btnBrowseImage_Click;
            // 
            // btnRemoveImage
            // 
            btnRemoveImage.Location = new Point(614, 399);
            btnRemoveImage.Name = "btnRemoveImage";
            btnRemoveImage.Size = new Size(112, 34);
            btnRemoveImage.TabIndex = 35;
            btnRemoveImage.Text = "Remove";
            btnRemoveImage.UseVisualStyleBackColor = true;
            btnRemoveImage.Click += btnRemoveImage_Click;
            // 
            // txtImagePath
            // 
            txtImagePath.Location = new Point(428, 450);
            txtImagePath.Name = "txtImagePath";
            txtImagePath.ReadOnly = true;
            txtImagePath.Size = new Size(228, 31);
            txtImagePath.TabIndex = 36;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(913, 832);
            Controls.Add(txtImagePath);
            Controls.Add(btnRemoveImage);
            Controls.Add(btnBrowseImage);
            Controls.Add(picProduct);
            Controls.Add(grpBoxProductList);
            Controls.Add(grpBoxPricingInventry);
            Controls.Add(grpBoxProductInformation);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnSave);
            Controls.Add(btnNew);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product Management";
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudPurchasePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSellingPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudReorderLevel).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            grpBoxProductInformation.ResumeLayout(false);
            grpBoxProductInformation.PerformLayout();
            grpBoxPricingInventry.ResumeLayout(false);
            grpBoxPricingInventry.PerformLayout();
            grpBoxProductList.ResumeLayout(false);
            grpBoxProductList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
            private System.Windows.Forms.Label lblProductCode;
            private System.Windows.Forms.TextBox txtProductCode;
            private System.Windows.Forms.Label lblProductCodeReadOnly;
            private System.Windows.Forms.Label lblProductName;
            private System.Windows.Forms.TextBox txtProductName;
            private System.Windows.Forms.Label lblCategory;
            private System.Windows.Forms.ComboBox cmbCategory;
            private System.Windows.Forms.Label lblBarcode;
            private System.Windows.Forms.TextBox txtBarcode;
            private System.Windows.Forms.Label lblPurchasePrice;
            private System.Windows.Forms.NumericUpDown nudPurchasePrice;
            private System.Windows.Forms.Label lblSellingPrice;
            private System.Windows.Forms.NumericUpDown nudSellingPrice;
            private System.Windows.Forms.Label lblReorderLevel;
            private System.Windows.Forms.NumericUpDown nudReorderLevel;
            private System.Windows.Forms.Label lblCurrentStock;
            private System.Windows.Forms.TextBox txtCurrentStock;
            private System.Windows.Forms.Label lblCurrentStockReadOnly;
            private System.Windows.Forms.CheckBox chkIsActive;
            private System.Windows.Forms.Button btnNew;
            private System.Windows.Forms.Button btnSave;
            private System.Windows.Forms.Button btnUpdate;
            private System.Windows.Forms.Button btnDelete;
            private System.Windows.Forms.Button btnRefresh;
            private System.Windows.Forms.Button btnClose;
            private System.Windows.Forms.Label lblSearch;
            private System.Windows.Forms.TextBox txtSearch;
            private System.Windows.Forms.DataGridView dgvProducts;
            private System.Windows.Forms.Label lblRecordCount;
        private GroupBox grpBoxProductInformation;
        private GroupBox grpBoxPricingInventry;
        private GroupBox grpBoxProductList;
        private PictureBox picProduct;
        private Button btnBrowseImage;
        private Button btnRemoveImage;
        private TextBox txtImagePath;
    }
}