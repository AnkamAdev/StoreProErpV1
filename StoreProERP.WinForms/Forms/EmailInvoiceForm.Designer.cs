namespace StoreProERP.Forms
{
    partial class EmailInvoiceForm
    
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
            lblHeaderTitle = new Label();
            pnlHeaderSeparator = new Panel();
            lblTo = new Label();
            txtTo = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblMessage = new Label();
            txtMessage = new TextBox();
            lblAttachmentLabel = new Label();
            pnlFooterSeparator = new Panel();
            btnSend = new Button();
            btnCancel = new Button();
            lstAttachments = new ListBox();
            btnBrowseAttachments = new Button();
            btnRemoveAttachment = new Button();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Anchor = AnchorStyles.Top;
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeaderTitle.Location = new Point(329, 25);
            lblHeaderTitle.Margin = new Padding(4, 0, 4, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(191, 32);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "EMAIL INVOICE";
            // 
            // pnlHeaderSeparator
            // 
            pnlHeaderSeparator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeaderSeparator.BackColor = Color.LightGray;
            pnlHeaderSeparator.Location = new Point(29, 75);
            pnlHeaderSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlHeaderSeparator.Name = "pnlHeaderSeparator";
            pnlHeaderSeparator.Size = new Size(771, 2);
            pnlHeaderSeparator.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTo.Location = new Point(29, 100);
            lblTo.Margin = new Padding(4, 0, 4, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(37, 25);
            lblTo.TabIndex = 2;
            lblTo.Text = "To:";
            // 
            // txtTo
            // 
            txtTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTo.Location = new Point(29, 133);
            txtTo.Margin = new Padding(4, 5, 4, 5);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(770, 31);
            txtTo.TabIndex = 3;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubject.Location = new Point(29, 192);
            lblSubject.Margin = new Padding(4, 0, 4, 0);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(80, 25);
            lblSubject.TabIndex = 4;
            lblSubject.Text = "Subject:";
            // 
            // txtSubject
            // 
            txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.Location = new Point(29, 225);
            txtSubject.Margin = new Padding(4, 5, 4, 5);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(770, 31);
            txtSubject.TabIndex = 5;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMessage.Location = new Point(29, 283);
            lblMessage.Margin = new Padding(4, 0, 4, 0);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(91, 25);
            lblMessage.TabIndex = 6;
            lblMessage.Text = "Message:";
            // 
            // txtMessage
            // 
            txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Location = new Point(29, 317);
            txtMessage.Margin = new Padding(4, 5, 4, 5);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.Size = new Size(770, 281);
            txtMessage.TabIndex = 7;
            // 
            // lblAttachmentLabel
            // 
            lblAttachmentLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAttachmentLabel.AutoSize = true;
            lblAttachmentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAttachmentLabel.Location = new Point(29, 625);
            lblAttachmentLabel.Margin = new Padding(4, 0, 4, 0);
            lblAttachmentLabel.Name = "lblAttachmentLabel";
            lblAttachmentLabel.Size = new Size(118, 25);
            lblAttachmentLabel.TabIndex = 8;
            lblAttachmentLabel.Text = "Attachment:";
            // 
            // pnlFooterSeparator
            // 
            pnlFooterSeparator.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlFooterSeparator.BackColor = Color.LightGray;
            pnlFooterSeparator.Location = new Point(29, 800);
            pnlFooterSeparator.Margin = new Padding(4, 5, 4, 5);
            pnlFooterSeparator.Name = "pnlFooterSeparator";
            pnlFooterSeparator.Size = new Size(771, 2);
            pnlFooterSeparator.TabIndex = 12;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Bottom;
            btnSend.Location = new Point(491, 721);
            btnSend.Margin = new Padding(4, 5, 4, 5);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(143, 58);
            btnSend.TabIndex = 10;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(656, 721);
            btnCancel.Margin = new Padding(4, 5, 4, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(143, 58);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lstAttachments
            // 
            lstAttachments.FormattingEnabled = true;
            lstAttachments.ItemHeight = 25;
            lstAttachments.Location = new Point(29, 659);
            lstAttachments.Name = "lstAttachments";
            lstAttachments.Size = new Size(543, 54);
            lstAttachments.TabIndex = 13;
            // 
            // btnBrowseAttachments
            // 
            btnBrowseAttachments.Location = new Point(32, 730);
            btnBrowseAttachments.Name = "btnBrowseAttachments";
            btnBrowseAttachments.Size = new Size(112, 34);
            btnBrowseAttachments.TabIndex = 14;
            btnBrowseAttachments.Text = "Add";
            btnBrowseAttachments.UseVisualStyleBackColor = true;
            btnBrowseAttachments.Click += btnBrowseAttachments_Click;
            // 
            // btnRemoveAttachment
            // 
            btnRemoveAttachment.Location = new Point(180, 734);
            btnRemoveAttachment.Name = "btnRemoveAttachment";
            btnRemoveAttachment.Size = new Size(112, 34);
            btnRemoveAttachment.TabIndex = 15;
            btnRemoveAttachment.Text = "Remove";
            btnRemoveAttachment.UseVisualStyleBackColor = true;
            btnRemoveAttachment.Click += btnRemoveAttachment_Click;
            // 
            // EmailInvoiceForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(829, 833);
            Controls.Add(btnRemoveAttachment);
            Controls.Add(btnBrowseAttachments);
            Controls.Add(lstAttachments);
            Controls.Add(pnlFooterSeparator);
            Controls.Add(btnCancel);
            Controls.Add(btnSend);
            Controls.Add(lblAttachmentLabel);
            Controls.Add(txtMessage);
            Controls.Add(lblMessage);
            Controls.Add(txtSubject);
            Controls.Add(lblSubject);
            Controls.Add(txtTo);
            Controls.Add(lblTo);
            Controls.Add(pnlHeaderSeparator);
            Controls.Add(lblHeaderTitle);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EmailInvoiceForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Email Invoice";
            FormClosing += EmailInvoiceForm_FormClosing;
            FormClosed += EmailInvoiceForm_FormClosed;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlHeaderSeparator;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.TextBox txtSubject;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Label lblAttachmentLabel;
        private System.Windows.Forms.Panel pnlFooterSeparator;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnCancel;
        private ListBox lstAttachments;
        private Button btnBrowseAttachments;
        private Button btnRemoveAttachment;
    }
}