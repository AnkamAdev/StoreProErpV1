using StoreProERP.Forms;
using StoreProERP.Infrastructure.Configuration;
using StoreProERP.Infrastructure.Logging;
using StoreProERP.Reports.Helpers;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Sales;

namespace StoreProERP.Reports.Viewers;

public partial class InvoiceViewerForm : Form
{
    private readonly ISaleService _saleService;

    private readonly int _saleId;

    private readonly InvoiceGenerator _invoiceGenerator;
    private readonly ICurrencyFormatter _currencyFormatter;


    private readonly IEmailService _emailService;

    public InvoiceViewerForm(
        ISaleService saleService,
        InvoiceGenerator invoiceGenerator,
        ICurrencyFormatter currencyFormatter,
         IEmailService emailService,
        int saleId)
    {
        InitializeComponent();

        _saleService = saleService;
        _invoiceGenerator = invoiceGenerator;
        _currencyFormatter = currencyFormatter;
        _emailService = emailService;
        _saleId = saleId;
    }

    private async void InvoiceViewerForm_Load(
        object sender,
        EventArgs e)
    {
        await LoadInvoiceAsync();
    }

    private async Task LoadInvoiceAsync()
    {
        try
        {
            var result =
                await _saleService.GetInvoiceAsync(_saleId);

            if (!result.Success || result.Data == null)
            {
                MessageBox.Show(
                    result.Message,
                    "Invoice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();

                return;
            }

            InvoiceDto invoice = result.Data;

            string template =
                ReportTemplateReader.ReadTemplate(
                    "StoreProERP.Reports.Templates.SalesInvoice.html");

            string html =
                _invoiceGenerator.GenerateHtml(
                    template,
                    invoice,
                    _currencyFormatter);


            await webViewInvoice.EnsureCoreWebView2Async();

            webViewInvoice.NavigateToString(html);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Invoice Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            Close();
        }
    }

    private void webViewInvoice_Click(object sender, EventArgs e)
    {

    }

    private void btnPrint_Click(     object sender,     EventArgs e)
    {
        try
        {
            if (webViewInvoice.CoreWebView2 == null)
            {
                MessageBox.Show(
                    "Invoice is not ready for printing.",
                    "Print Invoice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            webViewInvoice.CoreWebView2.ShowPrintUI();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Print Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void btnSavePdf_Click(    object sender,    EventArgs e)
    {
        try
        {
            if (webViewInvoice.CoreWebView2 == null)
            {
                MessageBox.Show(
                    "Invoice is not ready.",
                    "Save PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using SaveFileDialog dialog = new();

            dialog.Title = "Save Invoice as PDF";

            dialog.Filter =
                "PDF Files (*.pdf)|*.pdf";

            dialog.DefaultExt = "pdf";

            dialog.AddExtension = true;

            dialog.FileName =
                $"Invoice_{_saleId}.pdf";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string filePath = dialog.FileName;

            btnSavePdf.Enabled = false;

            await webViewInvoice.CoreWebView2.PrintToPdfAsync(
                filePath);

            btnSavePdf.Enabled = true;

            MessageBox.Show(
                "Invoice PDF saved successfully.\n\n" +
                filePath,
                "Save PDF",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            btnSavePdf.Enabled = true;

            MessageBox.Show(
                ex.Message,
                "Save PDF",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }



//    private async void btnEmailInvoice_Click(    object sender,    EventArgs e)
//    {

//        //var invoiceCustomerEmail = "ankam1701@gmail.com";
//        //var invoiceNo= "Inv234145";
//        //var invoiceCustomerName = "Babu";
//        //var invoiceCompanyName = "BabuLal";
//        try
//        {
//            btnEmailInvoice.Enabled = false;

//            var result  =
//                await _saleService.GetInvoiceAsync(
//                    _saleId);

//            if (!result.Success)
//            {
//                MessageBox.Show(
//                    result.Message,
//                    "Email Invoice",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);

//                return;
//            }

//            var invoice = result.Data;

//            if (invoice == null)
//            {
//                MessageBox.Show(
//                    "Invoice could not be loaded.",
//                    "Email Invoice",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);

//                return;
//            }

            

//            string recipientEmail =
//                invoice.CustomerEmail?.Trim()
//                ?? string.Empty;

//            if (string.IsNullOrWhiteSpace(
//                    recipientEmail))
//            {
//                MessageBox.Show(
//                    "The customer does not have an email address.",
//                    "Email Invoice",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning);

//                return;
//            }

//            string tempFolder =
//                Path.Combine(
//                    Path.GetTempPath(),
//                    "StoreProERP");

//            Directory.CreateDirectory(
//                tempFolder);

//            string safeInvoiceNo =
//                MakeSafeFileName(
//                    invoice.InvoiceNo);

//            string pdfFilePath =
//                Path.Combine(
//                    tempFolder,
//                    $"Invoice_{safeInvoiceNo}.pdf");

//            bool pdfCreated =
//                await webViewInvoice.CoreWebView2.PrintToPdfAsync(
//                    pdfFilePath);

//            if (!pdfCreated)
//            {
//                MessageBox.Show(
//                    "Unable to generate the invoice PDF.",
//                    "Email Invoice",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                return;
//            }

//            string subject =
//                $"Sales Invoice {invoice.InvoiceNo}";

//            string body =
//    $@"Dear {invoice.CustomerName},

//Please find attached your sales invoice {invoice.InvoiceNo}.

//Thank you for your business.

//Regards,
//{invoice.CompanyName}";

//            await _emailService.SendInvoiceAsync(
//                recipientEmail,
//                subject,
//                body,
//                pdfFilePath);

//            MessageBox.Show(
//                $"Invoice emailed successfully to {recipientEmail}.",
//                "Email Invoice",
//                MessageBoxButtons.OK,
//                MessageBoxIcon.Information);

//            TryDeleteFile(
//                pdfFilePath);
//        }
//        catch (Exception ex)
//        {
//            MessageBox.Show(
//                $"Unable to email invoice.{Environment.NewLine}{Environment.NewLine}{ex.Message}",
//                "Email Invoice",
//                MessageBoxButtons.OK,
//                MessageBoxIcon.Error);
//        }
//        finally
//        {
//            btnEmailInvoice.Enabled = true;
//        }
//    }
    private static string MakeSafeFileName(    string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return "Invoice";

        foreach (char invalidChar
                 in Path.GetInvalidFileNameChars())
        {
            fileName =
                fileName.Replace(
                    invalidChar,
                    '_');
        }

        return fileName;
    }

    private static void TryDeleteFile(    string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch
        {
            // Temporary file cleanup failure
            // should not fail invoice emailing.
        }
    }

    private async void btnEmailInvoice_Click( object sender,  EventArgs e)
    {
        string? pdfFilePath = null;
        FileLogger.LogMessage(
    "Email Invoice button clicked.");
        try
        {
            btnEmailInvoice.Enabled = false;
            Cursor = Cursors.WaitCursor;

            // -------------------------------------------------
            // 1. Load invoice and customer information
            // -------------------------------------------------

            var result =
                await _saleService.GetInvoiceAsync(
                    _saleId);

            if (!result.Success)
            {
                MessageBox.Show(
                    result.Message,
                    "Email Invoice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var invoice = result.Data;

            if (invoice == null)
            {
                MessageBox.Show(
                    "Invoice information could not be loaded.",
                    "Email Invoice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // -------------------------------------------------
            // 2. Customer email
            // -------------------------------------------------

            string recipientEmail =
                invoice.CustomerEmail?.Trim()
                ?? string.Empty;

            // We deliberately allow an empty email here.
            // The user can type it in EmailInvoiceForm.
/*
            // -------------------------------------------------
            // 3. Create temporary invoice folder
            // -------------------------------------------------

            string tempFolder =
                Path.Combine(
                    Path.GetTempPath(),
                    "StoreProERP",
                    "Invoices");

            Directory.CreateDirectory(
                tempFolder);

            // -------------------------------------------------
            // 4. Create safe PDF filename
            // -------------------------------------------------

            string safeInvoiceNo =
                MakeSafeFileName(
                    invoice.InvoiceNo);

            pdfFilePath =
                Path.Combine(
                    tempFolder,
                    $"Invoice_{safeInvoiceNo}.pdf");

            // Remove previous temporary copy.
            if (File.Exists(pdfFilePath))
            {
                File.Delete(pdfFilePath);
            }

            // -------------------------------------------------
            // 5. Make sure WebView2 is ready
            // -------------------------------------------------

            if (webViewInvoice.CoreWebView2 == null)
            {
                await webViewInvoice
                    .EnsureCoreWebView2Async();
            }

            // -------------------------------------------------
            // 6. Create PDF from displayed invoice
            // -------------------------------------------------

            bool pdfCreated =
                await webViewInvoice
                    .CoreWebView2
                    .PrintToPdfAsync(
                        pdfFilePath);

            if (!pdfCreated)
            {
                MessageBox.Show(
                    "Unable to create the invoice PDF.",
                    "Email Invoice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
*/
            // -------------------------------------------------
            // 7. Prepare default email
            // -------------------------------------------------

            string subject =
                $"Sales Invoice {invoice.InvoiceNo}";

            string message =
    $@"Dear {invoice.CustomerName},

Please find attached your sales invoice {invoice.InvoiceNo}.

Thank you for your business.

Regards,
{invoice.CompanyName}";

            // PDF creation is finished.
            Cursor = Cursors.Default;

            // -------------------------------------------------
            // 8. Open Email Invoice dialog
            // -------------------------------------------------
            FileLogger.LogMessage(
                "Opening EmailInvoiceForm.");
            pdfFilePath=string.Empty; // For testing, we are not attaching the PDF. Remove this line in production.
            using var emailForm =
                new EmailInvoiceForm(
                    _emailService,
                    recipientEmail,
                    subject,
                    message,
                    pdfFilePath);

            emailForm.ShowDialog(this);

            FileLogger.LogMessage(
    $"EmailInvoiceForm closed. DialogResult = {emailForm.DialogResult}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to prepare the invoice email."
                + Environment.NewLine
                + Environment.NewLine
                + ex.Message,
                "Email Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;

            btnEmailInvoice.Enabled = true;

            // -------------------------------------------------
            // Delete temporary PDF after dialog closes
            // -------------------------------------------------

            //if (!string.IsNullOrWhiteSpace(
            //        pdfFilePath))
            //{
            //    TryDeleteFile(
            //        pdfFilePath);
            //}
        }
    }

    private void InvoiceViewerForm_FormClosing(
      object? sender,
      FormClosingEventArgs e)
    {
        FileLogger.LogMessage(
            $"InvoiceViewerForm closing. " +
            $"Reason: {e.CloseReason}");
    }
}