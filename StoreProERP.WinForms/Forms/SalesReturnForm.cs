using StoreProERP.Helpers;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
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
    public partial class SalesReturnForm : Form
    {
        private readonly ISalesReturnService _salesReturnService;

        private readonly ICurrencyFormatter _currencyFormatter;

        private int _saleId;
        private int _salesReturnId;
        private bool _isViewMode;

        private SalesReturnDto? _salesReturn;

        public SalesReturnForm(ISalesReturnService salesReturnService, ICurrencyFormatter currencyFormatter)
        {
            InitializeComponent();

            _salesReturnService = salesReturnService;
            _currencyFormatter = currencyFormatter;

        }

        public void InitializeForReturn(int saleId)
        {
            _saleId = saleId;
            _salesReturnId = 0;
            _isViewMode = false;
        }
        public void InitializeForView(int salesReturnId)
        {
            _salesReturnId = salesReturnId;
            _saleId = 0;
            _isViewMode = true;
        }


        private async void SalesReturnForm_Load(    object sender,    EventArgs e)
        {
            // View existing Sales Return
            if (_isViewMode)
            {
                await LoadSalesReturnForViewAsync(
                    _salesReturnId);

                return;
            }

            // Create new Sales Return
            if (_saleId <= 0)
            {
                MessageBoxHelper.ShowError(
                    "Invalid sale.");

                Close();
                return;
            }

            await LoadSaleAsync();
        }

        private async Task LoadSalesReturnForViewAsync(
    int salesReturnId)
        {
            try
            {
                if (salesReturnId <= 0)
                {
                    MessageBoxHelper.ShowError(
                        "Invalid sales return.");

                    Close();
                    return;
                }

                var result =
                    await _salesReturnService
                        .GetByIdAsync(salesReturnId);

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(
                        result.Message);

                    Close();
                    return;
                }

                _salesReturn = result.Data;

                if (_salesReturn == null)
                {
                    MessageBoxHelper.ShowError(
                        "Unable to load sales return.");

                    Close();
                    return;
                }

                // Populate header
                lblReturnNo.Text =
                    _salesReturn.ReturnNo;

                lblSaleNo.Text =
                    _salesReturn.SaleNo;

                lblCustomer.Text =
                    _salesReturn.CustomerName;

                lblReturnDate.Text =
                    _salesReturn.ReturnDate
                        .ToString("dd-MM-yyyy");

                // Remarks
                txtRemarks.Text =
                    _salesReturn.Remarks ?? string.Empty;

                // Configure and load details
                ConfigureGrid();

                LoadDetails();

                CalculateTotal();

                // View-only mode
                SetViewOnlyMode();
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(
                    ex.Message);

                Close();
            }
        }

        private void SetViewOnlyMode()
        {
            dgvReturnDetails.ReadOnly = true;

            txtRemarks.ReadOnly = true;

            btnSave.Enabled = false;

            btnSave.Visible = false;
        }


        private async Task LoadSaleAsync()
        {
            try
            {
                var result =
                    await _salesReturnService
                        .GetSaleForReturnAsync(_saleId);

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(
                        result.Message);

                    Close();
                    return;
                }

                _salesReturn =
                    result.Data;

                if (_salesReturn == null)
                {
                    MessageBoxHelper.ShowError(
                        "Unable to load sale.");

                    Close();
                    return;
                }

                await LoadReturnNumberAsync();

                PopulateHeader();

                ConfigureGrid();

                LoadDetails();

                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(
                    ex.Message);

                Close();
            }
        }

        private async Task LoadReturnNumberAsync()
        {
            var result =
                await _salesReturnService
                    .GenerateReturnNumberAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            lblReturnNo.Text =
                result.Data ?? string.Empty;
        }

        private void PopulateHeader()
        {
            if (_salesReturn == null)
                return;

            lblSaleNo.Text =
                _salesReturn.SaleNo;

            lblCustomer.Text =
                _salesReturn.CustomerName;

            lblReturnDate.Text =
                _salesReturn.ReturnDate
                    .ToString("dd-MM-yyyy");
        }

        private void ConfigureGrid()
        {
            dgvReturnDetails.AutoGenerateColumns = false;

            dgvReturnDetails.Columns.Clear();

            dgvReturnDetails.AllowUserToAddRows = false;
            dgvReturnDetails.AllowUserToDeleteRows = false;

            dgvReturnDetails.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvReturnDetails.MultiSelect = false;

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "ProductName",
                    HeaderText = "Product",
                    DataPropertyName =
                        nameof(
                            SalesReturnDetailDto.ProductName),
                    ReadOnly = true,
                    Width = 180
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "SoldQuantity",
                    HeaderText = "Sold Qty",
                    DataPropertyName =
                        nameof(
                            SalesReturnDetailDto.SoldQuantity),
                    ReadOnly = true
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "AlreadyReturnedQuantity",
                    HeaderText = "Already Returned",
                    DataPropertyName =
                        nameof(
                            SalesReturnDetailDto
                                .AlreadyReturnedQuantity),
                    ReadOnly = true
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "ReturnableQuantity",
                    HeaderText = "Returnable",
                    DataPropertyName =
                        nameof(
                            SalesReturnDetailDto
                                .ReturnableQuantity),
                    ReadOnly = true
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "ReturnQuantity",
                    HeaderText = "Return Qty",
                    DataPropertyName =
                        nameof(
                            SalesReturnDetailDto.ReturnQuantity),
                    ReadOnly = false
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "SellingPrice",
                    HeaderText = "Price",
                    DataPropertyName =
                        nameof(
                            SalesReturnDetailDto.SellingPrice),
                    ReadOnly = true
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "LineTotal",
                    HeaderText = "Amount",
                    DataPropertyName =
                        nameof(
                            SalesReturnDetailDto.LineTotal),
                    ReadOnly = true
                });
        }

        private void LoadDetails()
        {
            if (_salesReturn == null)
                return;

            dgvReturnDetails.DataSource =
                _salesReturn.Details;
        }

        private void dgvReturnDetails_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex < 0)
                return;

            if (dgvReturnDetails.Columns[e.ColumnIndex]
                .Name != "ReturnQuantity")
                return;

            CalculateRowTotal(e.RowIndex);

            CalculateTotal();
        }

        private void CalculateRowTotal(int rowIndex)
        {
            if (rowIndex < 0 ||
                rowIndex >= dgvReturnDetails.Rows.Count)
                return;

            var row =
                dgvReturnDetails.Rows[rowIndex];

            if (row.DataBoundItem
                is not SalesReturnDetailDto detail)
                return;

            decimal quantity =
                detail.ReturnQuantity;

            decimal price =
                detail.SellingPrice;

            detail.LineTotal =
                quantity * price;

            row.Cells["LineTotal"].Value =
                detail.LineTotal;
        }

        private void CalculateTotal()
        {
            if (_salesReturn == null)
                return;

            decimal total =
                _salesReturn.Details
                    .Sum(x => x.LineTotal);

            _salesReturn.TotalAmount =
                total;

            lblTotalAmount.Text =
                $"Total: {_currencyFormatter.CurrencySymbol}{" "}{total}";
        }

        private void CommitGridEdit()
        {
            if (dgvReturnDetails.IsCurrentCellInEditMode)
            {
                dgvReturnDetails.EndEdit();
            }
        }

        private bool ValidateForm()
        {
            if (_salesReturn == null)
            {
                MessageBoxHelper.ShowError(
                    "Sale information is not loaded.");

                return false;
            }

            CommitGridEdit();

            bool hasReturnQuantity =
                _salesReturn.Details.Any(
                    x => x.ReturnQuantity > 0);

            if (!hasReturnQuantity)
            {
                MessageBoxHelper.ShowError(
                    "Please enter at least one return quantity.");

                return false;
            }

            foreach (var detail in
                _salesReturn.Details)
            {
                if (detail.ReturnQuantity < 0)
                {
                    MessageBoxHelper.ShowError(
                        $"Return quantity for " +
                        $"{detail.ProductName} cannot be negative.");

                    return false;
                }

                if (detail.ReturnQuantity >
                    detail.ReturnableQuantity)
                {
                    MessageBoxHelper.ShowError(
                        $"Return quantity for " +
                        $"{detail.ProductName} cannot exceed " +
                        $"{detail.ReturnableQuantity:0.###}.");

                    return false;
                }
            }

            return true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            CommitGridEdit();

            if (_salesReturn == null)
                return;

            _salesReturn.Remarks =
                string.IsNullOrWhiteSpace(
                    txtRemarks.Text)
                    ? null
                    : txtRemarks.Text.Trim();

            CalculateTotal();

            btnSave.Enabled = false;

            try
            {
                var result =
                    await _salesReturnService
                        .AddAsync(_salesReturn);

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(
                        result.Message);

                    return;
                }

                MessageBoxHelper.ShowSuccess(
                    result.Message);

                Close();
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private void btnClose_Click(    object sender,    EventArgs e)
        {
            Close();
        }
    }
}
