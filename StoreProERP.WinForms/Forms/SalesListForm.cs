using Microsoft.Extensions.DependencyInjection;
using StoreProERP.Helpers;
using StoreProERP.Reports.Helpers;
using StoreProERP.Reports.Viewers;
using StoreProERP.Services.Customers;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Sales;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreProERP.Forms
{
    public partial class SalesListForm : Form
    {
        private readonly ISaleService _saleService;

        private readonly ICustomerService _customerService;

        private readonly BindingSource _bindingSource = new();

        private List<SaleDto> _sales = new();

        private readonly IEmailService _emailService;


        private readonly ICurrencyFormatter _currencyFormatter;
        private readonly InvoiceGenerator _invoiceGenerator;

        public SalesListForm(
     ISaleService saleService,
     ICustomerService customerService,
            ICurrencyFormatter currencyFormatter,
            InvoiceGenerator invoiceGenerator,
            IEmailService emailService)
        {
            InitializeComponent();

            _saleService = saleService;

            _customerService = customerService;

            _currencyFormatter = currencyFormatter;
            _invoiceGenerator = invoiceGenerator;
            _emailService = emailService;
        }

        private async void SalesListForm_Load(
    object sender,
    EventArgs e)
        {
            dgvSales.DataSource = _bindingSource;

            await LoadCustomersAsync();

            await LoadSalesAsync();
        }

        private async Task LoadCustomersAsync()
        {
            var result =
                await _customerService.GetActiveAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);

                return;
            }

            ComboBoxHelper.Bind(
                cmbCustomerSearch,
                result.Data!,
                nameof(CustomerDto.CustomerName),
                nameof(CustomerDto.CustomerId));
        }

        private async Task LoadSalesAsync()
        {
            var result =
                await _saleService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);

                return;
            }

            _sales = result.Data!;

            _bindingSource.DataSource = _sales;

            ConfigureGrid();

            UpdateRecordCount();
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text =
                $"Records : {_sales.Count}";
        }

        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(dgvSales);

            if (dgvSales.Columns.Count == 0)
                return;

            dgvSales.Columns[nameof(SaleDto.SaleId)]
                .Visible = false;

            dgvSales.Columns[nameof(SaleDto.CustomerId)]
                .Visible = false;

            dgvSales.Columns[nameof(SaleDto.SaleNo)]
                .HeaderText = "Sale No";

            dgvSales.Columns[nameof(SaleDto.SaleDate)]
                .HeaderText = "Date";

            dgvSales.Columns[nameof(SaleDto.CustomerName)]
                .HeaderText = "Customer";

            dgvSales.Columns[nameof(SaleDto.InvoiceNo)]
                .HeaderText = "Invoice No";

            dgvSales.Columns[nameof(SaleDto.TotalAmount)]
                .HeaderText = "Total";

            dgvSales.Columns[nameof(SaleDto.IsCancelled)]
                .HeaderText = "Cancelled";
        }

        private async Task ApplySearch()
        {
            SaleSearchDto search = new()
            {
                SaleNo = txtSaleNoSearch.Text.Trim(),

                CustomerId =
                     (cmbCustomerSearch.SelectedValue is int id)
                            ? id
                            : null,

                FromDate = dtpFromDate.Value,

                ToDate = dtpToDate.Value,

                IncludeCancelled =
                    chkIncludeCancelled.Checked
            };

            var result =
                await _saleService.SearchAsync(search);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);

                return;
            }

            _sales = result.Data!;

            _bindingSource.DataSource = _sales;

            ConfigureGrid();

            UpdateRecordCount();
        }

        private async void btnSearch_Click(
    object sender,
    EventArgs e)
        {
            await ApplySearch();
        }

        private async void btnRefresh_Click(
    object sender,
    EventArgs e)
        {
            txtSaleNoSearch.Clear();

            ComboBoxHelper.SelectFirst(cmbCustomerSearch);

            dtpFromDate.Value = DateTime.Today.AddMonths(-1);

            dtpToDate.Value = DateTime.Today;

            chkIncludeCancelled.Checked = false;

            await LoadSalesAsync();
        }

        private int SelectedSaleId
        {
            get
            {
                if (dgvSales.CurrentRow == null)
                    return 0;

                return Convert.ToInt32(
                    dgvSales.CurrentRow.Cells[
                        nameof(SaleDto.SaleId)].Value);
            }
        }

        private void OpenSelectedSale()
        {
            if (SelectedSaleId == 0)
                return;

            var form = Program.AppHost!
                .Services
                .GetRequiredService<SalesForm>();

            form.InitializeForView(SelectedSaleId);

            form.MdiParent = MdiParent;

            form.Show();
        }

        private void btnView_Click(
            object sender,
            EventArgs e)
        {
            OpenSelectedSale();
        }

        private void dgvSales_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OpenSelectedSale();
        }

        private async void btnCancelSale_Click(
            object sender,
            EventArgs e)
        {
            if (SelectedSaleId == 0)
            {
                MessageBox.Show(
                    "Please select a sale first.",
                    "Cancel Sale",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dgvSales.CurrentRow == null)
                return;

            object? value =
                dgvSales.CurrentRow.Cells[
                    nameof(SaleDto.IsCancelled)].Value;

            bool isCancelled =
                value is bool cancelled && cancelled;

            if (isCancelled)
            {
                MessageBox.Show(
                    "This sale is already cancelled.",
                    "Cancel Sale",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to cancel this sale?\n\n" +
                "The sold quantities will be returned to stock.",
                "Confirm Sale Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            btnCancelSale.Enabled = false;

            try
            {
                var saleService =
                    Program.AppHost!
                        .Services
                        .GetRequiredService<ISaleService>();

                var result =
                    await saleService.CancelSaleAsync(
                        SelectedSaleId);

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(
                        result.Message);

                    return;
                }

                MessageBoxHelper.ShowSuccess(
                    result.Message);

                // Refresh the Sales List
                await LoadSalesAsync();
            }
            finally
            {
                btnCancelSale.Enabled = true;
            }
        }

        private void btnPrint_Click(
    object sender,
    EventArgs e)
        {
            MessageBoxHelper.ShowInformation(
                "Printing will be available in Version 1.1");
        }

        private void btnClose_Click(
    object sender,
    EventArgs e)
        {
            Close();
        }

        private void pnlMainContainer_Paint(object sender, PaintEventArgs e)
        {

        }


        private void btnPrintInvoice_Click(
    object sender,
    EventArgs e)
        {
            if (SelectedSaleId == 0)
            {
                MessageBox.Show(
                    "Please select a sale first.",
                    "Print Invoice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var saleService =
                Program.AppHost!
                    .Services
                    .GetRequiredService<ISaleService>();

            var invoiceViewer =
                new InvoiceViewerForm(
                    saleService,
                    _invoiceGenerator,
                    _currencyFormatter,
                    _emailService,
                    SelectedSaleId);

            invoiceViewer.MdiParent = MdiParent;

            invoiceViewer.Show();
        }

        private void dgvSales_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {

        }

        private void UpdatePrintInvoiceButton()
        {
            if (SelectedSaleId == 0)
            {
                btnPrintInvoice.Enabled = false;
                return;
            }

            if (dgvSales.CurrentRow == null)
            {
                btnPrintInvoice.Enabled = false;
                return;
            }

            object? value =
                dgvSales.CurrentRow.Cells[
                    nameof(SaleDto.IsCancelled)].Value;

            bool isCancelled =
                value is bool cancelled && cancelled;

            btnPrintInvoice.Enabled = !isCancelled;
        }

        private void dgvSales_SelectionChanged(object sender, EventArgs e)
        {
            UpdatePrintInvoiceButton();
            UpdateSalesActionButtons();
        }

        private void btnSalesReturn_Click(object sender, EventArgs e)
        {
            OpenSalesReturn();
        }

        private void OpenSalesReturn()
        {
            if (SelectedSaleId == 0)
            {
                MessageBoxHelper.ShowError(
                    "Please select a sale.");

                return;
            }

            var form =
                Program.AppHost!
                    .Services
                    .GetRequiredService<SalesReturnForm>();

            form.InitializeForReturn(
                SelectedSaleId);

            form.MdiParent = MdiParent;

            form.Show();
        }

        private void UpdateSalesActionButtons()
        {
            if (dgvSales.CurrentRow == null)
            {
                btnSalesReturn.Enabled = false;

                return;
            }

            bool isCancelled =
                Convert.ToBoolean(
                    dgvSales.CurrentRow.Cells[
                        nameof(SaleDto.IsCancelled)].Value);

            btnSalesReturn.Enabled =
                !isCancelled;
        }
    }

}
