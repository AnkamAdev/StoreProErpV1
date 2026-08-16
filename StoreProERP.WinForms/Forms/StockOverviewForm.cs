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

        private List<ProductDto> _products = new();

        public StockOverviewForm(
            IProductService productService)
        {
            InitializeComponent();

            _productService = productService;
        }

        private async Task LoadStockAsync()
        {
            var result =
                await _productService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            _products =
                result.Data.ToList();

            dgvStockOverview.DataSource = _products;

            ConfigureGrid();
            ApplyStockStatus();
            UpdateRecordCount();
        }

        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(
                dgvStockOverview);

            if (dgvStockOverview.Columns.Count == 0)
                return;

            dgvStockOverview.Columns[
                nameof(ProductDto.ProductId)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.CategoryId)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.BrandId)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.UnitId)]
                .Visible = false;


            dgvStockOverview.Columns[
                nameof(ProductDto.Barcode)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.PurchasePrice)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.SellingPrice)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.Description)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.ImagePath)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.IsActive)]
                .Visible = false;

            dgvStockOverview.Columns[
                nameof(ProductDto.ProductCode)]
                .HeaderText = "Code";

            dgvStockOverview.Columns[
                nameof(ProductDto.ProductName)]
                .HeaderText = "Product";

            dgvStockOverview.Columns[
                nameof(ProductDto.CategoryName)]
                .HeaderText = "Category";

            dgvStockOverview.Columns[
                nameof(ProductDto.BrandName)]
                .HeaderText = "Brand";

            dgvStockOverview.Columns[
                nameof(ProductDto.UnitName)]
                .HeaderText = "Unit";

            dgvStockOverview.Columns[
                nameof(ProductDto.CurrentStock)]
                .HeaderText = "Current Stock";

            dgvStockOverview.Columns[
                nameof(ProductDto.ReorderLevel)]
                .HeaderText = "Reorder Level";

            // Hide fields that aren't relevant to this screen
            dgvStockOverview.Columns[
                nameof(ProductDto.OpeningStock)]
                .Visible = false;

            if (!dgvStockOverview.Columns.Contains("StockStatus"))
            {
                dgvStockOverview.Columns.Add("StockStatus", "Status");
            }

        }

        private void ApplySearch()
        {
            string search =
                txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(search))
            {
                dgvStockOverview.DataSource =
                    _products;

                ConfigureGrid();
                ApplyStockStatus();
                UpdateRecordCount();

                return;
            }

            var filtered =
                _products
                    .Where(x =>
                        x.ProductCode.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.ProductName.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.CategoryName.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.BrandName.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

            dgvStockOverview.DataSource =
                filtered;

            ConfigureGrid();
            ApplyStockStatus();
            UpdateRecordCount();
        }


        private void UpdateRecordCount()
        {
            lblRecordCount.Text =
                $"Total Products: " +
                $"{dgvStockOverview.Rows.Count}";
        }

        private string GetStockStatus(    decimal currentStock,    decimal reorderLevel)
        {
            if (currentStock <= 0)
                return "Out of Stock";

            if (currentStock <= reorderLevel)
                return "Reorder";

            return "In Stock";
        }

        private void ApplyStockStatus()
        {
            foreach (DataGridViewRow row
                in dgvStockOverview.Rows)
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

                row.Cells["StockStatus"].Value =
                    GetStockStatus(
                        currentStock,
                        reorderLevel);
            }
        }

        private async void StockOverviewForm_Load(object sender, EventArgs e)
        {
            await LoadStockAsync();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplySearch();
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();

            ApplySearch();
        }


        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadStockAsync();

            ApplySearch();
        }

        /// <summary>
        /// //////
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param> 


        private void dgvStockOverview_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvStockOverview.Rows[e.RowIndex].IsNewRow)
                return;

            if (!dgvStockOverview.Columns.Contains(
                nameof(ProductDto.CurrentStock)))
                return;

            if (!dgvStockOverview.Columns.Contains(
                nameof(ProductDto.ReorderLevel)))
                return;

            decimal currentStock =
                Convert.ToDecimal(
                    dgvStockOverview.Rows[e.RowIndex]
                        .Cells[
                            nameof(ProductDto.CurrentStock)]
                        .Value);

            decimal reorderLevel =
                Convert.ToDecimal(
                    dgvStockOverview.Rows[e.RowIndex]
                        .Cells[
                            nameof(ProductDto.ReorderLevel)]
                        .Value);

            if (currentStock <= reorderLevel)
            {
                dgvStockOverview.Rows[e.RowIndex]
                    .DefaultCellStyle.Font =
                    new Font(
                        dgvStockOverview.Font,
                        FontStyle.Bold);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }
    }
}
