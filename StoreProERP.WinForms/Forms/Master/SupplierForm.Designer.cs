namespace StoreProERP.Forms.Master
{
    partial class SupplierForm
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
            grpSupplierInfo = new GroupBox();
            lblSupplierCode = new Label();
            txtSupplierCode = new TextBox();
            lblContactPerson = new Label();
            txtContactPerson = new TextBox();
            lblSupplierName = new Label();
            txtSupplierName = new TextBox();
            lblMobileNo = new Label();
            txtMobileNo = new TextBox();
            lblAlternateMobile = new Label();
            txtAlternateMobile = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblTaxRegistrationNumber = new Label();
            txtTaxRegistrationNumber = new TextBox();
            lblIdentityNumber = new Label();
            txtIdentityNumber = new TextBox();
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
            lblOpeningBalance = new Label();
            nudOpeningBalance = new NumericUpDown();
            lblCreditLimit = new Label();
            nudCreditLimit = new NumericUpDown();
            grpBankDetails = new GroupBox();
            lblBankName = new Label();
            txtBankName = new TextBox();
            lblAccountNumber = new Label();
            txtAccountNumber = new TextBox();
            lblIFSC = new Label();
            txtIFSCCode = new TextBox();
            grpPhoto = new GroupBox();
            picSupplier = new PictureBox();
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
            grpSupplierList = new GroupBox();
            dgvSuppliers = new DataGridView();
            lblRecordCount = new Label();
            pnlTopHeader.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            grpSupplierInfo.SuspendLayout();
            grpAddress.SuspendLayout();
            grpFinancial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudOpeningBalance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCreditLimit).BeginInit();
            grpBankDetails.SuspendLayout();
            grpPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSupplier).BeginInit();
            pnlActionButtons.SuspendLayout();
            pnlSearch.SuspendLayout();
            grpSupplierList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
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
            pnlTopHeader.Size = new Size(1120, 38);
            pnlTopHeader.TabIndex = 100;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(14, 5);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(162, 28);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Supplier Master";
            // 
            // btnHeaderClose
            // 
            btnHeaderClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHeaderClose.FlatStyle = FlatStyle.Flat;
            btnHeaderClose.Location = new Point(1071, 3);
            btnHeaderClose.Margin = new Padding(4, 5, 4, 5);
            btnHeaderClose.Name = "btnHeaderClose";
            btnHeaderClose.Size = new Size(36, 33);
            btnHeaderClose.TabIndex = 1;
            btnHeaderClose.Text = "X";
            btnHeaderClose.UseVisualStyleBackColor = true;
            // 
            // pnlMainContainer
            // 
            pnlMainContainer.AutoScroll = true;
            pnlMainContainer.Controls.Add(grpSupplierInfo);
            pnlMainContainer.Controls.Add(grpAddress);
            pnlMainContainer.Controls.Add(grpFinancial);
            pnlMainContainer.Controls.Add(grpBankDetails);
            pnlMainContainer.Controls.Add(grpPhoto);
            pnlMainContainer.Controls.Add(chkIsActive);
            pnlMainContainer.Controls.Add(pnlActionButtons);
            pnlMainContainer.Controls.Add(pnlSearch);
            pnlMainContainer.Controls.Add(grpSupplierList);
            pnlMainContainer.Controls.Add(lblRecordCount);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 38);
            pnlMainContainer.Margin = new Padding(4, 5, 4, 5);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(21, 25, 21, 25);
            pnlMainContainer.Size = new Size(1120, 1129);
            pnlMainContainer.TabIndex = 101;
            // 
            // grpSupplierInfo
            // 
            grpSupplierInfo.Controls.Add(lblSupplierCode);
            grpSupplierInfo.Controls.Add(txtSupplierCode);
            grpSupplierInfo.Controls.Add(lblContactPerson);
            grpSupplierInfo.Controls.Add(txtContactPerson);
            grpSupplierInfo.Controls.Add(lblSupplierName);
            grpSupplierInfo.Controls.Add(txtSupplierName);
            grpSupplierInfo.Controls.Add(lblMobileNo);
            grpSupplierInfo.Controls.Add(txtMobileNo);
            grpSupplierInfo.Controls.Add(lblAlternateMobile);
            grpSupplierInfo.Controls.Add(txtAlternateMobile);
            grpSupplierInfo.Controls.Add(lblEmail);
            grpSupplierInfo.Controls.Add(txtEmail);
            grpSupplierInfo.Controls.Add(lblTaxRegistrationNumber);
            grpSupplierInfo.Controls.Add(txtTaxRegistrationNumber);
            grpSupplierInfo.Controls.Add(lblIdentityNumber);
            grpSupplierInfo.Controls.Add(txtIdentityNumber);
            grpSupplierInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpSupplierInfo.Location = new Point(21, 17);
            grpSupplierInfo.Margin = new Padding(4, 5, 4, 5);
            grpSupplierInfo.Name = "grpSupplierInfo";
            grpSupplierInfo.Padding = new Padding(4, 5, 4, 5);
            grpSupplierInfo.Size = new Size(1057, 187);
            grpSupplierInfo.TabIndex = 0;
            grpSupplierInfo.TabStop = false;
            grpSupplierInfo.Text = "Supplier Information";
            // 
            // lblSupplierCode
            // 
            lblSupplierCode.AutoSize = true;
            lblSupplierCode.Font = new Font("Segoe UI", 9F);
            lblSupplierCode.Location = new Point(21, 36);
            lblSupplierCode.Margin = new Padding(4, 0, 4, 0);
            lblSupplierCode.Name = "lblSupplierCode";
            lblSupplierCode.Size = new Size(133, 25);
            lblSupplierCode.TabIndex = 10;
            lblSupplierCode.Text = "Supplier Code :";
            // 
            // txtSupplierCode
            // 
            txtSupplierCode.Font = new Font("Segoe UI", 9F);
            txtSupplierCode.Location = new Point(171, 31);
            txtSupplierCode.Margin = new Padding(4, 5, 4, 5);
            txtSupplierCode.Name = "txtSupplierCode";
            txtSupplierCode.Size = new Size(227, 31);
            txtSupplierCode.TabIndex = 0;
            txtSupplierCode.Text = "SUP000001";
            // 
            // lblContactPerson
            // 
            lblContactPerson.AutoSize = true;
            lblContactPerson.Font = new Font("Segoe UI", 9F);
            lblContactPerson.Location = new Point(443, 36);
            lblContactPerson.Margin = new Padding(4, 0, 4, 0);
            lblContactPerson.Name = "lblContactPerson";
            lblContactPerson.Size = new Size(140, 25);
            lblContactPerson.TabIndex = 11;
            lblContactPerson.Text = "Contact Person :";
            // 
            // txtContactPerson
            // 
            txtContactPerson.Font = new Font("Segoe UI", 9F);
            txtContactPerson.Location = new Point(593, 31);
            txtContactPerson.Margin = new Padding(4, 5, 4, 5);
            txtContactPerson.Name = "txtContactPerson";
            txtContactPerson.Size = new Size(255, 31);
            txtContactPerson.TabIndex = 1;
            // 
            // lblSupplierName
            // 
            lblSupplierName.AutoSize = true;
            lblSupplierName.Font = new Font("Segoe UI", 9F);
            lblSupplierName.Location = new Point(21, 74);
            lblSupplierName.Margin = new Padding(4, 0, 4, 0);
            lblSupplierName.Name = "lblSupplierName";
            lblSupplierName.Size = new Size(138, 25);
            lblSupplierName.TabIndex = 12;
            lblSupplierName.Text = "Supplier Name :";
            // 
            // txtSupplierName
            // 
            txtSupplierName.Font = new Font("Segoe UI", 9F);
            txtSupplierName.Location = new Point(171, 69);
            txtSupplierName.Margin = new Padding(4, 5, 4, 5);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(677, 31);
            txtSupplierName.TabIndex = 2;
            // 
            // lblMobileNo
            // 
            lblMobileNo.AutoSize = true;
            lblMobileNo.Font = new Font("Segoe UI", 9F);
            lblMobileNo.Location = new Point(21, 111);
            lblMobileNo.Margin = new Padding(4, 0, 4, 0);
            lblMobileNo.Name = "lblMobileNo";
            lblMobileNo.Size = new Size(105, 25);
            lblMobileNo.TabIndex = 13;
            lblMobileNo.Text = "Mobile No :";
            // 
            // txtMobileNo
            // 
            txtMobileNo.Font = new Font("Segoe UI", 9F);
            txtMobileNo.Location = new Point(171, 106);
            txtMobileNo.Margin = new Padding(4, 5, 4, 5);
            txtMobileNo.Name = "txtMobileNo";
            txtMobileNo.Size = new Size(185, 31);
            txtMobileNo.TabIndex = 3;
            // 
            // lblAlternateMobile
            // 
            lblAlternateMobile.AutoSize = true;
            lblAlternateMobile.Font = new Font("Segoe UI", 9F);
            lblAlternateMobile.Location = new Point(371, 111);
            lblAlternateMobile.Margin = new Padding(4, 0, 4, 0);
            lblAlternateMobile.Name = "lblAlternateMobile";
            lblAlternateMobile.Size = new Size(92, 25);
            lblAlternateMobile.TabIndex = 14;
            lblAlternateMobile.Text = "Alternate :";
            // 
            // txtAlternateMobile
            // 
            txtAlternateMobile.Font = new Font("Segoe UI", 9F);
            txtAlternateMobile.Location = new Point(471, 108);
            txtAlternateMobile.Margin = new Padding(4, 5, 4, 5);
            txtAlternateMobile.Name = "txtAlternateMobile";
            txtAlternateMobile.Size = new Size(192, 31);
            txtAlternateMobile.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.Location = new Point(708, 112);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(63, 25);
            lblEmail.TabIndex = 15;
            lblEmail.Text = "Email :";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(779, 106);
            txtEmail.Margin = new Padding(4, 5, 4, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(264, 31);
            txtEmail.TabIndex = 5;
            // 
            // lblTaxRegistrationNumber
            // 
            lblTaxRegistrationNumber.AutoSize = true;
            lblTaxRegistrationNumber.Font = new Font("Segoe UI", 9F);
            lblTaxRegistrationNumber.Location = new Point(20, 148);
            lblTaxRegistrationNumber.Margin = new Padding(4, 0, 4, 0);
            lblTaxRegistrationNumber.Name = "lblTaxRegistrationNumber";
            lblTaxRegistrationNumber.Size = new Size(214, 25);
            lblTaxRegistrationNumber.TabIndex = 16;
            lblTaxRegistrationNumber.Text = "Tax Registration Number :";
            // 
            // txtTaxRegistrationNumber
            // 
            txtTaxRegistrationNumber.Font = new Font("Segoe UI", 9F);
            txtTaxRegistrationNumber.Location = new Point(249, 148);
            txtTaxRegistrationNumber.Margin = new Padding(4, 5, 4, 5);
            txtTaxRegistrationNumber.Name = "txtTaxRegistrationNumber";
            txtTaxRegistrationNumber.Size = new Size(334, 31);
            txtTaxRegistrationNumber.TabIndex = 6;
            // 
            // lblIdentityNumber
            // 
            lblIdentityNumber.AutoSize = true;
            lblIdentityNumber.Font = new Font("Segoe UI", 9F);
            lblIdentityNumber.Location = new Point(613, 151);
            lblIdentityNumber.Margin = new Padding(4, 0, 4, 0);
            lblIdentityNumber.Name = "lblIdentityNumber";
            lblIdentityNumber.Size = new Size(151, 25);
            lblIdentityNumber.TabIndex = 17;
            lblIdentityNumber.Text = "Identity Number :";
            // 
            // txtIdentityNumber
            // 
            txtIdentityNumber.Font = new Font("Segoe UI", 9F);
            txtIdentityNumber.Location = new Point(779, 148);
            txtIdentityNumber.Margin = new Padding(4, 5, 4, 5);
            txtIdentityNumber.Name = "txtIdentityNumber";
            txtIdentityNumber.Size = new Size(264, 31);
            txtIdentityNumber.TabIndex = 7;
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
            grpAddress.Location = new Point(21, 215);
            grpAddress.Margin = new Padding(4, 5, 4, 5);
            grpAddress.Name = "grpAddress";
            grpAddress.Padding = new Padding(4, 5, 4, 5);
            grpAddress.Size = new Size(1057, 141);
            grpAddress.TabIndex = 1;
            grpAddress.TabStop = false;
            grpAddress.Text = "Address";
            // 
            // lblAddressLine1
            // 
            lblAddressLine1.AutoSize = true;
            lblAddressLine1.Font = new Font("Segoe UI", 9F);
            lblAddressLine1.Location = new Point(20, 24);
            lblAddressLine1.Margin = new Padding(4, 0, 4, 0);
            lblAddressLine1.Name = "lblAddressLine1";
            lblAddressLine1.Size = new Size(137, 25);
            lblAddressLine1.TabIndex = 10;
            lblAddressLine1.Text = "Address Line 1 :";
            // 
            // txtAddressLine1
            // 
            txtAddressLine1.Font = new Font("Segoe UI", 9F);
            txtAddressLine1.Location = new Point(170, 19);
            txtAddressLine1.Margin = new Padding(4, 5, 4, 5);
            txtAddressLine1.Name = "txtAddressLine1";
            txtAddressLine1.Size = new Size(677, 31);
            txtAddressLine1.TabIndex = 8;
            // 
            // lblAddressLine2
            // 
            lblAddressLine2.AutoSize = true;
            lblAddressLine2.Font = new Font("Segoe UI", 9F);
            lblAddressLine2.Location = new Point(20, 61);
            lblAddressLine2.Margin = new Padding(4, 0, 4, 0);
            lblAddressLine2.Name = "lblAddressLine2";
            lblAddressLine2.Size = new Size(137, 25);
            lblAddressLine2.TabIndex = 11;
            lblAddressLine2.Text = "Address Line 2 :";
            // 
            // txtAddressLine2
            // 
            txtAddressLine2.Font = new Font("Segoe UI", 9F);
            txtAddressLine2.Location = new Point(170, 56);
            txtAddressLine2.Margin = new Padding(4, 5, 4, 5);
            txtAddressLine2.Name = "txtAddressLine2";
            txtAddressLine2.Size = new Size(677, 31);
            txtAddressLine2.TabIndex = 9;
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Font = new Font("Segoe UI", 9F);
            lblCity.Location = new Point(16, 99);
            lblCity.Margin = new Padding(4, 0, 4, 0);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(51, 25);
            lblCity.TabIndex = 12;
            lblCity.Text = "City :";
            // 
            // txtCity
            // 
            txtCity.Font = new Font("Segoe UI", 9F);
            txtCity.Location = new Point(166, 94);
            txtCity.Margin = new Padding(4, 5, 4, 5);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(198, 31);
            txtCity.TabIndex = 10;
            // 
            // lblState
            // 
            lblState.AutoSize = true;
            lblState.Font = new Font("Segoe UI", 9F);
            lblState.Location = new Point(388, 99);
            lblState.Margin = new Padding(4, 0, 4, 0);
            lblState.Name = "lblState";
            lblState.Size = new Size(60, 25);
            lblState.TabIndex = 13;
            lblState.Text = "State :";
            // 
            // txtState
            // 
            txtState.Font = new Font("Segoe UI", 9F);
            txtState.Location = new Point(459, 94);
            txtState.Margin = new Padding(4, 5, 4, 5);
            txtState.Name = "txtState";
            txtState.Size = new Size(198, 31);
            txtState.TabIndex = 11;
            // 
            // lblPostalCode
            // 
            lblPostalCode.AutoSize = true;
            lblPostalCode.Font = new Font("Segoe UI", 9F);
            lblPostalCode.Location = new Point(681, 99);
            lblPostalCode.Margin = new Padding(4, 0, 4, 0);
            lblPostalCode.Name = "lblPostalCode";
            lblPostalCode.Size = new Size(115, 25);
            lblPostalCode.TabIndex = 14;
            lblPostalCode.Text = "Postal Code :";
            // 
            // txtPostalCode
            // 
            txtPostalCode.Font = new Font("Segoe UI", 9F);
            txtPostalCode.Location = new Point(795, 94);
            txtPostalCode.Margin = new Padding(4, 5, 4, 5);
            txtPostalCode.Name = "txtPostalCode";
            txtPostalCode.Size = new Size(141, 31);
            txtPostalCode.TabIndex = 12;
            // 
            // grpFinancial
            // 
            grpFinancial.Controls.Add(lblOpeningBalance);
            grpFinancial.Controls.Add(nudOpeningBalance);
            grpFinancial.Controls.Add(lblCreditLimit);
            grpFinancial.Controls.Add(nudCreditLimit);
            grpFinancial.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpFinancial.Location = new Point(14, 366);
            grpFinancial.Margin = new Padding(4, 5, 4, 5);
            grpFinancial.Name = "grpFinancial";
            grpFinancial.Padding = new Padding(4, 5, 4, 5);
            grpFinancial.Size = new Size(391, 107);
            grpFinancial.TabIndex = 2;
            grpFinancial.TabStop = false;
            grpFinancial.Text = "Financial";
            // 
            // lblOpeningBalance
            // 
            lblOpeningBalance.AutoSize = true;
            lblOpeningBalance.Font = new Font("Segoe UI", 9F);
            lblOpeningBalance.Location = new Point(15, 29);
            lblOpeningBalance.Margin = new Padding(4, 0, 4, 0);
            lblOpeningBalance.Name = "lblOpeningBalance";
            lblOpeningBalance.Size = new Size(154, 25);
            lblOpeningBalance.TabIndex = 10;
            lblOpeningBalance.Text = "Opening Balance :";
            // 
            // nudOpeningBalance
            // 
            nudOpeningBalance.DecimalPlaces = 2;
            nudOpeningBalance.Font = new Font("Segoe UI", 9F);
            nudOpeningBalance.Location = new Point(171, 24);
            nudOpeningBalance.Margin = new Padding(4, 5, 4, 5);
            nudOpeningBalance.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudOpeningBalance.Name = "nudOpeningBalance";
            nudOpeningBalance.Size = new Size(200, 31);
            nudOpeningBalance.TabIndex = 13;
            // 
            // lblCreditLimit
            // 
            lblCreditLimit.AutoSize = true;
            lblCreditLimit.Font = new Font("Segoe UI", 9F);
            lblCreditLimit.Location = new Point(15, 70);
            lblCreditLimit.Margin = new Padding(4, 0, 4, 0);
            lblCreditLimit.Name = "lblCreditLimit";
            lblCreditLimit.Size = new Size(111, 25);
            lblCreditLimit.TabIndex = 11;
            lblCreditLimit.Text = "Credit Limit :";
            // 
            // nudCreditLimit
            // 
            nudCreditLimit.DecimalPlaces = 2;
            nudCreditLimit.Font = new Font("Segoe UI", 9F);
            nudCreditLimit.Location = new Point(171, 65);
            nudCreditLimit.Margin = new Padding(4, 5, 4, 5);
            nudCreditLimit.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            nudCreditLimit.Name = "nudCreditLimit";
            nudCreditLimit.Size = new Size(200, 31);
            nudCreditLimit.TabIndex = 14;
            // 
            // grpBankDetails
            // 
            grpBankDetails.Controls.Add(lblBankName);
            grpBankDetails.Controls.Add(txtBankName);
            grpBankDetails.Controls.Add(lblAccountNumber);
            grpBankDetails.Controls.Add(txtAccountNumber);
            grpBankDetails.Controls.Add(lblIFSC);
            grpBankDetails.Controls.Add(txtIFSCCode);
            grpBankDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBankDetails.Location = new Point(14, 481);
            grpBankDetails.Margin = new Padding(4, 5, 4, 5);
            grpBankDetails.Name = "grpBankDetails";
            grpBankDetails.Padding = new Padding(4, 5, 4, 5);
            grpBankDetails.Size = new Size(519, 146);
            grpBankDetails.TabIndex = 3;
            grpBankDetails.TabStop = false;
            grpBankDetails.Text = "Bank Details";
            // 
            // lblBankName
            // 
            lblBankName.AutoSize = true;
            lblBankName.Font = new Font("Segoe UI", 9F);
            lblBankName.Location = new Point(21, 32);
            lblBankName.Margin = new Padding(4, 0, 4, 0);
            lblBankName.Name = "lblBankName";
            lblBankName.Size = new Size(111, 25);
            lblBankName.TabIndex = 10;
            lblBankName.Text = "Bank Name :";
            // 
            // txtBankName
            // 
            txtBankName.Font = new Font("Segoe UI", 9F);
            txtBankName.Location = new Point(185, 29);
            txtBankName.Margin = new Padding(4, 5, 4, 5);
            txtBankName.Name = "txtBankName";
            txtBankName.Size = new Size(313, 31);
            txtBankName.TabIndex = 15;
            // 
            // lblAccountNumber
            // 
            lblAccountNumber.AutoSize = true;
            lblAccountNumber.Font = new Font("Segoe UI", 9F);
            lblAccountNumber.Location = new Point(21, 71);
            lblAccountNumber.Margin = new Padding(4, 0, 4, 0);
            lblAccountNumber.Name = "lblAccountNumber";
            lblAccountNumber.Size = new Size(156, 25);
            lblAccountNumber.TabIndex = 11;
            lblAccountNumber.Text = "Account Number :";
            // 
            // txtAccountNumber
            // 
            txtAccountNumber.Font = new Font("Segoe UI", 9F);
            txtAccountNumber.Location = new Point(185, 66);
            txtAccountNumber.Margin = new Padding(4, 5, 4, 5);
            txtAccountNumber.Name = "txtAccountNumber";
            txtAccountNumber.Size = new Size(313, 31);
            txtAccountNumber.TabIndex = 16;
            // 
            // lblIFSC
            // 
            lblIFSC.AutoSize = true;
            lblIFSC.Font = new Font("Segoe UI", 9F);
            lblIFSC.Location = new Point(28, 112);
            lblIFSC.Margin = new Padding(4, 0, 4, 0);
            lblIFSC.Name = "lblIFSC";
            lblIFSC.Size = new Size(56, 25);
            lblIFSC.TabIndex = 12;
            lblIFSC.Text = "IFSC :";
            // 
            // txtIFSCCode
            // 
            txtIFSCCode.Font = new Font("Segoe UI", 9F);
            txtIFSCCode.Location = new Point(185, 107);
            txtIFSCCode.Margin = new Padding(4, 5, 4, 5);
            txtIFSCCode.Name = "txtIFSCCode";
            txtIFSCCode.Size = new Size(213, 31);
            txtIFSCCode.TabIndex = 17;
            // 
            // grpPhoto
            // 
            grpPhoto.Controls.Add(picSupplier);
            grpPhoto.Controls.Add(btnBrowseImage);
            grpPhoto.Controls.Add(btnRemoveImage);
            grpPhoto.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpPhoto.Location = new Point(694, 368);
            grpPhoto.Margin = new Padding(4, 5, 4, 5);
            grpPhoto.Name = "grpPhoto";
            grpPhoto.Padding = new Padding(4, 5, 4, 5);
            grpPhoto.Size = new Size(384, 259);
            grpPhoto.TabIndex = 4;
            grpPhoto.TabStop = false;
            grpPhoto.Text = "Photo";
            // 
            // picSupplier
            // 
            picSupplier.BorderStyle = BorderStyle.FixedSingle;
            picSupplier.Location = new Point(16, 36);
            picSupplier.Margin = new Padding(4, 5, 4, 5);
            picSupplier.Name = "picSupplier";
            picSupplier.Size = new Size(187, 174);
            picSupplier.SizeMode = PictureBoxSizeMode.Zoom;
            picSupplier.TabIndex = 0;
            picSupplier.TabStop = false;
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.Font = new Font("Segoe UI", 8.5F);
            btnBrowseImage.Location = new Point(211, 39);
            btnBrowseImage.Margin = new Padding(4, 5, 4, 5);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(93, 42);
            btnBrowseImage.TabIndex = 18;
            btnBrowseImage.Text = "Browse";
            btnBrowseImage.UseVisualStyleBackColor = true;
            btnBrowseImage.Click += btnBrowseImage_Click;
            // 
            // btnRemoveImage
            // 
            btnRemoveImage.Font = new Font("Segoe UI", 8.5F);
            btnRemoveImage.Location = new Point(211, 91);
            btnRemoveImage.Margin = new Padding(4, 5, 4, 5);
            btnRemoveImage.Name = "btnRemoveImage";
            btnRemoveImage.Size = new Size(93, 42);
            btnRemoveImage.TabIndex = 19;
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
            chkIsActive.Location = new Point(12, 638);
            chkIsActive.Margin = new Padding(4, 5, 4, 5);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(86, 29);
            chkIsActive.TabIndex = 20;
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
            pnlActionButtons.Location = new Point(13, 677);
            pnlActionButtons.Margin = new Padding(4, 5, 4, 5);
            pnlActionButtons.Name = "pnlActionButtons";
            pnlActionButtons.Size = new Size(1057, 56);
            pnlActionButtons.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(14, 10);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 38);
            btnSave.TabIndex = 21;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(136, 10);
            btnUpdate.Margin = new Padding(4, 5, 4, 5);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(107, 38);
            btnUpdate.TabIndex = 22;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(257, 10);
            btnDelete.Margin = new Padding(4, 5, 4, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(107, 38);
            btnDelete.TabIndex = 23;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(379, 10);
            btnNew.Margin = new Padding(4, 5, 4, 5);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(107, 38);
            btnNew.TabIndex = 24;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(500, 10);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(107, 38);
            btnRefresh.TabIndex = 25;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(621, 10);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(107, 38);
            btnClose.TabIndex = 26;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Location = new Point(11, 744);
            pnlSearch.Margin = new Padding(4, 5, 4, 5);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1057, 44);
            pnlSearch.TabIndex = 6;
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
            txtSearch.TabIndex = 27;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.Enter += txtSearch_Enter;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // grpSupplierList
            // 
            grpSupplierList.Controls.Add(dgvSuppliers);
            grpSupplierList.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpSupplierList.Location = new Point(11, 792);
            grpSupplierList.Margin = new Padding(4, 5, 4, 5);
            grpSupplierList.Name = "grpSupplierList";
            grpSupplierList.Padding = new Padding(4, 5, 4, 5);
            grpSupplierList.Size = new Size(1057, 267);
            grpSupplierList.TabIndex = 7;
            grpSupplierList.TabStop = false;
            grpSupplierList.Text = "Supplier List";
            // 
            // dgvSuppliers
            // 
            dgvSuppliers.AllowUserToAddRows = false;
            dgvSuppliers.BackgroundColor = Color.White;
            dgvSuppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSuppliers.Dock = DockStyle.Fill;
            dgvSuppliers.Font = new Font("Segoe UI", 9F);
            dgvSuppliers.Location = new Point(4, 31);
            dgvSuppliers.Margin = new Padding(4, 5, 4, 5);
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.ReadOnly = true;
            dgvSuppliers.RowHeadersWidth = 62;
            dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuppliers.Size = new Size(1049, 231);
            dgvSuppliers.TabIndex = 28;
            dgvSuppliers.CellClick += dgvSuppliers_CellClick;
            dgvSuppliers.CellDoubleClick += dgvSuppliers_CellDoubleClick;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Font = new Font("Segoe UI", 9F);
            lblRecordCount.Location = new Point(13, 1064);
            lblRecordCount.Margin = new Padding(4, 0, 4, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(99, 25);
            lblRecordCount.TabIndex = 8;
            lblRecordCount.Text = "Records : 0";
            // 
            // SupplierForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1120, 1167);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlTopHeader);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            Name = "SupplierForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Supplier Master";
            WindowState = FormWindowState.Maximized;
            Load += SupplierForm_Load;
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlMainContainer.ResumeLayout(false);
            pnlMainContainer.PerformLayout();
            grpSupplierInfo.ResumeLayout(false);
            grpSupplierInfo.PerformLayout();
            grpAddress.ResumeLayout(false);
            grpAddress.PerformLayout();
            grpFinancial.ResumeLayout(false);
            grpFinancial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudOpeningBalance).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCreditLimit).EndInit();
            grpBankDetails.ResumeLayout(false);
            grpBankDetails.PerformLayout();
            grpPhoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picSupplier).EndInit();
            pnlActionButtons.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpSupplierList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Button btnHeaderClose;
        private System.Windows.Forms.Panel pnlMainContainer;
        private System.Windows.Forms.GroupBox grpSupplierInfo;
        private System.Windows.Forms.Label lblSupplierCode;
        private System.Windows.Forms.TextBox txtSupplierCode;
        private System.Windows.Forms.Label lblContactPerson;
        private System.Windows.Forms.TextBox txtContactPerson;
        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.Label lblMobileNo;
        private System.Windows.Forms.TextBox txtMobileNo;
        private System.Windows.Forms.Label lblAlternateMobile;
        private System.Windows.Forms.TextBox txtAlternateMobile;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTaxRegistrationNumber;
        private System.Windows.Forms.TextBox txtTaxRegistrationNumber;
        private System.Windows.Forms.Label lblIdentityNumber;
        private System.Windows.Forms.TextBox txtIdentityNumber;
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
        private System.Windows.Forms.Label lblOpeningBalance;
        private System.Windows.Forms.NumericUpDown nudOpeningBalance;
        private System.Windows.Forms.Label lblCreditLimit;
        private System.Windows.Forms.NumericUpDown nudCreditLimit;
        private System.Windows.Forms.GroupBox grpBankDetails;
        private System.Windows.Forms.Label lblBankName;
        private System.Windows.Forms.TextBox txtBankName;
        private System.Windows.Forms.Label lblAccountNumber;
        private System.Windows.Forms.TextBox txtAccountNumber;
        private System.Windows.Forms.Label lblIFSC;
        private System.Windows.Forms.TextBox txtIFSCCode;
        private System.Windows.Forms.GroupBox grpPhoto;
        private System.Windows.Forms.PictureBox picSupplier;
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
        private System.Windows.Forms.GroupBox grpSupplierList;
        private System.Windows.Forms.DataGridView dgvSuppliers;
        private System.Windows.Forms.Label lblRecordCount;
    }



}