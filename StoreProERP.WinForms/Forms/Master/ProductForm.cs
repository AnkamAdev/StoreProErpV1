using StoreProERP.Forms.Common;
using StoreProERP.Helpers;
using StoreProERP.Infrastructure.Helpers;
using StoreProERP.Services.Categories;
using StoreProERP.Services.DTOs.Products;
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

namespace StoreProERP.Forms.Master
{
    public partial class ProductForm : BaseForm
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        private List<ProductDto> _products = new();

        private int _selectedProductId;

        private string? _selectedImageFile;

        public ProductForm(
            IProductService productService,
            ICategoryService categoryService)
        {
            InitializeComponent();

            _productService = productService;
            _categoryService = categoryService;
        }

        private void grpBoxProductInformation_Enter(object sender, EventArgs e)
        {

        }
        private async Task LoadCategoriesAsync()
        {
            var categories = await _categoryService.GetLookupAsync();

            cmbCategory.DataSource = categories;

            cmbCategory.DisplayMember = "Name";

            cmbCategory.ValueMember = "Id";

            cmbCategory.SelectedIndex = -1;
        }

        private async Task LoadProductsAsync()
        {
            var result = await _productService.GetAllAsync();

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            _products = result.Data ?? new List<ProductDto>();

            dgvProducts.DataSource = null;
            dgvProducts.DataSource = _products;

            dgvProducts.ClearSelection();

            UpdateRecordCount();
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text =
                $"Showing {dgvProducts.Rows.Count} of {_products.Count} products";
        }

        private void ResetForm()
        {
            _selectedProductId = 0;

            txtProductCode.Text = string.Empty;

            txtProductName.Clear();

            cmbCategory.SelectedIndex = -1;

            txtBarcode.Clear();

            nudPurchasePrice.Value = 0;

            nudSellingPrice.Value = 0;

            nudReorderLevel.Value = 0;

            txtCurrentStock.Text = "0.00";

            chkIsActive.Checked = true;

            txtSearch.Clear();

            dgvProducts.ClearSelection();

            UpdateButtonStates();

            txtImagePath.Clear();

            picProduct.Image = null;

            txtProductName.Focus();
        }

        private void UpdateButtonStates()
        {
            bool editing = _selectedProductId > 0;

            btnSave.Enabled = !editing;

            btnUpdate.Enabled = editing;

            btnDelete.Enabled = editing;

            btnNew.Enabled = editing;
        }

        private async void ProductForm_Load(object sender, EventArgs e)
        {
            await LoadCategoriesAsync();

            await LoadProductsAsync();

            ResetForm();

            await LoadNextProductCodeAsync();
        }

        private ProductDto BuildProductDto()
        {
            return new ProductDto
            {
                ProductId = _selectedProductId,

                ProductCode = txtProductCode.Text,

                ProductName = txtProductName.Text.Trim(),

                CategoryId = cmbCategory.SelectedValue == null
                                ? 0
                                : (int)cmbCategory.SelectedValue,

                Barcode = txtBarcode.Text.Trim(),

                PurchasePrice = nudPurchasePrice.Value,

                SellingPrice = nudSellingPrice.Value,

                ReorderLevel = (int)nudReorderLevel.Value,

                CurrentStock = decimal.TryParse(txtCurrentStock.Text, out var stock)
                    ? stock
                    : 0m,

                IsActive = chkIsActive.Checked,
                ImagePath = txtImagePath.Text
            };
        }

        private void PopulateForm(ProductDto dto)
        {
            _selectedProductId = dto.ProductId;

            txtProductCode.Text = dto.ProductCode;

            txtProductName.Text = dto.ProductName;

            cmbCategory.SelectedValue = dto.CategoryId;

            txtBarcode.Text = dto.Barcode;

            nudPurchasePrice.Value = dto.PurchasePrice;

            nudSellingPrice.Value = dto.SellingPrice;

            nudReorderLevel.Value = dto.ReorderLevel;

            txtCurrentStock.Text = dto.CurrentStock.ToString("0.00");

            chkIsActive.Checked = dto.IsActive;

            txtImagePath.Text = dto.ImagePath;

            _selectedImageFile = null;

            if (!string.IsNullOrWhiteSpace(dto.ImagePath))
            {
                string fullPath =
                    ImageStorageHelper.GetFullImagePath(dto.ImagePath);

                if (File.Exists(fullPath))
                {
                   
                    picProduct.Image = LoadImage(fullPath);
                }
                else
                {
                    picProduct.Image = null;
                }
            }
            else
            {
                picProduct.Image = null;
            }
            //ConfigureProductGrid();
            UpdateButtonStates();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var dto = (ProductDto)dgvProducts.Rows[e.RowIndex].DataBoundItem;

            PopulateForm(dto);
        }

