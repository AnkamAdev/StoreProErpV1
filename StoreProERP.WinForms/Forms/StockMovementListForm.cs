using StoreProERP.Helpers;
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
    public partial class StockMovementListForm : Form
    {
        private readonly IProductService _productService;
        private readonly IStockMovementService _stockMovementService;

        public StockMovementListForm(
      IProductService productService,
      IStockMovementService stockMovementService)
        {
            InitializeComponent();

            _productService = productService;
            _stockMovementService = stockMovementService;
        }


        private async Task LoadProductsAsync()
        {
            var result =
                await _productService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            var products = result.Data
                .OrderBy(x => x.ProductName)
                .ToList();

            products.Insert(
                0,
                new ProductDto
                {
                    ProductId = 0,
                    ProductCode = "",
                    ProductName = "All Products"
                });

            cmbProduct.DataSource = products;

            cmbProduct.DisplayMember =
                nameof(ProductDto.ProductName);

            cmbProduct.ValueMember =
                nameof(ProductDto.ProductId);

            cmbProduct.SelectedIndex = 0;
        }

        private void LoadMovementTypes()
        {
            var items =
                new List<KeyValuePair<int, string>>
                {
            new(0, "All Movement Types"),

            new(
                (int)StockMovementType.Purchase,
                "Purchase"),

            new(
                (int)StockMovementType.PurchaseCancellation,
                "Purchase Cancellation"),

            new(
                (int)StockMovementType.Sale,
                "Sale"),

            new(
                (int)StockMovementType.SalesCancellation,
                "Sales Cancellation"),

            new(
                (int)StockMovementType.PurchaseReturn,
                "Purchase Return"),

            new(
                (int)StockMovementType.SalesReturn,
                "Sales Return")
                };

            cmbMovementType.DataSource = items;

            cmbMovementType.DisplayMember =
                "Value";

            cmbMovementType.ValueMember =
                "Key";

            cmbMovementType.SelectedIndex = 0;
        }

        private async Task LoadMovementsAsync()
        {
            var result =
                await _stockMovementService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            dgvStockMovements.DataSource =
                result.Data;

            ConfigureGrid();

            UpdateRecordCount();
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text =
                $"Total Records: {dgvStockMovements.Rows.Count}";
        }

        private async Task ApplySearchAsync()
        {
            int? productId = null;

            if (cmbProduct.SelectedValue != null &&
                int.TryParse(
                    cmbProduct.SelectedValue.ToString(),
                    out int selectedProductId) &&
                selectedProductId > 0)
            {
                productId = selectedProductId;
            }

            StockMovementType? movementType = null;

            if (cmbMovementType.SelectedValue != null &&
                int.TryParse(
                    cmbMovementType.SelectedValue.ToString(),
                    out int selectedMovementType) &&
                selectedMovementType > 0)
            {
                movementType =
                    (StockMovementType)selectedMovementType;
            }

            var search =
                new StockMovementSearchDto
                {
                    ProductId = productId,

                    FromDate =
                        dtpFromDate.Checked
                            ? dtpFromDate.Value.Date
                            : null,

                    ToDate =
                        dtpToDate.Checked
                            ? dtpToDate.Value.Date
                            : null,

                    MovementType =
                        movementType,

                    ReferenceNo =
                        string.IsNullOrWhiteSpace(
                            txtReferenceNo.Text)
                            ? null
                            : txtReferenceNo.Text.Trim()
                };

            var result =
                await _stockMovementService
                    .SearchAsync(search);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            dgvStockMovements.DataSource =
                result.Data;

            ConfigureGrid();

            UpdateRecordCount();
        }

        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(
                dgvStockMovements);

            if (dgvStockMovements.Columns.Count == 0)
                return;

            dgvStockMovements.Columns[
                nameof(StockMovementDto.StockMovementId)]
                .Visible = false;

            dgvStockMovements.Columns[
                nameof(StockMovementDto.ProductId)]
                .Visible = false;

            dgvStockMovements.Columns[
                nameof(StockMovementDto.ReferenceId)]
                .Visible = false;

            dgvStockMovements.Columns[
                nameof(StockMovementDto.ProductCode)]
                .HeaderText = "Product Code";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.ProductName)]
                .HeaderText = "Product";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.UnitName)]
                .HeaderText = "Unit";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.MovementDate)]
                .HeaderText = "Date";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.MovementType)]
                .HeaderText = "Movement";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.ReferenceNo)]
                .HeaderText = "Reference";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.QuantityIn)]
                .HeaderText = "Qty In";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.QuantityOut)]
                .HeaderText = "Qty Out";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.Balance)]
                .HeaderText = "Balance";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.Remarks)]
                .HeaderText = "Remarks";

            dgvStockMovements.Columns[
                nameof(StockMovementDto.CreatedDate)]
                .HeaderText = "Created";
        }

        private async void StockMovementListForm_Load(    object sender,    EventArgs e)
        {
            await LoadProductsAsync();

            LoadMovementTypes();

            await LoadMovementsAsync();
        }

        private async void btnSearch_Click(     object sender,     EventArgs e)
        {
            await ApplySearchAsync();
        }

        private async void btnReset_Click(            object sender,            EventArgs e)
        {
            cmbProduct.SelectedIndex = 0;
            cmbMovementType.SelectedIndex = 0;

            txtReferenceNo.Clear();

            dtpFromDate.Checked = false;
            dtpToDate.Checked = false;

            await LoadMovementsAsync();
        }

        private async void btnRefresh_Click(            object sender,            EventArgs e)
        {
            await ApplySearchAsync();
        }

    }
}
