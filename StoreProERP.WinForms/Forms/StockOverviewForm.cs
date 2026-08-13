using StoreProERP.Helpers;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.Products;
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
    public partial class StockOverviewForm : Form
    {
        private readonly IProductService _productService;

        private List<ProductDto> _allProducts = new();
        public StockOverviewForm(
            IProductService productService)
        {
            InitializeComponent();

            _productService = productService;

            dgvStock.AutoGenerateColumns = true;

        }

        private async void StockOverviewForm_Load(object sender, EventArgs e)
        {
            await LoadStockAsync();
        }

        private async Task LoadStockAsync()
        {
            try
            {
                var result =
                    await _productService.GetAllAsync();

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(
                        result.Message);

                    return;
                }

                _allProducts =
                    result.Data ?? new List<ProductDto>();

                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(
                    ex.Message);
            }
        }

        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(
                dgvStock);

            if (dgvStock.Columns.Count == 0)
                return;

            dgvStock.Columns[nameof(ProductDto.ProductId)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.CategoryId)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.BrandId)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.UnitId)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.ProductCode)]
                .HeaderText = "Code";

            dgvStock.Columns[nameof(ProductDto.ProductName)]
                .HeaderText = "Product";

            dgvStock.Columns[nameof(ProductDto.UnitName)]
                .HeaderText = "Unit";

            dgvStock.Columns[nameof(ProductDto.OpeningStock)]
                .HeaderText = "Opening Stock";

            dgvStock.Columns[nameof(ProductDto.CurrentStock)]
                .HeaderText = "Current Stock";

            dgvStock.Columns[nameof(ProductDto.ReorderLevel)]
                .HeaderText = "Reorder Level";

            dgvStock.Columns[nameof(ProductDto.CategoryName)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.BrandName)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.Barcode)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.PurchasePrice)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.SellingPrice)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.Description)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.ImagePath)]
                .Visible = false;

            dgvStock.Columns[nameof(ProductDto.IsActive)]
                .Visible = false;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            string search =
                txtSearch.Text.Trim();

            List<ProductDto> filteredProducts;

            if (string.IsNullOrWhiteSpace(search))
            {
                filteredProducts =
                    _allProducts.ToList();
            }
            else
            {
                filteredProducts =
                    _allProducts
                        .Where(x =>
                            x.ProductCode.Contains(
                                search,
                                StringComparison.OrdinalIgnoreCase)
                            ||
                            x.ProductName.Contains(
                                search,
                                StringComparison.OrdinalIgnoreCase))
                        .ToList();
            }

            dgvStock.DataSource = null;
            dgvStock.DataSource = filteredProducts;

            ConfigureGrid();
            UpdateSummary();
        }

        private async void btnRefresh_Click(    object? sender,    EventArgs e)
        {
            await LoadStockAsync();
        }

        private void UpdateSummary()
        {
            int totalProducts =
                dgvStock.Rows.Count;

            int lowStockCount = 0;

            foreach (DataGridViewRow row in dgvStock.Rows)
            {
                if (row.IsNewRow)
                    continue;

                decimal currentStock =
                    Convert.ToDecimal(
                        row.Cells[
                            nameof(ProductDto.CurrentStock)]
                        .Value);

                decimal reorderLevel =
                    Convert.ToDecimal(
                        row.Cells[
                            nameof(ProductDto.ReorderLevel)]
                        .Value);

                if (currentStock <= reorderLevel)
                    lowStockCount++;
            }

            lblProductCount.Text =
                $"Products: {totalProducts}";

            lblLowStock.Text =
                $"Low Stock: {lowStockCount}";
        }

        private void dgvStock_CellFormatting(    object? sender,    DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvStock.Rows[e.RowIndex].IsNewRow)
                return;

            if (!dgvStock.Columns.Contains(
                nameof(ProductDto.CurrentStock)))
                return;

            if (!dgvStock.Columns.Contains(
                nameof(ProductDto.ReorderLevel)))
                return;

            decimal currentStock =
                Convert.ToDecimal(
                    dgvStock.Rows[e.RowIndex]
                        .Cells[
                            nameof(ProductDto.CurrentStock)]
                        .Value);

            decimal reorderLevel =
                Convert.ToDecimal(
                    dgvStock.Rows[e.RowIndex]
                        .Cells[
                            nameof(ProductDto.ReorderLevel)]
                        .Value);

            if (currentStock <= reorderLevel)
            {
                dgvStock.Rows[e.RowIndex]
                    .DefaultCellStyle.Font =
                    new Font(
                        dgvStock.Font,
                        FontStyle.Bold);
            }
        }
    }
}