        private bool ValidateInput()
        {
            if (!ValidateRequired(txtProductName, "Product Name"))
                return false;

            if (cmbCategory.SelectedIndex < 0)
            {
                ShowError("Please select a category.");
                cmbCategory.Focus();
                return false;
            }

            if (nudPurchasePrice.Value < 0)
            {
                ShowError("Purchase Price cannot be negative.");
                nudPurchasePrice.Focus();
                return false;
            }

            if (nudSellingPrice.Value < nudPurchasePrice.Value)
            {
                ShowError("Selling Price cannot be less than Purchase Price.");
                nudSellingPrice.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                ShowError("Product Name is required.");
                txtProductName.Focus();
                return false;
            }

            if (nudSellingPrice.Value == 0)
            {
                ShowError("Selling Price must be greater than zero.");
                nudSellingPrice.Focus();
                return false;
            }

            return true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var dto = BuildProductDto();
                if (!string.IsNullOrWhiteSpace(_selectedImageFile))
                {
                    dto.ImagePath =
                        ImageStorageHelper.SaveProductImage(
                            _selectedImageFile,
                            txtProductCode.Text);
                }

                var result = await _productService.AddAsync(dto);

                if (!result.Success)
                {
                    ShowError(result.Message);
                    return;
                }

                ShowSuccess(result.Message);

                await RefreshFormAsync();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private async Task RefreshFormAsync()
        {
            await LoadProductsAsync();

            ResetForm();

            await LoadNextProductCodeAsync();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshFormAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async Task LoadNextProductCodeAsync()
        {
            txtProductCode.Text = await _productService.GetNextProductCodeAsync();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var dto = BuildProductDto();

                if (!string.IsNullOrWhiteSpace(_selectedImageFile))
                {
                    dto.ImagePath =
                        ImageStorageHelper.SaveProductImage(
                            _selectedImageFile,
                            txtProductCode.Text);
                }

                var result = await _productService.UpdateAsync(dto);

                if (!result.Success)
                {
                    ShowError(result.Message);
                    return;
                }

                ShowSuccess(result.Message);

                await RefreshFormAsync();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == 0)
                return;

            if (!ShowConfirm(
                "Do you want to deactivate this product?"))
                return;

            try
            {
                var result = await _productService
                    .DeactivateAsync(_selectedProductId);

                if (!result.Success)
                {
                    ShowError(result.Message);
                    return;
                }

                ShowSuccess(result.Message);

                await RefreshFormAsync();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void SearchProducts()
        {
            string search = txtSearch.Text.Trim();

            IEnumerable<ProductDto> filtered = _products;

            if (!string.IsNullOrWhiteSpace(search))
            {
                filtered = _products.Where(p =>

                    p.ProductCode.Contains(search,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    p.ProductName.Contains(search,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    (!string.IsNullOrWhiteSpace(p.Barcode) &&
                     p.Barcode.Contains(search,
                         StringComparison.OrdinalIgnoreCase))

                    ||

                    p.CategoryName.Contains(search,
                        StringComparison.OrdinalIgnoreCase));
            }

            dgvProducts.DataSource = null;

            dgvProducts.DataSource = filtered.ToList();

            dgvProducts.ClearSelection();

            UpdateRecordCount();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchProducts();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new();

            dialog.Filter =
                "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            _selectedImageFile = dialog.FileName;

            picProduct.Image = Image.FromFile(dialog.FileName);
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            _selectedImageFile = null;

            picProduct.Image?.Dispose();
            picProduct.Image = null;
        }

        private Image? LoadImage(string imagePath)
        {
            if (!File.Exists(imagePath))
                return null;

            byte[] bytes = File.ReadAllBytes(imagePath);

            using var ms = new MemoryStream(bytes);

            return Image.FromStream(ms);
        }

        private void ConfigureProductGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(dgvProducts);

            DataGridViewHelper.HideColumns(
                dgvProducts,
                "ProductId",
                "CategoryId",
                "ImagePath");

            DataGridViewHelper.SetHeaderText(
                dgvProducts,
                new Dictionary<string, string>
                {
            { "ProductCode", "Code" },
            { "ProductName", "Product" },
            { "SellingPrice", "Price" }
                });

            DataGridViewHelper.FormatCurrencyColumns(
                dgvProducts,
                "PurchasePrice",
                "SellingPrice");
        }
    }
}
