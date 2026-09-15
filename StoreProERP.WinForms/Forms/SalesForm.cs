using StoreProERP.Helpers;
using StoreProERP.Infrastructure.Email;
using StoreProERP.Reports.Helpers;
using StoreProERP.Reports.Viewers;
using StoreProERP.Services.Customers;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Products;
using StoreProERP.Services.Sales;
using StoreProERP.Shared.Enums;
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
    public partial class SalesForm : Form
    {
        private readonly ISaleService _saleService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;

        private readonly BindingSource _bindingSource = new();

        private readonly List<SaleDetailDto> _details = new();

        private int _saleId;

        private FormMode _formMode = FormMode.Add; 

        private readonly ICurrencyFormatter _currencyFormatter;
        private readonly InvoiceGenerator _invoiceGenerator;
        private readonly IEmailService _emailService;

        public SalesForm(
           ISaleService saleService,
           ICustomerService customerService,
           IProductService productService,
            ICurrencyFormatter currencyFormatter,
            InvoiceGenerator invoiceGenerator,
         IEmailService emailService)
        {
            InitializeComponent();

            _saleService = saleService;

            _customerService = customerService;

            _productService = productService;
            _currencyFormatter = currencyFormatter;
            _invoiceGenerator = invoiceGenerator;
            _emailService =   emailService;

            lblSaleEntryCurrencySymbol.Text =   _currencyFormatter.CurrencySymbol;
        }

        private async void SalesForm_Load(
    object sender,
    EventArgs e)
        {
            dgvSaleDetails.DataError += dgvSaleDetails_DataError;

            _bindingSource.DataSource = _details;

            dgvSaleDetails.DataSource = _bindingSource;

            await LoadCustomersAsync();

            await LoadProductsAsync();

            if (_formMode == FormMode.Add)
            {
                await ResetForm();
            }
            else
            {
                await LoadSaleDataAsync();

                SetViewMode();
                ConfigureGrid();
            }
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
                cmbCustomer,
                result.Data!,
                nameof(CustomerDto.CustomerName),
                nameof(CustomerDto.CustomerId));
        }

        private async Task LoadProductsAsync()
        {
            var result =
                await _productService.GetActiveAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);

                return;
            }

            ComboBoxHelper.Bind(
                cmbProduct,
                result.Data!,
                nameof(ProductDto.ProductName),
                nameof(ProductDto.ProductId));
        }

        private async Task ResetForm()
        {
            _saleId = 0;

            var number =
                await _saleService.GenerateSaleNumberAsync();

            if (number.Success)
            {
                txtSaleNo.Text = number.Data;
                txtInvoiceNo.Text = number.Data;
            }
    

            dtpSaleDate.Value = DateTime.Today;            

            txtRemarks.Clear();

            ComboBoxHelper.SelectFirst(cmbCustomer);

            ComboBoxHelper.SelectFirst(cmbProduct);

            txtQuantity.Text = "1.000";

            txtSellingPrice.Text = "0.00";

            lblGrandTotal.Text = "0.00";

            _details.Clear();

            _bindingSource.ResetBindings(false);

            ConfigureGrid();

            FormStateHelper.SetNewMode(
                btnSave,
                null,
                btnCancelSale);
        }

        private void ConfigureGrid()
        {
            if (dgvSaleDetails.Columns.Count == 0)
                return;

            DataGridViewHelper.ApplyStandardSettings(dgvSaleDetails);


            dgvSaleDetails.Columns[nameof(SaleDetailDto.ProductId)]
                              .Visible = false;

            dgvSaleDetails.Columns[nameof(SaleDetailDto.SaleDetailId)]
                              .Visible = false;

            dgvSaleDetails.Columns[nameof(SaleDetailDto.ProductCode)]
                              .HeaderText = "Code";

            dgvSaleDetails.Columns[nameof(SaleDetailDto.ProductName)]
                              .HeaderText = "Product";

            dgvSaleDetails.Columns[nameof(SaleDetailDto.UnitName)]
                              .HeaderText = "Unit";

            dgvSaleDetails.Columns[nameof(SaleDetailDto.Quantity)]
                              .HeaderText = "Qty";

            dgvSaleDetails.Columns[nameof(SaleDetailDto.SellingPrice)]
                              .HeaderText = "Price";

            dgvSaleDetails.Columns[nameof(SaleDetailDto.LineTotal)]
                              .HeaderText = "Line Total";

            if (_formMode == FormMode.View)
                return;
            //add remove button column if it doesn't exist
            if (!dgvSaleDetails.Columns.Contains("Remove"))
            {
                DataGridViewButtonColumn removeColumn = new();

                removeColumn.Name = "Remove";

                removeColumn.HeaderText = "";

                removeColumn.Text = "Remove";

                removeColumn.UseColumnTextForButtonValue = true;

                dgvSaleDetails.Columns.Add(removeColumn);
            }
        }
        private void dgvSaleDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show(
                $"Row={e.RowIndex}, Column={e.ColumnIndex}\n{e.Exception?.Message}");
        }
        private async void cmbProduct_SelectedIndexChanged(
    object sender,
    EventArgs e)
        {
            if (_formMode == FormMode.View)
                return;

            if (cmbProduct.SelectedValue is not int productId)
                return;

            var result =
                await _productService.GetByIdAsync(productId);

            if (!result.Success)
                return;

            txtSellingPrice.Text =
                result.Data.SellingPrice.ToString("0.00");
        }

        //private async Task LoadSaleDataAsync()
        //{
        //    var result =
        //        await _saleService.GetByIdAsync(_saleId);

        //    if (!result.Success)
        //    {
        //        MessageBoxHelper.ShowError(result.Message);

        //        Close();

        //        return;
        //    }

        //    var dto = result.Data!;

        //    txtSaleNo.Text = dto.SaleNo;

        //    dtpSaleDate.Value = dto.SaleDate;

        //    txtInvoiceNo.Text = dto.InvoiceNo;

        //    txtRemarks.Text = dto.Remarks;

        //    ComboBoxHelper.SelectValue(
        //        cmbCustomer,
        //        dto.CustomerId);

        //    _details.Clear();

        //    _details.AddRange(dto.Details);

        //    _bindingSource.ResetBindings(false);

        //    CalculateGrandTotal();
        //}

        private void SetViewMode()
        {
            txtSaleNo.ReadOnly = true;

            txtInvoiceNo.ReadOnly = true;

            txtRemarks.ReadOnly = true;

            dtpSaleDate.Enabled = false;

            cmbCustomer.Enabled = false;

            cmbProduct.Enabled = false;

            txtQuantity.ReadOnly = true;

            txtSellingPrice.ReadOnly = true;

            btnAddItem.Enabled = false;

            btnSave.Enabled = false;

            dgvSaleDetails.ReadOnly = true;

            dgvSaleDetails.Enabled = false;
        }

        private bool ValidateForm()
        {
            if (cmbCustomer.SelectedValue is not int customerId ||
                customerId <= 0)
            {
                MessageBoxHelper.ShowWarning(
                    "Please select a customer.");

                cmbCustomer.Focus();

                return false;
            }

            if (_details.Count == 0)
            {
                MessageBoxHelper.ShowWarning(
                    "Please add at least one product.");

                cmbProduct.Focus();

                return false;
            }

            return true;
        }

        private SaleDto BuildSaleDto()
        {
            return new SaleDto
            {
                SaleId = _saleId,

                SaleNo = txtSaleNo.Text.Trim(),

                SaleDate = dtpSaleDate.Value,

                CustomerId = (int)cmbCustomer.SelectedValue,

                InvoiceNo = txtSaleNo.Text.Trim(),

                Remarks = txtRemarks.Text.Trim(),

                TotalAmount =
                    NumericHelper.ToDecimal(
                        lblGrandTotal.Text),

                Details = _details.ToList()
            };
        }

        private async void btnAddItem_Click(
    object sender,
    EventArgs e)
        {
            if (cmbProduct.SelectedValue is not int productId)
            {
                MessageBoxHelper.ShowWarning(
                    "Select a Product.");

                return;
            }

            if (_details.Any(x =>
                x.ProductId == productId))
            {
                MessageBoxHelper.ShowWarning(
                    "Product already exists.");

                return;
            }

            var result =
                await _productService
                    .GetByIdAsync(productId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            var product = result.Data;

            SaleDetailDto detail = new()
            {
                ProductId = product.ProductId,

                ProductCode = product.ProductCode,

                ProductName = product.ProductName,

                UnitName = product.UnitName,

                Quantity =
                    NumericHelper.ToDecimal(
                        txtQuantity.Text),

                SellingPrice =
                    NumericHelper.ToDecimal(
                        txtSellingPrice.Text)
            };

            detail.LineTotal =
                detail.Quantity *
                detail.SellingPrice;

            _details.Add(detail);

            _bindingSource.ResetBindings(false);

            CalculateGrandTotal();

            ClearProductEntry();
        }

        private void CalculateGrandTotal()
        {
            lblGrandTotal.Text = NumericHelper.FormatMoney(
                _details.Sum(x => x.LineTotal));
        }

        private void ClearProductEntry()
        {
            ComboBoxHelper.SelectFirst(cmbProduct);

            txtQuantity.Text = "1.000";

            txtSellingPrice.Text = "0.00";

            cmbProduct.Focus();
        }

        private async void btnSave_Click(
            object sender,
            EventArgs e)
        {
            if (!ValidateForm())
                return;

            SaleDto dto =
                BuildSaleDto();

            var result =
                await _saleService.AddAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            int saleId = result.Data;

            MessageBoxHelper.ShowSuccess(
                result.Message);

            var invoiceViewer =
                new InvoiceViewerForm(
                    _saleService,
                    _invoiceGenerator,
                    _currencyFormatter,
                    _emailService,
                    saleId
                    );

            invoiceViewer.ShowDialog();

            await ResetForm();
        }

        private void dgvSaleDetails_CellClick(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (_formMode == FormMode.View)
                return;

            if (e.RowIndex < 0)
                return;

            if (dgvSaleDetails.Columns[e.ColumnIndex].Name != "Remove")
                return;

            if (MessageBoxHelper.ShowQuestion(
                "Remove selected product?") != DialogResult.Yes)
                return;

            _details.RemoveAt(e.RowIndex);

            _bindingSource.ResetBindings(false);

            CalculateGrandTotal();
        }

        public void InitializeForView(int saleId)
        {
            _saleId = saleId;

            _formMode = FormMode.View;
        }

        private async Task LoadSaleDataAsync()
        {
            var result =
                await _saleService.GetByIdAsync(_saleId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);

                Close();

                return;
            }

            var dto = result.Data!;

            txtSaleNo.Text = dto.SaleNo;

            dtpSaleDate.Value = dto.SaleDate;

            txtInvoiceNo.Text = dto.SaleNo;

            txtRemarks.Text = dto.Remarks;

            ComboBoxHelper.SelectValue(
                cmbCustomer,
                dto.CustomerId);

            _details.Clear();

            _details.AddRange(dto.Details);

            _bindingSource.ResetBindings(false);

            CalculateGrandTotal();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void btnCancelSale_Click(object sender, EventArgs e)
        {
            if (_saleId == 0)
            {
                MessageBoxHelper.ShowWarning(
                    "Please select a Sale.");

                return;
            }

            if (!MessageBoxHelper.Confirm(
                "Cancel this Sale?"))
                return;

            var result =
                await _saleService.CancelSaleAsync(_saleId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await ResetForm();
        }
    }
}
