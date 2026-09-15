namespace StoreProERP.Reports.Viewers
{
    partial class InvoiceViewerForm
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
            webViewInvoice = new Microsoft.Web.WebView2.WinForms.WebView2();
            btnPrint = new Button();
            grpBoxPrintSalesInvoice = new GroupBox();
            btnEmailInvoice = new Button();
            btnSavePdf = new Button();
            ((System.ComponentModel.ISupportInitialize)webViewInvoice).BeginInit();
            grpBoxPrintSalesInvoice.SuspendLayout();
            SuspendLayout();
            // 
            // webViewInvoice
            // 
            webViewInvoice.AllowExternalDrop = true;
            webViewInvoice.CreationProperties = null;
            webViewInvoice.DefaultBackgroundColor = Color.White;
            webViewInvoice.Dock = DockStyle.Fill;
            webViewInvoice.Location = new Point(0, 0);
            webViewInvoice.Name = "webViewInvoice";
            webViewInvoice.Size = new Size(800, 587);
            webViewInvoice.TabIndex = 0;
            webViewInvoice.ZoomFactor = 1D;
            webViewInvoice.Click += webViewInvoice_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(163, 11);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(126, 34);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "Print Invoice";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // grpBoxPrintSalesInvoice
            // 
            grpBoxPrintSalesInvoice.Controls.Add(btnEmailInvoice);
            grpBoxPrintSalesInvoice.Controls.Add(btnSavePdf);
            grpBoxPrintSalesInvoice.Controls.Add(btnPrint);
            grpBoxPrintSalesInvoice.Dock = DockStyle.Top;
            grpBoxPrintSalesInvoice.Location = new Point(0, 0);
            grpBoxPrintSalesInvoice.Name = "grpBoxPrintSalesInvoice";
            grpBoxPrintSalesInvoice.Size = new Size(800, 51);
            grpBoxPrintSalesInvoice.TabIndex = 2;
            grpBoxPrintSalesInvoice.TabStop = false;
            grpBoxPrintSalesInvoice.Text = "Print Sale Invoice";
            // 
            // btnEmailInvoice
            // 
            btnEmailInvoice.Location = new Point(534, 11);
            btnEmailInvoice.Name = "btnEmailInvoice";
            btnEmailInvoice.Size = new Size(112, 34);
            btnEmailInvoice.TabIndex = 3;
            btnEmailInvoice.Text = "Email Invoice";
            btnEmailInvoice.UseVisualStyleBackColor = true;
            btnEmailInvoice.Click += btnEmailInvoice_Click;
            // 
            // btnSavePdf
            // 
            btnSavePdf.Location = new Point(362, 11);
            btnSavePdf.Name = "btnSavePdf";
            btnSavePdf.Size = new Size(134, 34);
            btnSavePdf.TabIndex = 2;
            btnSavePdf.Text = "Save PDF";
            btnSavePdf.UseVisualStyleBackColor = true;
            btnSavePdf.Click += btnSavePdf_Click;
            // 
            // InvoiceViewerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 587);
            Controls.Add(grpBoxPrintSalesInvoice);
            Controls.Add(webViewInvoice);
            Name = "InvoiceViewerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sales Invoice Preview";
            WindowState = FormWindowState.Maximized;
            FormClosing += InvoiceViewerForm_FormClosing;
            Load += InvoiceViewerForm_Load;
            ((System.ComponentModel.ISupportInitialize)webViewInvoice).EndInit();
            grpBoxPrintSalesInvoice.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webViewInvoice;
        private Button btnPrint;
        private GroupBox grpBoxPrintSalesInvoice;
        private Button btnSavePdf;
        private Button btnEmailInvoice;
    }
}