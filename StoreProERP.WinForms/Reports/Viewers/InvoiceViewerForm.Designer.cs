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
            groupBox1 = new GroupBox();
            btnSavePdf = new Button();
            ((System.ComponentModel.ISupportInitialize)webViewInvoice).BeginInit();
            groupBox1.SuspendLayout();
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
            btnPrint.Location = new Point(120, 12);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(126, 34);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "Print Invoice";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSavePdf);
            groupBox1.Controls.Add(btnPrint);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(800, 51);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // btnSavePdf
            // 
            btnSavePdf.Location = new Point(307, 17);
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
            Controls.Add(groupBox1);
            Controls.Add(webViewInvoice);
            Name = "InvoiceViewerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sales Invoice Preview";
            WindowState = FormWindowState.Maximized;
            Load += InvoiceViewerForm_Load;
            ((System.ComponentModel.ISupportInitialize)webViewInvoice).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 webViewInvoice;
        private Button btnPrint;
        private GroupBox groupBox1;
        private Button btnSavePdf;
    }
}