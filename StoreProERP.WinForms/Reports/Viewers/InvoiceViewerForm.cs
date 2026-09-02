using StoreProERP.Infrastructure.Configuration;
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

    public InvoiceViewerForm(
        ISaleService saleService,
        InvoiceGenerator invoiceGenerator,
        ICurrencyFormatter currencyFormatter,
        int saleId)
    {
        InitializeComponent();

        _saleService = saleService;
        _invoiceGenerator = invoiceGenerator;
        _currencyFormatter = currencyFormatter;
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

    private void btnPrint_Click(
     object sender,
     EventArgs e)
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

    private async void btnSavePdf_Click(
    object sender,
    EventArgs e)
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
}