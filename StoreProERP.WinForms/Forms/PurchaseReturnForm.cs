using StoreProERP.Helpers;
using StoreProERP.Infrastructure.Configuration;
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
    public partial class PurchaseReturnForm : Form
    {

        private readonly IPurchaseReturnService    _purchaseReturnService;

        private readonly ICurrencyFormatter _currencyFormatter;

        private int _purchaseId;

        private int _purchaseReturnId;

        private bool _isViewMode;

        private PurchaseReturnDto? _purchaseReturn;


        public PurchaseReturnForm(     IPurchaseReturnService purchaseReturnService, ICurrencyFormatter currencyFormatter)
        {
            InitializeComponent();

            _purchaseReturnService =   purchaseReturnService;

            _currencyFormatter = currencyFormatter;
        }

        public void InitializeForReturn(int purchaseId)
        {
            _purchaseId = purchaseId;

            _purchaseReturnId = 0;

            _isViewMode = false;
        }

        public void InitializeForView(    int purchaseReturnId)
        {
            _purchaseReturnId = purchaseReturnId;

            _purchaseId = 0;

            _isViewMode = true;
        }


        private async void PurchaseReturnForm_Load(    object sender,    EventArgs e)
        {
            if (_isViewMode)
            {
                if (_purchaseReturnId <= 0)
                {
                    MessageBoxHelper.ShowError(
                        "Invalid purchase return.");

                    BeginInvoke(new Action(Close));
                    return;
                }

                await LoadReturnForViewAsync();

                return;
            }

            if (_purchaseId <= 0)
            {
                MessageBoxHelper.ShowError(
                    "Invalid purchase.");

                BeginInvoke(new Action(Close));
                return;
            }

            await LoadPurchaseAsync();
        }

        private async Task LoadPurchaseAsync()
        {
            try
            {
                var result =
                    await _purchaseReturnService
                        .GetPurchaseForReturnAsync(
                            _purchaseId);

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(
                        result.Message);

                    Close();
                    return;
                }

                _purchaseReturn =
                    result.Data;

                if (_purchaseReturn == null)
                {
                    MessageBoxHelper.ShowError(
                        "Unable to load purchase.");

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
                await _purchaseReturnService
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
            if (_purchaseReturn == null)
                return;

            lblPurchaseNo.Text =
                _purchaseReturn.PurchaseNo;

            lblSupplier.Text =
                _purchaseReturn.SupplierName;

            lblReturnDate.Text =
                _purchaseReturn.ReturnDate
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
                            PurchaseReturnDetailDto
                                .ProductName),
                    ReadOnly = true,
                    Width = 180
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "PurchasedQuantity",
                    HeaderText = "Purchased",
                    DataPropertyName =
                        nameof(
                            PurchaseReturnDetailDto
                                .PurchasedQuantity),
                    ReadOnly = true
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "AlreadyReturnedQuantity",
                    HeaderText = "Returned",
                    DataPropertyName =
                        nameof(
                            PurchaseReturnDetailDto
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
                            PurchaseReturnDetailDto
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
                            PurchaseReturnDetailDto
                                .ReturnQuantity),
                    ReadOnly = false
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "PurchasePrice",
                    HeaderText = "Purchase Price",
                    DataPropertyName =
                        nameof(
                            PurchaseReturnDetailDto
                                .PurchasePrice),
                    ReadOnly = true
                });

            dgvReturnDetails.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "LineTotal",
                    HeaderText = "Amount",
                    DataPropertyName =
                        nameof(
                            PurchaseReturnDetailDto
                                .LineTotal),
                    ReadOnly = true
                });
        }

        private void LoadDetails()
        {
            if (_purchaseReturn == null)
                return;

            dgvReturnDetails.DataSource =
                _purchaseReturn.Details;
        }

        private void CalculateRowTotal(    int rowIndex)
        {
            if (rowIndex < 0 ||
                rowIndex >= dgvReturnDetails.Rows.Count)
                return;

            var row =
                dgvReturnDetails.Rows[rowIndex];

            if (row.DataBoundItem
                is not PurchaseReturnDetailDto detail)
                return;

            detail.LineTotal =
                detail.ReturnQuantity *
                detail.PurchasePrice;

            row.Cells["LineTotal"].Value =
                detail.LineTotal;
        }

        private void dgvReturnDetails_CellValueChanged(    object? sender,    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex < 0)
                return;

            if (dgvReturnDetails
                .Columns[e.ColumnIndex]
                .Name != "ReturnQuantity")
                return;

            CalculateRowTotal(e.RowIndex);

            CalculateTotal();
        }

        private void CalculateTotal()
        {
            if (_purchaseReturn == null)
                return;

            decimal total =
                _purchaseReturn.Details
                    .Sum(x => x.LineTotal);

            _purchaseReturn.TotalAmount =  total;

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
            if (_purchaseReturn == null)
            {
                MessageBoxHelper.ShowError(
                    "Purchase information is not loaded.");

                return false;
            }

            CommitGridEdit();

            bool hasReturnQuantity =
                _purchaseReturn.Details.Any(
                    x => x.ReturnQuantity > 0);

            if (!hasReturnQuantity)
            {
                MessageBoxHelper.ShowError(
                    "Please enter at least one return quantity.");

                return false;
            }

            foreach (var detail in
                _purchaseReturn.Details)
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

        private async void btnSave_Click(    object sender,    EventArgs e)
        {
            if (!ValidateForm())
                return;

            CommitGridEdit();

            if (_purchaseReturn == null)
                return;

            _purchaseReturn.Remarks =
                string.IsNullOrWhiteSpace(
                    txtRemarks.Text)
                    ? null
                    : txtRemarks.Text.Trim();

            CalculateTotal();

            btnSave.Enabled = false;

            try
            {
                var result =
                    await _purchaseReturnService
                        .AddAsync(_purchaseReturn);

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


        private async Task LoadReturnForViewAsync()
        {
            var result =
                await _purchaseReturnService
                    .GetByIdAsync(_purchaseReturnId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                BeginInvoke(new Action(Close));

                return;
            }

            _purchaseReturn = result.Data;

            if (_purchaseReturn == null)
            {
                MessageBoxHelper.ShowError(
                    "Purchase return not found.");

                BeginInvoke(new Action(Close));

                return;
            }

            PopulateViewMode();

            ConfigureGrid();

            LoadDetails();

            CalculateTotal();
        }

        private void PopulateViewMode()
        {
            if (_purchaseReturn == null)
                return;

            lblReturnNo.Text =
                _purchaseReturn.ReturnNo;

            lblPurchaseNo.Text =
                _purchaseReturn.PurchaseNo;

            lblSupplier.Text =
                _purchaseReturn.SupplierName;

            lblReturnDate.Text =
                _purchaseReturn.ReturnDate
                    .ToString("dd-MM-yyyy");

            txtRemarks.Text =
                _purchaseReturn.Remarks ?? string.Empty;

            txtRemarks.ReadOnly = true;

            dgvReturnDetails.ReadOnly = true;

            btnSave.Visible = false;

            btnClose.Text = "Close";
        }

    }
}
