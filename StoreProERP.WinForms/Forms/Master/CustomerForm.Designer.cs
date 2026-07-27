namespace StoreProERP.Forms.Master
{   
    partial class CustomerForm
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
            grpCustomerInfo = new GroupBox();
            lblCustomerCode = new Label();
            txtCustomerCode = new TextBox();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            lblContactPerson = new Label();
            txtContactPerson = new TextBox();
            lblMobileNo = new Label();
            txtMobileNo = new TextBox();
            lblAlternateMobile = new Label();
            txtAlternateMobile = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblGSTIN = new Label();
            txtGSTIN = new TextBox();
            picCustomer = new PictureBox();
            btnBrowseImage = new Button();
            btnRemoveImage = new Button();
            grpAddress = new GroupBox();
            lblAddressLine1 = new Label();
            txtAddressLine1 = new TextBox();
            lblAddressLine2 = new Label();
            txtAddressLine2 = new TextBox();
            lblCity = new Label();
            txtCity = new TextBox();
            lblState = new Label();
            txtState = new TextBox();
            lblPostalCode = new Label();
            txtPostalCode = new TextBox();
            grpFinancial = new GroupBox();
            lblCreditLimit = new Label();
            nudCreditLimit = new NumericUpDown();
            lblOpeningBalance = new Label();
            nudOpeningBalance = new NumericUpDown();
            chkIsActive = new CheckBox();
            pnlSearch = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblRecordCount = new Label();
            grpCustomerList = new GroupBox();
            dgvCustomers = new DataGridView();
            colCustomerCode = new DataGridViewTextBoxColumn();
            colCustomerName = new DataGridViewTextBoxColumn();
            colContactPerson = new DataGridViewTextBoxColumn();
            colMobile = new DataGridViewTextBoxColumn();
            colCity = new DataGridViewTextBoxColumn();
            colCreditLimit = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colCustomerId = new DataGridViewTextBoxColumn();
            colImagePath = new DataGridViewTextBoxColumn();
            colAddress = new DataGridViewTextBoxColumn();
            colGSTIN = new DataGridViewTextBoxColumn();
            colOpeningBalance = new DataGridViewTextBoxColumn();
            pnlActionButtons = new Panel();
            btnNew = new Button();
            btnSave = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpCustomerInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCustomer).BeginInit();
            grpAddress.SuspendLayout();
            grpFinancial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCreditLimit).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOpeningBalance).BeginInit();
            pnlSearch.SuspendLayout();
            grpCustomerList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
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
            lblHeaderTitle.Size = new Size(174, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Customer Master";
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
            btnHeaderClose.Click += btnHeaderClose_Click;
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.AutoScroll = true;
            pnlMainContainer.Controls.Add(grpCustomerInfo);
            pnlMainContainer.Controls.Add(grpAddress);
            pnlMainContainer.Controls.Add(grpFinancial);
            pnlMainContainer.Controls.Add(pnlSearch);
            pnlMainContainer.Controls.Add(grpCustomerList);
            pnlMainContainer.Controls.Add(pnlActionButtons);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 58);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(21, 25, 21, 25);
            pnlMainContainer.Size = new Size(1120, 1056);
            pnlMainContainer.TabIndex = 101;
            // 
            // grpCustomerInfo
            // 
            grpCustomerInfo.Controls.Add(lblCustomerCode);
            grpCustomerInfo.Controls.Add(txtCustomerCode);
            grpCustomerInfo.Controls.Add(lblCustomerName);
            grpCustomerInfo.Controls.Add(txtCustomerName);
            grpCustomerInfo.Controls.Add(lblContactPerson);
            grpCustomerInfo.Controls.Add(txtContactPerson);
            grpCustomerInfo.Controls.Add(lblMobileNo);
            grpCustomerInfo.Controls.Add(txtMobileNo);
            grpCustomerInfo.Controls.Add(lblAlternateMobile);
            grpCustomerInfo.Controls.Add(txtAlternateMobile);
            grpCustomerInfo.Controls.Add(lblEmail);
            grpCustomerInfo.Controls.Add(txtEmail);
            grpCustomerInfo.Controls.Add(lblGSTIN);
            grpCustomerInfo.Controls.Add(txtGSTIN);
            grpCustomerInfo.Controls.Add(picCustomer);
            grpCustomerInfo.Controls.Add(btnBrowseImage);
            grpCustomerInfo.Controls.Add(btnRemoveImage);
            grpCustomerInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpCustomerInfo.Location = new Point(21, 17);
            grpCustomerInfo.Margin = new Padding(4, 5, 4, 5);
            grpCustomerInfo.Name = "grpCustomerInfo";
            grpCustomerInfo.Padding = new Padding(4, 5, 4, 5);
            grpCustomerInfo.Size = new Size(1057, 265);
            grpCustomerInfo.TabIndex = 0;
            grpCustomerInfo.TabStop = false;
            grpCustomerInfo.Text = "Customer Information";
            // 
            // lblCustomerCode
            // 
            lblCustomerCode.AutoSize = true;
            lblCustomerCode.Font = new Font("Segoe UI", 9F);
            lblCustomerCode.Location = new Point(21, 50);
            lblCustomerCode.Margin = new Padding(4, 0, 4, 0);
            lblCustomerCode.Name = "lblCustomerCode";
            lblCustomerCode.Size = new Size(145, 25);
            lblCustomerCode.TabIndex = 10;
            lblCustomerCode.Text = "Customer Code :";
            // 
            // txtCustomerCode
            // 
            txtCustomerCode.Font = new Font("Segoe UI", 9F);
            txtCustomerCode.Location = new Point(171, 45);
            txtCustomerCode.Margin = new Padding(4, 5, 4, 5);
            txtCustomerCode.Name = "txtCustomerCode";
            txtCustomerCode.Size = new Size(227, 31);
            txtCustomerCode.TabIndex = 0;
            txtCustomerCode.Text = "CUS000001";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 9F);
            lblCustomerName.Location = new Point(443, 50);
            lblCustomerName.Margin = new Padding(4, 0, 4, 0);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(150, 25);
            lblCustomerName.TabIndex = 11;
            lblCustomerName.Text = "Customer Name :";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Font = new Font("Segoe UI", 9F);
            txtCustomerName.Location = new Point(593, 45);
            txtCustomerName.Margin = new Padding(4, 5, 4, 5);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(255, 31);
            txtCustomerName.TabIndex = 1;
            // 
            // lblContactPerson
            // 
            lblContactPerson.AutoSize = true;
            lblContactPerson.Font = new Font("Segoe UI", 9F);
            lblContactPerson.Location = new Point(21, 108);
            lblContactPerson.Margin = new Padding(4, 0, 4, 0);
            lblContactPerson.Name = "lblContactPerson";
            lblContactPerson.Size = new Size(140, 25);
            lblContactPerson.TabIndex = 12;
            lblContactPerson.Text = "Contact Person :";
            // 
            // txtContactPerson
            // 
            txtContactPerson.Font = new Font("Segoe UI", 9F);
            txtContactPerson.Location = new Point(171, 103);
            txtContactPerson.Margin = new Padding(4, 5, 4, 5);
            txtContactPerson.Name = "txtContactPerson";
            txtContactPerson.Size = new Size(227, 31);
            txtContactPerson.TabIndex = 2;
            // 
            // lblMobileNo
            // 
            lblMobileNo.AutoSize = true;
            lblMobileNo.Font = new Font("Segoe UI", 9F);
            lblMobileNo.Location = new Point(443, 108);
            lblMobileNo.Margin = new Padding(4, 0, 4, 0);
            lblMobileNo.Name = "lblMobileNo";
            lblMobileNo.Size = new Size(105, 25);
            lblMobileNo.TabIndex = 13;
            lblMobileNo.Text = "Mobile No :";
            // 
            // txtMobileNo
            // 
            txtMobileNo.Font = new Font("Segoe UI", 9F);
            txtMobileNo.Location = new Point(593, 103);
            txtMobileNo.Margin = new Padding(4, 5, 4, 5);
            txtMobileNo.Name = "txtMobileNo";
            txtMobileNo.Size = new Size(255, 31);
            txtMobileNo.TabIndex = 3;
            // 
            // lblAlternateMobile
            // 
            lblAlternateMobile.AutoSize = true;
            lblAlternateMobile.Font = new Font("Segoe UI", 9F);
            lblAlternateMobile.Location = new Point(21, 167);
            lblAlternateMobile.Margin = new Padding(4, 0, 4, 0);
            lblAlternateMobile.Name = "lblAlternateMobile";
            lblAlternateMobile.Size = new Size(103, 25);
            lblAlternateMobile.TabIndex = 14;
            lblAlternateMobile.Text = "Alt Mobile :";
            // 
            // txtAlternateMobile
            // 
            txtAlternateMobile.Font = new Font("Segoe UI", 9F);
            txtAlternateMobile.Location = new Point(171, 162);
            txtAlternateMobile.Margin = new Padding(4, 5, 4, 5);
            txtAlternateMobile.Name = "txtAlternateMobile";
            txtAlternateMobile.Size = new Size(227, 31);
            txtAlternateMobile.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.Location = new Point(443, 167);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(63, 25);
            lblEmail.TabIndex = 15;
            lblEmail.Text = "Email :";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(593, 162);
            txtEmail.Margin = new Padding(4, 5, 4, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(255, 31);
            txtEmail.TabIndex = 5;
            // 
            // lblGSTIN
            // 
            lblGSTIN.AutoSize = true;
            lblGSTIN.Font = new Font("Segoe UI", 9F);
            lblGSTIN.Location = new Point(21, 225);
            lblGSTIN.Margin = new Padding(4, 0, 4, 0);
            lblGSTIN.Name = "lblGSTIN";
            lblGSTIN.Size = new Size(70, 25);
            lblGSTIN.TabIndex = 16;
            lblGSTIN.Text = "GSTIN :";
            // 
            // txtGSTIN
            // 
            txtGSTIN.Font = new Font("Segoe UI", 9F);
            txtGSTIN.Location = new Point(171, 220);
            txtGSTIN.Margin = new Padding(4, 5, 4, 5);
            txtGSTIN.Name = "txtGSTIN";
            txtGSTIN.Size = new Size(227, 31);
            txtGSTIN.TabIndex = 6;
            // 
            // picCustomer
            // 
            picCustomer.BorderStyle = BorderStyle.FixedSingle;
            picCustomer.Location = new Point(864, 33);
            picCustomer.Margin = new Padding(4, 5, 4, 5);
            picCustomer.Name = "picCustomer";
            picCustomer.Size = new Size(171, 174);
            picCustomer.SizeMode = PictureBoxSizeMode.Zoom;
            picCustomer.TabIndex = 17;
            picCustomer.TabStop = false;
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.Font = new Font("Segoe UI", 8F);
            btnBrowseImage.Location = new Point(864, 218);
            btnBrowseImage.Margin = new Padding(4, 5, 4, 5);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(83, 42);
            btnBrowseImage.TabIndex = 13;
            btnBrowseImage.Text = "Browse";
            btnBrowseImage.UseVisualStyleBackColor = true;
            btnBrowseImage.Click += btnBrowseImage_Click;
            // 
            // btnRemoveImage
            // 
            btnRemoveImage.Font = new Font("Segoe UI", 8F);
            btnRemoveImage.Location = new Point(953, 218);
            btnRemoveImage.Margin = new Padding(4, 5, 4, 5);
            btnRemoveImage.Name = "btnRemoveImage";
            btnRemoveImage.Size = new Size(83, 42);
            btnRemoveImage.TabIndex = 14;
            btnRemoveImage.Text = "Remove";
            btnRemoveImage.UseVisualStyleBackColor = true;
            btnRemoveImage.Click += btnRemoveImage_Click;
            // 
            // grpAddress
            // 
            grpAddress.Controls.Add(lblAddressLine1);
            grpAddress.Controls.Add(txtAddressLine1);
            grpAddress.Controls.Add(lblAddressLine2);
            grpAddress.Controls.Add(txtAddressLine2);
            grpAddress.Controls.Add(lblCity);
            grpAddress.Controls.Add(txtCity);
            grpAddress.Controls.Add(lblState);
            grpAddress.Controls.Add(txtState);
            grpAddress.Controls.Add(lblPostalCode);
            grpAddress.Controls.Add(txtPostalCode);
            grpAddress.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpAddress.Location = new Point(21, 292);
            grpAddress.Margin = new Padding(4, 5, 4, 5);
            grpAddress.Name = "grpAddress";
            grpAddress.Padding = new Padding(4, 5, 4, 5);
            grpAddress.Size = new Size(1057, 193);
            grpAddress.TabIndex = 1;
            grpAddress.TabStop = false;
            grpAddress.Text = "Address Information";
            // 
            // lblAddressLine1
            // 
            lblAddressLine1.AutoSize = true;
            lblAddressLine1.Font = new Font("Segoe UI", 9F);
            lblAddressLine1.Location = new Point(21, 50);
            lblAddressLine1.Margin = new Padding(4, 0, 4, 0);
            lblAddressLine1.Name = "lblAddressLine1";
            lblAddressLine1.Size = new Size(137, 25);
            lblAddressLine1.TabIndex = 10;
            lblAddressLine1.Text = "Address Line 1 :";
            // 
            // txtAddressLine1
            // 
            txtAddressLine1.Font = new Font("Segoe UI", 9F);
            txtAddressLine1.Location = new Point(171, 45);
            txtAddressLine1.Margin = new Padding(4, 5, 4, 5);
            txtAddressLine1.Name = "txtAddressLine1";
            txtAddressLine1.Size = new Size(677, 31);
            txtAddressLine1.TabIndex = 7;
            // 
            // lblAddressLine2
            // 
            lblAddressLine2.AutoSize = true;
            lblAddressLine2.Font = new Font("Segoe UI", 9F);
            lblAddressLine2.Location = new Point(21, 100);
            lblAddressLine2.Margin = new Padding(4, 0, 4, 0);
            lblAddressLine2.Name = "lblAddressLine2";
            lblAddressLine2.Size = new Size(137, 25);
            lblAddressLine2.TabIndex = 11;
            lblAddressLine2.Text = "Address Line 2 :";
            // 
            // txtAddressLine2
            // 
            txtAddressLine2.Font = new Font("Segoe UI", 9F);
            txtAddressLine2.Location = new Point(171, 95);
            txtAddressLine2.Margin = new Padding(4, 5, 4, 5);
            txtAddressLine2.Name = "txtAddressLine2";
            txtAddressLine2.Size = new Size(677, 31);
            txtAddressLine2.TabIndex = 8;
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Font = new Font("Segoe UI", 9F);
            lblCity.Location = new Point(21, 150);
            lblCity.Margin = new Padding(4, 0, 4, 0);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(51, 25);
            lblCity.TabIndex = 12;
            lblCity.Text = "City :";
            // 
            // txtCity
            // 
            txtCity.Font = new Font("Segoe UI", 9F);
            txtCity.Location = new Point(171, 145);
            txtCity.Margin = new Padding(4, 5, 4, 5);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(198, 31);
            txtCity.TabIndex = 9;
            // 
            // lblState
            // 
            lblState.AutoSize = true;
            lblState.Font = new Font("Segoe UI", 9F);
            lblState.Location = new Point(393, 150);
            lblState.Margin = new Padding(4, 0, 4, 0);
            lblState.Name = "lblState";
            lblState.Size = new Size(60, 25);
            lblState.TabIndex = 13;
            lblState.Text = "State :";
            // 
            // txtState
            // 
            txtState.Font = new Font("Segoe UI", 9F);
            txtState.Location = new Point(464, 145);
            txtState.Margin = new Padding(4, 5, 4, 5);
            txtState.Name = "txtState";
            txtState.Size = new Size(198, 31);
            txtState.TabIndex = 10;
            // 
            // lblPostalCode
            // 
            lblPostalCode.AutoSize = true;
            lblPostalCode.Font = new Font("Segoe UI", 9F);
            lblPostalCode.Location = new Point(686, 150);
            lblPostalCode.Margin = new Padding(4, 0, 4, 0);
            lblPostalCode.Name = "lblPostalCode";
            lblPostalCode.Size = new Size(115, 25);
            lblPostalCode.TabIndex = 14;
            lblPostalCode.Text = "Postal Code :";
            // 
            // txtPostalCode
            // 
            txtPostalCode.Font = new Font("Segoe UI", 9F);
            txtPostalCode.Location = new Point(800, 145);
            txtPostalCode.Margin = new Padding(4, 5, 4, 5);
            txtPostalCode.Name = "txtPostalCode";
            txtPostalCode.Size = new Size(141, 31);
            txtPostalCode.TabIndex = 11;
            // 
            // grpFinancial
            // 
            grpFinancial.Controls.Add(lblCreditLimit);
            grpFinancial.Controls.Add(nudCreditLimit);
            grpFinancial.Controls.Add(lblOpeningBalance);
            grpFinancial.Controls.Add(nudOpeningBalance);
            grpFinancial.Controls.Add(chkIsActive);
            grpFinancial.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpFinancial.Location = new Point(21, 495);
            grpFinancial.Margin = new Padding(4, 5, 4, 5);
            grpFinancial.Name = "grpFinancial";
            grpFinancial.Padding = new Padding(4, 5, 4, 5);
            grpFinancial.Size = new Size(1057, 107);
            grpFinancial.TabIndex = 2;
            grpFinancial.TabStop = false;
            grpFinancial.Text = "Financial Information";
            // 
            // lblCreditLimit
            // 
            lblCreditLimit.AutoSize = true;
            lblCreditLimit.Font = new Font("Segoe UI", 9F);
            lblCreditLimit.Location = new Point(14, 31);
            lblCreditLimit.Margin = new Padding(4, 0, 4, 0);
            lblCreditLimit.Name = "lblCreditLimit";
            lblCreditLimit.Size = new Size(111, 25);
            lblCreditLimit.TabIndex = 10;
            lblCreditLimit.Text = "Credit Limit :";
            // 
            // nudCreditLimit
            // 
            nudCreditLimit.DecimalPlaces = 2;
            nudCreditLimit.Font = new Font("Segoe UI", 9F);
            nudCreditLimit.Location = new Point(164, 26);
            nudCreditLimit.Margin = new Padding(4, 5, 4, 5);
            nudCreditLimit.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudCreditLimit.Name = "nudCreditLimit";
            nudCreditLimit.Size = new Size(200, 31);
            nudCreditLimit.TabIndex = 12;
            // 
            // lblOpeningBalance
            // 
            lblOpeningBalance.AutoSize = true;
            lblOpeningBalance.Font = new Font("Segoe UI", 9F);
            lblOpeningBalance.Location = new Point(400, 31);
            lblOpeningBalance.Margin = new Padding(4, 0, 4, 0);
            lblOpeningBalance.Name = "lblOpeningBalance";
            lblOpeningBalance.Size = new Size(154, 25);
            lblOpeningBalance.TabIndex = 11;
            lblOpeningBalance.Text = "Opening Balance :";
            // 
            // nudOpeningBalance
            // 
            nudOpeningBalance.DecimalPlaces = 2;
            nudOpeningBalance.Font = new Font("Segoe UI", 9F);
            nudOpeningBalance.Location = new Point(564, 26);
            nudOpeningBalance.Margin = new Padding(4, 5, 4, 5);
            nudOpeningBalance.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudOpeningBalance.Name = "nudOpeningBalance";
            nudOpeningBalance.Size = new Size(200, 31);
            nudOpeningBalance.TabIndex = 13;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI", 9F);
            chkIsActive.Location = new Point(21, 70);
            chkIsActive.Margin = new Padding(4, 5, 4, 5);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(86, 29);
            chkIsActive.TabIndex = 14;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblRecordCount);
            pnlSearch.Location = new Point(17, 612);
            pnlSearch.Margin = new Padding(4, 5, 4, 5);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1057, 46);
            pnlSearch.TabIndex = 3;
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
            txtSearch.Size = new Size(570, 31);
            txtSearch.TabIndex = 21;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9F);
            lblRecordCount.Location = new Point(686, 13);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(109, 25);
            lblRecordCount.TabIndex = 2;
            lblRecordCount.Text = "Records : 25";
            // 
            // grpCustomerList
            // 
            grpCustomerList.Controls.Add(dgvCustomers);
            grpCustomerList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpCustomerList.Location = new Point(17, 668);
            grpCustomerList.Margin = new Padding(4, 5, 4, 5);
            grpCustomerList.Name = "grpCustomerList";
            grpCustomerList.Padding = new Padding(4, 5, 4, 5);
            grpCustomerList.Size = new Size(1057, 300);
            grpCustomerList.TabIndex = 4;
            grpCustomerList.TabStop = false;
            grpCustomerList.Text = "Customer List";
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { colCustomerCode, colCustomerName, colContactPerson, colMobile, colCity, colCreditLimit, colStatus, colCustomerId, colImagePath, colAddress, colGSTIN, colOpeningBalance });
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.Font = new Font("Segoe UI", 9F);
            dgvCustomers.Location = new Point(4, 31);
            dgvCustomers.Margin = new Padding(4, 5, 4, 5);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersWidth = 62;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(1049, 264);
            dgvCustomers.TabIndex = 22;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            dgvCustomers.CellDoubleClick += dgvCustomers_CellDoubleClick;
            // 
            // colCustomerCode
            // 
            colCustomerCode.HeaderText = "Customer Code";
            colCustomerCode.MinimumWidth = 8;
            colCustomerCode.Name = "colCustomerCode";
            colCustomerCode.ReadOnly = true;
            colCustomerCode.Width = 150;
            // 
            // colCustomerName
            // 
            colCustomerName.HeaderText = "Customer Name";
            colCustomerName.MinimumWidth = 8;
            colCustomerName.Name = "colCustomerName";
            colCustomerName.ReadOnly = true;
            colCustomerName.Width = 150;
            // 
            // colContactPerson
            // 
            colContactPerson.HeaderText = "Contact Person";
            colContactPerson.MinimumWidth = 8;
            colContactPerson.Name = "colContactPerson";
            colContactPerson.ReadOnly = true;
            colContactPerson.Width = 150;
            // 
            // colMobile
            // 
            colMobile.HeaderText = "Mobile";
            colMobile.MinimumWidth = 8;
            colMobile.Name = "colMobile";
            colMobile.ReadOnly = true;
            colMobile.Width = 150;
            // 
            // colCity
            // 
            colCity.HeaderText = "City";
            colCity.MinimumWidth = 8;
            colCity.Name = "colCity";
            colCity.ReadOnly = true;
            colCity.Width = 150;
            // 
            // colCreditLimit
            // 
            colCreditLimit.HeaderText = "Credit Limit";
            colCreditLimit.MinimumWidth = 8;
            colCreditLimit.Name = "colCreditLimit";
            colCreditLimit.ReadOnly = true;
            colCreditLimit.Width = 150;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 150;
            // 
            // colCustomerId
            // 
            colCustomerId.HeaderText = "CustomerId";
            colCustomerId.MinimumWidth = 8;
            colCustomerId.Name = "colCustomerId";
            colCustomerId.ReadOnly = true;
            colCustomerId.Visible = false;
            colCustomerId.Width = 150;
            // 
            // colImagePath
            // 
            colImagePath.HeaderText = "ImagePath";
            colImagePath.MinimumWidth = 8;
            colImagePath.Name = "colImagePath";
            colImagePath.ReadOnly = true;
            colImagePath.Visible = false;
            colImagePath.Width = 150;
            // 
            // colAddress
            // 
            colAddress.HeaderText = "Address";
            colAddress.MinimumWidth = 8;
            colAddress.Name = "colAddress";
            colAddress.ReadOnly = true;
            colAddress.Visible = false;
            colAddress.Width = 150;
            // 
            // colGSTIN
            // 
            colGSTIN.HeaderText = "GSTIN";
            colGSTIN.MinimumWidth = 8;
            colGSTIN.Name = "colGSTIN";
            colGSTIN.ReadOnly = true;
            colGSTIN.Visible = false;
            colGSTIN.Width = 150;
            // 
            // colOpeningBalance
            // 
            colOpeningBalance.HeaderText = "OpeningBalance";
            colOpeningBalance.MinimumWidth = 8;
            colOpeningBalance.Name = "colOpeningBalance";
            colOpeningBalance.ReadOnly = true;
            colOpeningBalance.Visible = false;
            colOpeningBalance.Width = 150;
            // 
            // pnlActionButtons
            // 
            pnlActionButtons.Controls.Add(btnNew);
            pnlActionButtons.Controls.Add(btnSave);
            pnlActionButtons.Controls.Add(btnUpdate);
            pnlActionButtons.Controls.Add(btnDelete);
            pnlActionButtons.Controls.Add(btnRefresh);
            pnlActionButtons.Controls.Add(btnClose);
            pnlActionButtons.Location = new Point(17, 973);
            pnlActionButtons.Margin = new Padding(4, 5, 4, 5);
            pnlActionButtons.Name = "pnlActionButtons";
            pnlActionButtons.Size = new Size(1057, 70);
            pnlActionButtons.TabIndex = 5;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(14, 13);
            btnNew.Margin = new Padding(4, 5, 4, 5);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(107, 50);
            btnNew.TabIndex = 16;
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
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(257, 13);
            btnUpdate.Margin = new Padding(4, 5, 4, 5);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(107, 50);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(379, 13);
            btnDelete.Margin = new Padding(4, 5, 4, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(107, 50);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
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
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1120, 1114);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "CustomerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Customer Master";
            WindowState = FormWindowState.Maximized;
            Load += CustomerForm_Load;
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            grpCustomerInfo.ResumeLayout(false);
            grpCustomerInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCustomer).EndInit();
            grpAddress.ResumeLayout(false);
            grpAddress.PerformLayout();
            grpFinancial.ResumeLayout(false);
            grpFinancial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCreditLimit).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOpeningBalance).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpCustomerList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            pnlActionButtons.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Button btnHeaderClose;
        private System.Windows.Forms.Panel pnlMainContainer;
        private System.Windows.Forms.GroupBox grpCustomerInfo;
        private System.Windows.Forms.Label lblCustomerCode;
        private System.Windows.Forms.TextBox txtCustomerCode;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblContactPerson;
        private System.Windows.Forms.TextBox txtContactPerson;
        private System.Windows.Forms.Label lblMobileNo;
        private System.Windows.Forms.TextBox txtMobileNo;
        private System.Windows.Forms.Label lblAlternateMobile;
        private System.Windows.Forms.TextBox txtAlternateMobile;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblGSTIN;
        private System.Windows.Forms.TextBox txtGSTIN;
        private System.Windows.Forms.PictureBox picCustomer;
        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.Button btnRemoveImage;
        private System.Windows.Forms.GroupBox grpAddress;
        private System.Windows.Forms.Label lblAddressLine1;
        private System.Windows.Forms.TextBox txtAddressLine1;
        private System.Windows.Forms.Label lblAddressLine2;
        private System.Windows.Forms.TextBox txtAddressLine2;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.TextBox txtState;
        private System.Windows.Forms.Label lblPostalCode;
        private System.Windows.Forms.TextBox txtPostalCode;
        private System.Windows.Forms.GroupBox grpFinancial;
        private System.Windows.Forms.Label lblCreditLimit;
        private System.Windows.Forms.NumericUpDown nudCreditLimit;
        private System.Windows.Forms.Label lblOpeningBalance;
        private System.Windows.Forms.NumericUpDown nudOpeningBalance;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.GroupBox grpCustomerList;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContactPerson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMobile;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreditLimit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImagePath;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGSTIN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOpeningBalance;
        private System.Windows.Forms.Panel pnlActionButtons;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
    }
}