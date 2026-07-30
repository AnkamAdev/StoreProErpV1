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
            pnlTopHeader = new Panel();
            lblHeaderTitle = new Label();
            btnHeaderClose = new Button();
            pnlMainContainer = new Panel();
            grpProductInfo = new GroupBox();
            lblProductCode = new Label();
            txtProductCode = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblBrand = new Label();
            cmbBrand = new ComboBox();
            lblUnit = new Label();
            cmbUnit = new ComboBox();
            lblPurchasePrice = new Label();
            txtPurchasePrice = new TextBox();
            lblSellingPrice = new Label();
            txtSellingPrice = new TextBox();
            lblOpeningStock = new Label();
            txtOpeningStock = new TextBox();
            lblCurrentStock = new Label();
            txtCurrentStock = new TextBox();
            lblReadOnlyHint = new Label();
            lblReorderLevel = new Label();
            txtReorderLevel = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblProductImage = new Label();
            picProductImage = new PictureBox();
            btnBrowseImage = new Button();
            btnRemoveImage = new Button();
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
            grpProductList = new GroupBox();
            dgvProducts = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colProduct = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colBrand = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colSellingPrice = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewTextBoxColumn();
            lblRecordCount = new Label();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpProductInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            pnlActionButtons.SuspendLayout();
            pnlSearch.SuspendLayout();
            grpProductList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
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
            lblHeaderTitle.Size = new Size(158, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Product Master";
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
            pnlMainContainer.Controls.Add(grpProductInfo);
            pnlMainContainer.Controls.Add(pnlActionButtons);
            pnlMainContainer.Controls.Add(pnlSearch);
            pnlMainContainer.Controls.Add(grpProductList);
            pnlMainContainer.Controls.Add(lblRecordCount);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 58);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(21, 25, 21, 25);
            pnlMainContainer.Size = new Size(1120, 1377);
            pnlMainContainer.TabIndex = 101;
            // 
            // grpProductInfo
            // 
            grpProductInfo.Controls.Add(lblProductCode);
            grpProductInfo.Controls.Add(txtProductCode);
            grpProductInfo.Controls.Add(lblBarcode);
            grpProductInfo.Controls.Add(txtBarcode);
            grpProductInfo.Controls.Add(lblProductName);
            grpProductInfo.Controls.Add(txtProductName);
            grpProductInfo.Controls.Add(lblCategory);
            grpProductInfo.Controls.Add(cmbCategory);
            grpProductInfo.Controls.Add(lblBrand);
            grpProductInfo.Controls.Add(cmbBrand);
            grpProductInfo.Controls.Add(lblUnit);
            grpProductInfo.Controls.Add(cmbUnit);
            grpProductInfo.Controls.Add(lblPurchasePrice);
            grpProductInfo.Controls.Add(txtPurchasePrice);
            grpProductInfo.Controls.Add(lblSellingPrice);
            grpProductInfo.Controls.Add(txtSellingPrice);
            grpProductInfo.Controls.Add(lblOpeningStock);
            grpProductInfo.Controls.Add(txtOpeningStock);
            grpProductInfo.Controls.Add(lblCurrentStock);
            grpProductInfo.Controls.Add(txtCurrentStock);
            grpProductInfo.Controls.Add(lblReadOnlyHint);
            grpProductInfo.Controls.Add(lblReorderLevel);
            grpProductInfo.Controls.Add(txtReorderLevel);
            grpProductInfo.Controls.Add(lblDescription);
            grpProductInfo.Controls.Add(txtDescription);
            grpProductInfo.Controls.Add(lblProductImage);
            grpProductInfo.Controls.Add(picProductImage);
            grpProductInfo.Controls.Add(btnBrowseImage);
            grpProductInfo.Controls.Add(btnRemoveImage);
            grpProductInfo.Controls.Add(chkIsActive);
            grpProductInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpProductInfo.Location = new Point(21, 17);
            grpProductInfo.Margin = new Padding(4, 5, 4, 5);
            grpProductInfo.Name = "grpProductInfo";
            grpProductInfo.Padding = new Padding(4, 5, 4, 5);
            grpProductInfo.Size = new Size(1057, 800);
            grpProductInfo.TabIndex = 0;
            grpProductInfo.TabStop = false;
            grpProductInfo.Text = "PRODUCT INFORMATION";
            // 
            // lblProductCode
            // 
            lblProductCode.AutoSize = true;
            lblProductCode.Font = new Font("Segoe UI", 9F);
            lblProductCode.Location = new Point(21, 50);
            lblProductCode.Margin = new Padding(4, 0, 4, 0);
            lblProductCode.Name = "lblProductCode";
            lblProductCode.Size = new Size(130, 25);
            lblProductCode.TabIndex = 20;
            lblProductCode.Text = "Product Code :";
            // 
            // txtProductCode
            // 
            txtProductCode.Font = new Font("Segoe UI", 9F);
            txtProductCode.Location = new Point(164, 45);
            txtProductCode.Margin = new Padding(4, 5, 4, 5);
            txtProductCode.Name = "txtProductCode";
            txtProductCode.Size = new Size(170, 31);
            txtProductCode.TabIndex = 0;
            txtProductCode.Text = "PRD000001";
            // 
            // lblBarcode
            // 
            lblBarcode.AutoSize = true;
            lblBarcode.Font = new Font("Segoe UI", 9F);
            lblBarcode.Location = new Point(371, 50);
            lblBarcode.Margin = new Padding(4, 0, 4, 0);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(85, 25);
            lblBarcode.TabIndex = 21;
            lblBarcode.Text = "Barcode :";
            // 
            // txtBarcode
            // 
            txtBarcode.Font = new Font("Segoe UI", 9F);
            txtBarcode.Location = new Point(471, 45);
            txtBarcode.Margin = new Padding(4, 5, 4, 5);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(213, 31);
            txtBarcode.TabIndex = 1;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 9F);
            lblProductName.Location = new Point(21, 108);
            lblProductName.Margin = new Padding(4, 0, 4, 0);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(135, 25);
            lblProductName.TabIndex = 22;
            lblProductName.Text = "Product Name :";
            // 
            // txtProductName
            // 
            txtProductName.Font = new Font("Segoe UI", 9F);
            txtProductName.Location = new Point(164, 103);
            txtProductName.Margin = new Padding(4, 5, 4, 5);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(520, 31);
            txtProductName.TabIndex = 2;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F);
            lblCategory.Location = new Point(21, 167);
            lblCategory.Margin = new Padding(4, 0, 4, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(93, 25);
            lblCategory.TabIndex = 23;
            lblCategory.Text = "Category :";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(164, 162);
            cmbCategory.Margin = new Padding(4, 5, 4, 5);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(313, 33);
            cmbCategory.TabIndex = 3;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 9F);
            lblBrand.Location = new Point(21, 225);
            lblBrand.Margin = new Padding(4, 0, 4, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(67, 25);
            lblBrand.TabIndex = 24;
            lblBrand.Text = "Brand :";
            // 
            // cmbBrand
            // 
            cmbBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBrand.Font = new Font("Segoe UI", 9F);
            cmbBrand.FormattingEnabled = true;
            cmbBrand.Location = new Point(164, 220);
            cmbBrand.Margin = new Padding(4, 5, 4, 5);
            cmbBrand.Name = "cmbBrand";
            cmbBrand.Size = new Size(313, 33);
            cmbBrand.TabIndex = 4;
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Segoe UI", 9F);
            lblUnit.Location = new Point(21, 283);
            lblUnit.Margin = new Padding(4, 0, 4, 0);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(53, 25);
            lblUnit.TabIndex = 25;
            lblUnit.Text = "Unit :";
            // 
            // cmbUnit
            // 
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.Font = new Font("Segoe UI", 9F);
            cmbUnit.FormattingEnabled = true;
            cmbUnit.Location = new Point(164, 278);
            cmbUnit.Margin = new Padding(4, 5, 4, 5);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(313, 33);
            cmbUnit.TabIndex = 5;
            // 
            // lblPurchasePrice
            // 
            lblPurchasePrice.AutoSize = true;
            lblPurchasePrice.Font = new Font("Segoe UI", 9F);
            lblPurchasePrice.Location = new Point(21, 342);
            lblPurchasePrice.Margin = new Padding(4, 0, 4, 0);
            lblPurchasePrice.Name = "lblPurchasePrice";
            lblPurchasePrice.Size = new Size(133, 25);
            lblPurchasePrice.TabIndex = 26;
            lblPurchasePrice.Text = "Purchase Price :";
            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.Font = new Font("Segoe UI", 9F);
            txtPurchasePrice.Location = new Point(164, 337);
            txtPurchasePrice.Margin = new Padding(4, 5, 4, 5);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.Size = new Size(127, 31);
            txtPurchasePrice.TabIndex = 6;
            // 
            // lblSellingPrice
            // 
            lblSellingPrice.AutoSize = true;
            lblSellingPrice.Font = new Font("Segoe UI", 9F);
            lblSellingPrice.Location = new Point(314, 342);
            lblSellingPrice.Margin = new Padding(4, 0, 4, 0);
            lblSellingPrice.Name = "lblSellingPrice";
            lblSellingPrice.Size = new Size(115, 25);
            lblSellingPrice.TabIndex = 27;
            lblSellingPrice.Text = "Selling Price :";
            // 
            // txtSellingPrice
            // 
            txtSellingPrice.Font = new Font("Segoe UI", 9F);
            txtSellingPrice.Location = new Point(429, 337);
            txtSellingPrice.Margin = new Padding(4, 5, 4, 5);
            txtSellingPrice.Name = "txtSellingPrice";
            txtSellingPrice.Size = new Size(127, 31);
            txtSellingPrice.TabIndex = 7;
            // 
            // lblOpeningStock
            // 
            lblOpeningStock.AutoSize = true;
            lblOpeningStock.Font = new Font("Segoe UI", 9F);
            lblOpeningStock.Location = new Point(21, 400);
            lblOpeningStock.Margin = new Padding(4, 0, 4, 0);
            lblOpeningStock.Name = "lblOpeningStock";
            lblOpeningStock.Size = new Size(138, 25);
            lblOpeningStock.TabIndex = 28;
            lblOpeningStock.Text = "Opening Stock :";
            // 
            // txtOpeningStock
            // 
            txtOpeningStock.Font = new Font("Segoe UI", 9F);
            txtOpeningStock.Location = new Point(164, 395);
            txtOpeningStock.Margin = new Padding(4, 5, 4, 5);
            txtOpeningStock.Name = "txtOpeningStock";
            txtOpeningStock.Size = new Size(127, 31);
            txtOpeningStock.TabIndex = 8;
            // 
            // lblCurrentStock
            // 
            lblCurrentStock.AutoSize = true;
            lblCurrentStock.Font = new Font("Segoe UI", 9F);
            lblCurrentStock.Location = new Point(314, 400);
            lblCurrentStock.Margin = new Padding(4, 0, 4, 0);
            lblCurrentStock.Name = "lblCurrentStock";
            lblCurrentStock.Size = new Size(127, 25);
            lblCurrentStock.TabIndex = 29;
            lblCurrentStock.Text = "Current Stock :";
            // 
            // txtCurrentStock
            // 
            txtCurrentStock.BackColor = Color.White;
            txtCurrentStock.Font = new Font("Segoe UI", 9F);
            txtCurrentStock.Location = new Point(440, 395);
            txtCurrentStock.Margin = new Padding(4, 5, 4, 5);
            txtCurrentStock.Name = "txtCurrentStock";
            txtCurrentStock.ReadOnly = true;
            txtCurrentStock.Size = new Size(127, 31);
            txtCurrentStock.TabIndex = 9;
            // 
            // lblReadOnlyHint
            // 
            lblReadOnlyHint.AutoSize = true;
            lblReadOnlyHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblReadOnlyHint.ForeColor = Color.Gray;
            lblReadOnlyHint.Location = new Point(577, 402);
            lblReadOnlyHint.Margin = new Padding(4, 0, 4, 0);
            lblReadOnlyHint.Name = "lblReadOnlyHint";
            lblReadOnlyHint.Size = new Size(96, 23);
            lblReadOnlyHint.TabIndex = 30;
            lblReadOnlyHint.Text = "(Read Only)";
            // 
            // lblReorderLevel
            // 
            lblReorderLevel.AutoSize = true;
            lblReorderLevel.Font = new Font("Segoe UI", 9F);
            lblReorderLevel.Location = new Point(21, 458);
            lblReorderLevel.Margin = new Padding(4, 0, 4, 0);
            lblReorderLevel.Name = "lblReorderLevel";
            lblReorderLevel.Size = new Size(127, 25);
            lblReorderLevel.TabIndex = 31;
            lblReorderLevel.Text = "Reorder Level :";
            // 
            // txtReorderLevel
            // 
            txtReorderLevel.Font = new Font("Segoe UI", 9F);
            txtReorderLevel.Location = new Point(164, 453);
            txtReorderLevel.Margin = new Padding(4, 5, 4, 5);
            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.Size = new Size(127, 31);
            txtReorderLevel.TabIndex = 10;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.Location = new Point(21, 517);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(111, 25);
            lblDescription.TabIndex = 32;
            lblDescription.Text = "Description :";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9F);
            txtDescription.Location = new Point(21, 550);
            txtDescription.Margin = new Padding(4, 5, 4, 5);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(663, 56);
            txtDescription.TabIndex = 11;
            // 
            // lblProductImage
            // 
            lblProductImage.AutoSize = true;
            lblProductImage.Font = new Font("Segoe UI", 9F);
            lblProductImage.Location = new Point(21, 625);
            lblProductImage.Margin = new Padding(4, 0, 4, 0);
            lblProductImage.Name = "lblProductImage";
            lblProductImage.Size = new Size(138, 25);
            lblProductImage.TabIndex = 33;
            lblProductImage.Text = "Product Image :";
            // 
            // picProductImage
            // 
            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.Location = new Point(21, 658);
            picProductImage.Margin = new Padding(4, 5, 4, 5);
            picProductImage.Name = "picProductImage";
            picProductImage.Size = new Size(99, 115);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            picProductImage.TabIndex = 34;
            picProductImage.TabStop = false;
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.Font = new Font("Segoe UI", 8.5F);
            btnBrowseImage.Location = new Point(136, 730);
            btnBrowseImage.Margin = new Padding(4, 5, 4, 5);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(86, 42);
            btnBrowseImage.TabIndex = 12;
            btnBrowseImage.Text = "Browse";
            btnBrowseImage.UseVisualStyleBackColor = true;
            btnBrowseImage.Click += btnBrowseImage_Click;
            // 
            // btnRemoveImage
            // 
            btnRemoveImage.Font = new Font("Segoe UI", 8.5F);
            btnRemoveImage.Location = new Point(229, 730);
            btnRemoveImage.Margin = new Padding(4, 5, 4, 5);
            btnRemoveImage.Name = "btnRemoveImage";
            btnRemoveImage.Size = new Size(86, 42);
            btnRemoveImage.TabIndex = 13;
            btnRemoveImage.Text = "Remove";
            btnRemoveImage.UseVisualStyleBackColor = true;
            btnRemoveImage.Click += btnRemoveImage_Click;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI", 9F);
            chkIsActive.Location = new Point(357, 737);
            chkIsActive.Margin = new Padding(4, 5, 4, 5);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(86, 29);
            chkIsActive.TabIndex = 14;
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
            pnlActionButtons.Location = new Point(21, 833);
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
            btnSave.TabIndex = 15;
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
            btnUpdate.TabIndex = 16;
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
            btnDelete.TabIndex = 17;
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
            btnNew.TabIndex = 18;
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
            btnRefresh.TabIndex = 19;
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
            btnClose.TabIndex = 20;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Location = new Point(21, 925);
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
            txtSearch.TabIndex = 21;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // grpProductList
            // 
            grpProductList.Controls.Add(dgvProducts);
            grpProductList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpProductList.Location = new Point(21, 992);
            grpProductList.Margin = new Padding(4, 5, 4, 5);
            grpProductList.Name = "grpProductList";
            grpProductList.Padding = new Padding(4, 5, 4, 5);
            grpProductList.Size = new Size(1057, 300);
            grpProductList.TabIndex = 3;
            grpProductList.TabStop = false;
            grpProductList.Text = "Product List";
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colCode, colProduct, colCategory, colBrand, colUnit, colSellingPrice, colStock, colActive });
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Font = new Font("Segoe UI", 9F);
            dgvProducts.Location = new Point(4, 31);
            dgvProducts.Margin = new Padding(4, 5, 4, 5);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1049, 264);
            dgvProducts.TabIndex = 22;
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
            // 
            // colCode
            // 
            colCode.HeaderText = "Code";
            colCode.MinimumWidth = 8;
            colCode.Name = "colCode";
            colCode.ReadOnly = true;
            colCode.Width = 150;
            // 
            // colProduct
            // 
            colProduct.HeaderText = "Product";
            colProduct.MinimumWidth = 8;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            colProduct.Width = 150;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 8;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 150;
            // 
            // colBrand
            // 
            colBrand.HeaderText = "Brand";
            colBrand.MinimumWidth = 8;
            colBrand.Name = "colBrand";
            colBrand.ReadOnly = true;
            colBrand.Width = 150;
            // 
            // colUnit
            // 
            colUnit.HeaderText = "Unit";
            colUnit.MinimumWidth = 8;
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;
            colUnit.Width = 150;
            // 
            // colSellingPrice
            // 
            colSellingPrice.HeaderText = "Selling Price";
            colSellingPrice.MinimumWidth = 8;
            colSellingPrice.Name = "colSellingPrice";
            colSellingPrice.ReadOnly = true;
            colSellingPrice.Width = 150;
            // 
            // colStock
            // 
            colStock.HeaderText = "Stock";
            colStock.MinimumWidth = 8;
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            colStock.Width = 150;
            // 
            // colActive
            // 
            colActive.HeaderText = "Active";
            colActive.MinimumWidth = 8;
            colActive.Name = "colActive";
            colActive.ReadOnly = true;
            colActive.Width = 150;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9F);
            lblRecordCount.Location = new Point(21, 1308);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(99, 25);
            lblRecordCount.TabIndex = 4;
            lblRecordCount.Text = "Records : 0";
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1120, 1435);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Product Master";
            WindowState = FormWindowState.Maximized;
            Load += ProductForm_Load;
            KeyDown += ProductForm_KeyDown;
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            pnlMainContainer.PerformLayout();
            grpProductInfo.ResumeLayout(false);
            grpProductInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            pnlActionButtons.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpProductList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
            private System.Windows.Forms.Label lblHeaderTitle;
            private System.Windows.Forms.Button btnHeaderClose;
            private System.Windows.Forms.Panel pnlMainContainer;
            private System.Windows.Forms.GroupBox grpProductInfo;
            private System.Windows.Forms.Label lblProductCode;
            private System.Windows.Forms.TextBox txtProductCode;
            private System.Windows.Forms.Label lblBarcode;
            private System.Windows.Forms.TextBox txtBarcode;
            private System.Windows.Forms.Label lblProductName;
            private System.Windows.Forms.TextBox txtProductName;
            private System.Windows.Forms.Label lblCategory;
            private System.Windows.Forms.ComboBox cmbCategory;
            private System.Windows.Forms.Label lblBrand;
            private System.Windows.Forms.ComboBox cmbBrand;
            private System.Windows.Forms.Label lblUnit;
            private System.Windows.Forms.ComboBox cmbUnit;
            private System.Windows.Forms.Label lblPurchasePrice;
            private System.Windows.Forms.TextBox txtPurchasePrice;
            private System.Windows.Forms.Label lblSellingPrice;
            private System.Windows.Forms.TextBox txtSellingPrice;
            private System.Windows.Forms.Label lblOpeningStock;
            private System.Windows.Forms.TextBox txtOpeningStock;
            private System.Windows.Forms.Label lblCurrentStock;
            private System.Windows.Forms.TextBox txtCurrentStock;
            private System.Windows.Forms.Label lblReadOnlyHint;
            private System.Windows.Forms.Label lblReorderLevel;
            private System.Windows.Forms.TextBox txtReorderLevel;
            private System.Windows.Forms.Label lblDescription;
            private System.Windows.Forms.TextBox txtDescription;
            private System.Windows.Forms.Label lblProductImage;
            private System.Windows.Forms.PictureBox picProductImage;
            private System.Windows.Forms.Button btnBrowseImage;
            private System.Windows.Forms.Button btnRemoveImage;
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
            private System.Windows.Forms.GroupBox grpProductList;
            private System.Windows.Forms.DataGridView dgvProducts;
            private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
            private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
            private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
            private System.Windows.Forms.DataGridViewTextBoxColumn colBrand;
            private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
            private System.Windows.Forms.DataGridViewTextBoxColumn colSellingPrice;
            private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
            private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
            private System.Windows.Forms.Label lblRecordCount;
        }
    }

