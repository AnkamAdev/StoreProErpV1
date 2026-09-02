using StoreProERP.Helpers;
using StoreProERP.Infrastructure.Configuration;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Products;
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
    public partial class PurchaseForm : Form
    {
        private readonly IPurchaseService _purchaseService;

        private readonly ISupplierService _supplierService;

        private readonly IProductService _productService;
        private readonly ICurrencyFormatter _currencyFormatter;
        private readonly BindingSource _bindingSource = new();

        private readonly List<PurchaseDetailDto> _details = new();

        private int _selectedPurchaseId = 0;

        private FormMode _formMode = FormMode.Add;

        private int _purchaseId;

        public PurchaseForm(
            IPurchaseService purchaseService,
            ISupplierService supplierService,
            IProductService productService, 
            ICurrencyFormatter currencyFormatter)
        {
            InitializeComponent();

            _purchaseService = purchaseService;

            _supplierService = supplierService;

            _productService = productService;

            _currencyFormatter = currencyFormatter;
            
            lblPurchaseFrmCurrencySymbol.Text = _currencyFormatter.CurrencySymbol;

        }

        private async void PurchaseForm_Load(object sender, EventArgs e)
        {
            // MessageBox.Show(GetHashCode().ToString());

            dgvPurchaseDetails.DataError += dgvPurchaseDetails_DataError;
            _bindingSource.DataSource = _details;
            dgvPurchaseDetails.DataSource = _bindingSource;


            await LoadSuppliersAsync();

            await LoadProductsAsync();

            if (_formMode == FormMode.Add)
            {
                await ResetForm();
            }
            else
            {
                await LoadPurchaseDataAsync();
                SetViewMode();
                ConfigureGrid();
            }
        }

        private async Task LoadSuppliersAsync()
        {
            var result = await _supplierService.GetActiveAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            ComboBoxHelper.Bind(
                cmbSupplier,
                result.Data,
                nameof(SupplierDto.SupplierName),
                nameof(SupplierDto.SupplierId));
        }

        private async Task LoadProductsAsync()
        {
            var result = await _productService.GetActiveAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            ComboBoxHelper.Bind(
                cmbProduct,
                result.Data,
                nameof(ProductDto.ProductName),
                nameof(ProductDto.ProductId));
        }

        private async Task ResetForm()
        {
            _selectedPurchaseId = 0;
            var number =
                await _purchaseService.GeneratePurchaseNumberAsync();

            if (number.Success)
                txtPurchaseNo.Text = number.Data;

            dtpPurchaseDate.Value = DateTime.Today;

            txtInvoiceNo.Clear();

            txtRemarks.Clear();

            ComboBoxHelper.SelectFirst(cmbSupplier);

            ComboBoxHelper.SelectFirst(cmbProduct);

            txtQuantity.Text = "1.000";

            txtPurchasePrice.Text = "0.00";

            lblTotalAmount.Text = "0.00";

            // data binding for item grid           

            try
            {
                _details.Clear();
                _bindingSource.ResetBindings(false);

                dgvPurchaseDetails.ClearSelection();

                CalculateGrandTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }



            FormStateHelper.SetNewMode(
                btnSave,
                null,
                btnCancelPurchase);
        }

        private void ConfigureGrid()
        {
            if (dgvPurchaseDetails.Columns.Count == 0)
                return;

            DataGridViewHelper.ApplyStandardSettings(dgvPurchaseDetails);


            dgvPurchaseDetails.Columns[nameof(PurchaseDetailDto.ProductId)]
                              .Visible = false;

            dgvPurchaseDetails.Columns[nameof(PurchaseDetailDto.PurchaseDetailId)]
                              .Visible = false;

            dgvPurchaseDetails.Columns[nameof(PurchaseDetailDto.ProductCode)]
                              .HeaderText = "Code";

            dgvPurchaseDetails.Columns[nameof(PurchaseDetailDto.ProductName)]
                              .HeaderText = "Product";

            dgvPurchaseDetails.Columns[nameof(PurchaseDetailDto.UnitName)]
                              .HeaderText = "Unit";

            dgvPurchaseDetails.Columns[nameof(PurchaseDetailDto.Quantity)]
                              .HeaderText = "Qty";

            dgvPurchaseDetails.Columns[nameof(PurchaseDetailDto.PurchasePrice)]
                              .HeaderText = "Price";

            dgvPurchaseDetails.Columns[nameof(PurchaseDetailDto.LineTotal)]
                              .HeaderText = "Line Total";


            if (_formMode == FormMode.View)
                return;

            //add remove button column if it doesn't exist
            if (!dgvPurchaseDetails.Columns.Contains("Remove"))
            {
                DataGridViewButtonColumn removeColumn = new();

                removeColumn.Name = "Remove";

                removeColumn.HeaderText = "";

                removeColumn.Text = "Remove";

                removeColumn.UseColumnTextForButtonValue = true;

                dgvPurchaseDetails.Columns.Add(removeColumn);
            }
        }

        private void AddRemoveColumnToGrid()
        {
            if (!dgvPurchaseDetails.Columns.Contains("Remove"))
            {
                DataGridViewButtonColumn removeColumn = new();
                removeColumn.Name = "Remove";
                removeColumn.HeaderText = "";
                removeColumn.Text = "Remove";
                removeColumn.UseColumnTextForButtonValue = true;
                dgvPurchaseDetails.Columns.Add(removeColumn);
            }
        }

        private async void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_formMode == FormMode.View)
                return;

            if (cmbProduct.SelectedValue is not int productId)
                return;

            if (productId <= 0)
                return;

            var result = await _productService.GetByIdAsync(productId);

            if (!result.Success)
                return;

            txtPurchasePrice.Text =
                result.Data.PurchasePrice.ToString("0.00");
        }

        private decimal CalculateLineTotal()
        {
            decimal qty = NumericHelper.ToDecimal(txtQuantity.Text);

            decimal price = NumericHelper.ToDecimal(txtPurchasePrice.Text);

            return qty * price;
        }

        private async void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue is not int productId)
            {
                MessageBoxHelper.ShowWarning("Select a Product.");
                return;
            }

            if (_details.Any(x => x.ProductId == productId))
            {
                MessageBoxHelper.ShowWarning(
                    "Product already exists.");

                return;
            }

            var result =
                await _productService.GetByIdAsync(productId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            var product = result.Data;

            PurchaseDetailDto detail = new()
            {
                ProductId = product.ProductId,

                ProductCode = product.ProductCode,

                ProductName = product.ProductName,

                UnitName = product.UnitName,

                Quantity =
                    NumericHelper.ToDecimal(txtQuantity.Text),

                PurchasePrice =
                    NumericHelper.ToDecimal(txtPurchasePrice.Text)
            };

            detail.LineTotal =
                detail.Quantity * detail.PurchasePrice;


            _details.Add(detail);
            _bindingSource.ResetBindings(false);


            ConfigureGrid();
            CalculateGrandTotal();

            ClearProductEntry();
        }

        private void ClearProductEntry()
        {
            ComboBoxHelper.SelectFirst(cmbProduct);

            txtQuantity.Text = "1.000";

            txtPurchasePrice.Text = "0.00";

            cmbProduct.Focus();
        }

        private void CalculateGrandTotal()
        {
            decimal total =
                _details.Sum(x => x.LineTotal);

            lblTotalAmount.Text =
                total.ToString("N2");
        }

        private PurchaseDto BuildPurchaseDto()
        {
            return new PurchaseDto
            {
                PurchaseNo = txtPurchaseNo.Text,

                PurchaseDate = dtpPurchaseDate.Value,

                SupplierId =
                    Convert.ToInt32(cmbSupplier.SelectedValue),

                InvoiceNo = txtInvoiceNo.Text.Trim(),

                Remarks = txtRemarks.Text.Trim(),

                TotalAmount = _details.Sum(x => x.LineTotal),

                Details = _details.ToList()
            };
        }

        private void dgvPurchaseDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvPurchaseDetails.Columns[e.ColumnIndex].Name
                != "Remove")
                return;

            _details.RemoveAt(e.RowIndex);

            _bindingSource.ResetBindings(false);

            CalculateGrandTotal();
        }

        private bool ValidateForm()
        {
            if (cmbSupplier.SelectedIndex < 0)
            {
                MessageBoxHelper.ShowWarning("Please select a Supplier.");
                cmbSupplier.Focus();
                return false;
            }

            if (_details.Count == 0)
            {
                MessageBoxHelper.ShowWarning("Please add at least one product.");
                cmbProduct.Focus();
                return false;
            }

            foreach (var item in _details)
            {
                if (item.Quantity <= 0)
                {
                    MessageBoxHelper.ShowWarning(
                        $"Invalid quantity for {item.ProductName}.");

                    return false;
                }

                if (item.PurchasePrice <= 0)
                {
                    MessageBoxHelper.ShowWarning(
                        $"Invalid purchase price for {item.ProductName}.");

                    return false;
                }
            }

            return true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            PurchaseDto dto = BuildPurchaseDto();

            var result = await _purchaseService.AddAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await ResetForm();
        }

        private async void btnNew_Click(object sender, EventArgs e)
        {
            await ResetForm();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await ResetForm();
        }

        private async void btnCancelPurchase_Click(object sender, EventArgs e)
        {
            if (_purchaseId == 0)
            {
                MessageBoxHelper.ShowWarning(
                    "Please select a Purchase.");

                return;
            }

            if (!MessageBoxHelper.Confirm(
                "Cancel this Purchase?"))
                return;

            var result =
                await _purchaseService.CancelAsync(_purchaseId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await ResetForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvPurchaseDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show(
                $"Row={e.RowIndex}, Column={e.ColumnIndex}\n{e.Exception?.Message}");
        }

        private async Task LoadPurchaseDataAsync()
        {
            var result =
                await _purchaseService.GetByIdAsync(_purchaseId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);

                Close();

                return;
            }

            var dto = result.Data!;

            txtPurchaseNo.Text = dto.PurchaseNo;

            dtpPurchaseDate.Value = dto.PurchaseDate;

            txtInvoiceNo.Text = dto.InvoiceNo;

            txtRemarks.Text = dto.Remarks;

            ComboBoxHelper.SelectValue(
                cmbSupplier,
                dto.SupplierId);

            _details.Clear();

            _details.AddRange(dto.Details);

            _bindingSource.ResetBindings(false);

            CalculateGrandTotal();
        }

        private void SetViewMode()
        {
            txtPurchaseNo.ReadOnly = true;

            txtInvoiceNo.ReadOnly = true;

            txtRemarks.ReadOnly = true;

            dtpPurchaseDate.Enabled = false;

            cmbSupplier.Enabled = false;

            cmbProduct.Enabled = false;

            txtQuantity.ReadOnly = true;

            txtPurchasePrice.ReadOnly = true;

            btnAddItem.Enabled = false;

            btnSave.Enabled = false;

            dgvPurchaseDetails.ReadOnly = true;

            dgvPurchaseDetails.Enabled = false;
        }

        private void SetAddMode()
        {
            txtPurchaseNo.ReadOnly = false;

            txtInvoiceNo.ReadOnly = false;

            txtRemarks.ReadOnly = false;

            dtpPurchaseDate.Enabled = true;

            cmbSupplier.Enabled = true;

            cmbProduct.Enabled = true;

            txtQuantity.ReadOnly = false;

            txtPurchasePrice.ReadOnly = false;

            btnAddItem.Enabled = true;

            btnSave.Enabled = true;

            dgvPurchaseDetails.ReadOnly = false;

            dgvPurchaseDetails.Enabled = true;
        }

        public void InitializeForView(int purchaseId)
        {
            _purchaseId = purchaseId;

            _formMode = FormMode.View;
        }

        private void txtRemarks_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTotalAmount_Click(object sender, EventArgs e)
        {

        }
    }
}
