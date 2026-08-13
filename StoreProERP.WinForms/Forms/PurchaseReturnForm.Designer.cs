namespace StoreProERP.Forms
{
    partial class PurchaseReturnForm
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
            grpPurchaseInfo = new GroupBox();
            labelReturnNo = new Label();
            lblReturnNo = new Label();
            labelPurchaseNo = new Label();
            lblPurchaseNo = new Label();
            labelSupplier = new Label();
            lblSupplier = new Label();
            labelReturnDate = new Label();
            lblReturnDate = new Label();
            grpReturnItems = new GroupBox();
            dgvReturnDetails = new DataGridView();
            labelRemarks = new Label();
            txtRemarks = new TextBox();
            lblTotalAmount = new Label();
            btnSave = new Button();
            btnClose = new Button();
            grpPurchaseInfo.SuspendLayout();
            grpReturnItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReturnDetails).BeginInit();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Anchor = AnchorStyles.Top;
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(557, 20);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(240, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "PURCHASE RETURN";
            // 
            // pnlHeaderSeparator
            // 
            pnlHeaderSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeaderSeparator.BackColor = Color.LightGray;
            pnlHeaderSeparator.Location = new Point(29, 67);
            pnlHeaderSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlHeaderSeparator.Name = "pnlHeaderSeparator";
            pnlHeaderSeparator.Size = new Size(1269, 2);
            pnlHeaderSeparator.TabIndex = 1;
            // 
            // grpPurchaseInfo
            // 
            grpPurchaseInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpPurchaseInfo.Controls.Add(labelReturnNo);
            grpPurchaseInfo.Controls.Add(lblReturnNo);
            grpPurchaseInfo.Controls.Add(labelPurchaseNo);
            grpPurchaseInfo.Controls.Add(lblPurchaseNo);
            grpPurchaseInfo.Controls.Add(labelSupplier);
            grpPurchaseInfo.Controls.Add(lblSupplier);
            grpPurchaseInfo.Controls.Add(labelReturnDate);
            grpPurchaseInfo.Controls.Add(lblReturnDate);
            grpPurchaseInfo.Font = new Font("Segoe UI", 9F);
            grpPurchaseInfo.Location = new Point(29, 83);
            grpPurchaseInfo.Margin = new Padding(4, 5, 4, 5);
            grpPurchaseInfo.Name = "grpPurchaseInfo";
            grpPurchaseInfo.Padding = new Padding(4, 5, 4, 5);
            grpPurchaseInfo.Size = new Size(1001, 150);
            grpPurchaseInfo.TabIndex = 2;
            grpPurchaseInfo.TabStop = false;
            grpPurchaseInfo.Text = "Purchase Information";
            // 
            // labelReturnNo
            // 
            labelReturnNo.AutoSize = true;
            labelReturnNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelReturnNo.Location = new Point(43, 47);
            labelReturnNo.Margin = new Padding(4, 0, 4, 0);
            labelReturnNo.Name = "labelReturnNo";
            labelReturnNo.Size = new Size(105, 25);
            labelReturnNo.TabIndex = 0;
            labelReturnNo.Text = "Return No:";
            // 
            // lblReturnNo
            // 
            lblReturnNo.AutoSize = true;
            lblReturnNo.Location = new Point(171, 47);
            lblReturnNo.Margin = new Padding(4, 0, 4, 0);
            lblReturnNo.Name = "lblReturnNo";
            lblReturnNo.Size = new Size(100, 25);
            lblReturnNo.TabIndex = 1;
            lblReturnNo.Text = "PR-000001";
            // 
            // labelPurchaseNo
            // 
            labelPurchaseNo.AutoSize = true;
            labelPurchaseNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelPurchaseNo.Location = new Point(714, 47);
            labelPurchaseNo.Margin = new Padding(4, 0, 4, 0);
            labelPurchaseNo.Name = "labelPurchaseNo";
            labelPurchaseNo.Size = new Size(124, 25);
            labelPurchaseNo.TabIndex = 2;
            labelPurchaseNo.Text = "Purchase No:";
            // 
            // lblPurchaseNo
            // 
            lblPurchaseNo.AutoSize = true;
            lblPurchaseNo.Location = new Point(857, 47);
            lblPurchaseNo.Margin = new Padding(4, 0, 4, 0);
            lblPurchaseNo.Name = "lblPurchaseNo";
            lblPurchaseNo.Size = new Size(112, 25);
            lblPurchaseNo.TabIndex = 3;
            lblPurchaseNo.Text = "PUR-000001";
            // 
            // labelSupplier
            // 
            labelSupplier.AutoSize = true;
            labelSupplier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelSupplier.Location = new Point(43, 97);
            labelSupplier.Margin = new Padding(4, 0, 4, 0);
            labelSupplier.Name = "labelSupplier";
            labelSupplier.Size = new Size(88, 25);
            labelSupplier.TabIndex = 4;
            labelSupplier.Text = "Supplier:";
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(171, 97);
            lblSupplier.Margin = new Padding(4, 0, 4, 0);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(123, 25);
            lblSupplier.TabIndex = 5;
            lblSupplier.Text = "ABC Suppliers";
            // 
            // labelReturnDate
            // 
            labelReturnDate.AutoSize = true;
            labelReturnDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelReturnDate.Location = new Point(714, 97);
            labelReturnDate.Margin = new Padding(4, 0, 4, 0);
            labelReturnDate.Name = "labelReturnDate";
            labelReturnDate.Size = new Size(120, 25);
            labelReturnDate.TabIndex = 6;
            labelReturnDate.Text = "Return Date:";
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Location = new Point(857, 97);
            lblReturnDate.Margin = new Padding(4, 0, 4, 0);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(106, 25);
            lblReturnDate.TabIndex = 7;
            lblReturnDate.Text = "03-08-2026";
            // 
            // grpReturnItems
            // 
            grpReturnItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpReturnItems.Controls.Add(dgvReturnDetails);
            grpReturnItems.Font = new Font("Segoe UI", 9F);
            grpReturnItems.Location = new Point(29, 250);
            grpReturnItems.Margin = new Padding(4, 5, 4, 5);
            grpReturnItems.Name = "grpReturnItems";
            grpReturnItems.Padding = new Padding(4, 5, 4, 5);
            grpReturnItems.Size = new Size(1269, 450);
            grpReturnItems.TabIndex = 3;
            grpReturnItems.TabStop = false;
            grpReturnItems.Text = "Return Items";
            // 
            // dgvReturnDetails
            // 
            dgvReturnDetails.AllowUserToAddRows = false;
            dgvReturnDetails.AllowUserToDeleteRows = false;
            dgvReturnDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            dgvReturnDetails.Location = new Point(21, 42);
            dgvReturnDetails.Margin = new Padding(4, 5, 4, 5);
            dgvReturnDetails.MultiSelect = false;
            dgvReturnDetails.Name = "dgvReturnDetails";
            dgvReturnDetails.RowHeadersVisible = false;
            dgvReturnDetails.RowHeadersWidth = 62;
            dgvReturnDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReturnDetails.Size = new Size(1226, 383);
            dgvReturnDetails.TabIndex = 0;
            dgvReturnDetails.CellValueChanged += dgvReturnDetails_CellValueChanged;
            // 
            // labelRemarks
            // 
            labelRemarks.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelRemarks.AutoSize = true;
            labelRemarks.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelRemarks.Location = new Point(29, 725);
            labelRemarks.Margin = new Padding(4, 0, 4, 0);
            labelRemarks.Name = "labelRemarks";
            labelRemarks.Size = new Size(90, 25);
            labelRemarks.TabIndex = 4;
            labelRemarks.Text = "Remarks:";
            // 
            // txtRemarks
            // 
            txtRemarks.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtRemarks.Location = new Point(29, 758);
            txtRemarks.Margin = new Padding(4, 5, 4, 5);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.Size = new Size(927, 97);
            txtRemarks.TabIndex = 5;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalAmount.Location = new Point(1001, 789);
            lblTotalAmount.Margin = new Padding(4, 0, 4, 0);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(275, 32);
            lblTotalAmount.TabIndex = 6;
            lblTotalAmount.Text = "Total Amount: ₹450.00";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Font = new Font("Segoe UI", 9F);
            btnSave.Location = new Point(827, 967);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(143, 58);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.Location = new Point(1004, 967);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(143, 58);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // PurchaseReturnForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(1326, 1083);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(lblTotalAmount);
            Controls.Add(txtRemarks);
            Controls.Add(labelRemarks);
            Controls.Add(grpReturnItems);
            Controls.Add(grpPurchaseInfo);
            Controls.Add(pnlHeaderSeparator);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1348, 879);
            Name = "PurchaseReturnForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Purchase Return";
            Load += PurchaseReturnForm_Load;
            grpPurchaseInfo.ResumeLayout(false);
            grpPurchaseInfo.PerformLayout();
            grpReturnItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReturnDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlHeaderSeparator;
        private System.Windows.Forms.GroupBox grpPurchaseInfo;
        private System.Windows.Forms.Label labelReturnNo;
        private System.Windows.Forms.Label lblReturnNo;
        private System.Windows.Forms.Label labelPurchaseNo;
        private System.Windows.Forms.Label lblPurchaseNo;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label labelReturnDate;
        private System.Windows.Forms.Label lblReturnDate;
        private System.Windows.Forms.GroupBox grpReturnItems;
        private System.Windows.Forms.DataGridView dgvReturnDetails;
        private System.Windows.Forms.Label labelRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}