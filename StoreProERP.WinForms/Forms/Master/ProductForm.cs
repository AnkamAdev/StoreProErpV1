using StoreProERP.Data.Entities;
using StoreProERP.Forms.Common;
using StoreProERP.Helpers;
using StoreProERP.Infrastructure.Helpers;
using StoreProERP.Services.Brands;
using StoreProERP.Services.Categories;
using StoreProERP.Services.DTOs;
using StoreProERP.Services.DTOs.Categories;
using StoreProERP.Services.Implementations;
using StoreProERP.Services.Interfaces;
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

        private string? _imagePath;

        private readonly IBrandService _brandService;

        private readonly IUnitService _unitService;

        private readonly BindingSource _bindingSource = new();

        public ProductForm(
                            IProductService productService,
                            ICategoryService categoryService,
                            IBrandService brandService,
                            IUnitService unitService)
        {
            InitializeComponent();

            _productService = productService;
            _categoryService = categoryService;
            _brandService = brandService;
            _unitService = unitService;

            txtPurchasePrice.KeyPress += InputValidationHelper.AllowDecimalOnly;
            txtSellingPrice.KeyPress += InputValidationHelper.AllowDecimalOnly;
            txtOpeningStock.KeyPress += InputValidationHelper.AllowDecimalOnly;
            txtReorderLevel.KeyPress += InputValidationHelper.AllowDecimalOnly;

            txtPurchasePrice.Leave += (_, _) =>
                 InputValidationHelper.FormatDecimal(txtPurchasePrice);

            txtSellingPrice.Leave += (_, _) =>
                InputValidationHelper.FormatDecimal(txtSellingPrice);

            txtOpeningStock.Leave += (_, _) =>
                InputValidationHelper.FormatDecimal(txtOpeningStock, 3);

            txtReorderLevel.Leave += (_, _) =>
                InputValidationHelper.FormatDecimal(txtReorderLevel, 3);
        }

        private void grpBoxProductInformation_Enter(object sender, EventArgs e)
        {

        }
        private async Task LoadCategoriesAsync()
        {
            var result = await _categoryService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            ComboBoxHelper.Bind(
                cmbCategory,
                result.Data,
                nameof(CategoryDto.CategoryName),
                nameof(CategoryDto.CategoryId));
        }

        private async Task LoadBrandsAsync()
        {
            var result = await _brandService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            ComboBoxHelper.Bind(
                cmbBrand,
                result.Data,
                nameof(BrandDto.BrandName),
                nameof(BrandDto.BrandId));
        }

        private async Task LoadUnitsAsync()
        {
            var result = await _unitService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            ComboBoxHelper.Bind(
                cmbUnit,
                result.Data,
                nameof(UnitDto.UnitName),
                nameof(UnitDto.UnitId));
        }
        private async Task LoadLookupsAsync()
        {
            await LoadCategoriesAsync();

            await LoadBrandsAsync();

            await LoadUnitsAsync();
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

            _bindingSource.DataSource = _products;

            dgvProducts.DataSource = _bindingSource;

            ConfigureGrid();

            UpdateRecordCount();
        }
        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(dgvProducts);

            dgvProducts.Columns[nameof(ProductDto.ProductId)].Visible = false;

            dgvProducts.Columns[nameof(ProductDto.ImagePath)].Visible = false;

            dgvProducts.Columns[nameof(ProductDto.Description)].Visible = false;

            dgvProducts.Columns[nameof(ProductDto.CategoryId)].Visible = false;

            dgvProducts.Columns[nameof(ProductDto.BrandId)].Visible = false;

            dgvProducts.Columns[nameof(ProductDto.UnitId)].Visible = false;

            dgvProducts.Columns[nameof(ProductDto.OpeningStock)].Visible = false;

            dgvProducts.Columns[nameof(ProductDto.Barcode)].Visible = false;
            dgvProducts.Columns[nameof(ProductDto.ProductCode)].HeaderText = "Code";

            dgvProducts.Columns[nameof(ProductDto.ProductName)].HeaderText = "Product";

            dgvProducts.Columns[nameof(ProductDto.CategoryName)].HeaderText = "Category";

            dgvProducts.Columns[nameof(ProductDto.BrandName)].HeaderText = "Brand";

            dgvProducts.Columns[nameof(ProductDto.UnitName)].HeaderText = "Unit";

            dgvProducts.Columns[nameof(ProductDto.PurchasePrice)].HeaderText = "Purchase";

            dgvProducts.Columns[nameof(ProductDto.SellingPrice)].HeaderText = "Selling";

            dgvProducts.Columns[nameof(ProductDto.CurrentStock)].HeaderText = "Stock";

            dgvProducts.Columns[nameof(ProductDto.ReorderLevel)].HeaderText = "Reorder";

            DataGridViewHelper.FormatBooleanColumn(
                dgvProducts,
                nameof(ProductDto.IsActive));
        }
        private void UpdateRecordCount()
        {
            lblRecordCount.Text = $"Records : {_bindingSource.Count}";
        }

        private async Task ResetForm()
        {
            _selectedProductId = 0;

            _imagePath = null;

            txtProductCode.Text = await _productService.GenerateProductCodeAsync();

            txtProductName.Clear();

            txtBarcode.Clear();

            txtPurchasePrice.Text = "0.00";

            txtSellingPrice.Text = "0.00";

            txtOpeningStock.Text = "0.000";

            txtCurrentStock.Text = "0.000";

            txtReorderLevel.Text = "0.000";

            txtDescription.Clear();

            chkIsActive.Checked = true;

            ComboBoxHelper.SelectFirst(cmbCategory);

            ComboBoxHelper.SelectFirst(cmbBrand);

            ComboBoxHelper.SelectFirst(cmbUnit);

            //picProductImage.Image = null;
            ImageHelper.ClearImage(picProductImage);
            FormStateHelper.SetNewMode(
                btnSave,
                btnUpdate,
                btnDelete);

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
            await LoadLookupsAsync();

            await LoadProductsAsync();

            await ResetForm();
        }

        private ProductDto BuildProductDto()
        {
            return new ProductDto
            {
                ProductId = _selectedProductId,

                ProductCode = txtProductCode.Text.Trim(),

                ProductName = txtProductName.Text.Trim(),

                CategoryId = ComboBoxHelper.GetSelectedInt(cmbCategory),

                BrandId = ComboBoxHelper.GetSelectedInt(cmbBrand),

                UnitId = ComboBoxHelper.GetSelectedInt(cmbUnit),

                Barcode = string.IsNullOrWhiteSpace(txtBarcode.Text)
                            ? null
                            : txtBarcode.Text.Trim(),

                PurchasePrice = InputValidationHelper.GetDecimalValue(txtPurchasePrice),

                SellingPrice = InputValidationHelper.GetDecimalValue(txtSellingPrice),

                OpeningStock = InputValidationHelper.GetDecimalValue(txtOpeningStock),

                CurrentStock = InputValidationHelper.GetDecimalValue(txtCurrentStock),

                ReorderLevel = InputValidationHelper.GetDecimalValue(txtReorderLevel),

                Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                                ? null
                                : txtDescription.Text.Trim(),

                ImagePath = _imagePath,

                IsActive = chkIsActive.Checked
            };
        }

        private void PopulateForm(ProductDto dto)
        {
            _selectedProductId = dto.ProductId;

            txtProductCode.Text = dto.ProductCode;

            txtProductName.Text = dto.ProductName;

            cmbCategory.SelectedValue = dto.CategoryId;

            txtBarcode.Text = dto.Barcode;

            txtPurchasePrice.Text = dto.PurchasePrice.ToString("0.00");

            txtSellingPrice.Text = dto.SellingPrice.ToString("0.00");

            txtReorderLevel.Text = dto.ReorderLevel.ToString("0.00");

            txtCurrentStock.Text = dto.CurrentStock.ToString("0.00");

            chkIsActive.Checked = dto.IsActive;

            _imagePath = dto.ImagePath;

            if (!string.IsNullOrWhiteSpace(dto.ImagePath))
            {
                string fullPath =
                    ImageStorageHelper.GetFullImagePath(dto.ImagePath);

                if (File.Exists(fullPath))
                {

                    picProductImage.Image = LoadImage(fullPath);
                }
                else
                {
                    picProductImage.Image = null;
                }
            }
            else
            {
                picProductImage.Image = null;
            }
            //ConfigureProductGrid();
            UpdateButtonStates();
        }

        //private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex < 0)
        //        return;

        //    var dto = (ProductDto)dgvProducts.Rows[e.RowIndex].DataBoundItem;

        //    PopulateForm(dto);
        //}

        private async void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int productId = Convert.ToInt32(
                dgvProducts.Rows[e.RowIndex]
                           .Cells[nameof(ProductDto.ProductId)]
                           .Value);

            await LoadProductForEdit(productId);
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

            if (InputValidationHelper.GetDecimalValue(txtPurchasePrice) < 0)
            {
                ShowError("Purchase Price cannot be negative.");
                txtPurchasePrice.Focus();
                return false;
            }

            if (InputValidationHelper.GetDecimalValue(txtSellingPrice) < InputValidationHelper.GetDecimalValue(txtPurchasePrice))
            {
                ShowError("Selling Price cannot be less than Purchase Price.");
                txtSellingPrice.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                ShowError("Product Name is required.");
                txtProductName.Focus();
                return false;
            }

            if (InputValidationHelper.GetDecimalValue(txtSellingPrice) == 0)
            {
                ShowError("Selling Price must be greater than zero.");
                txtSellingPrice.Focus();
                return false;
            }

            return true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var dto = BuildProductDto();

            var result = await _productService.AddAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadProductsAsync();

            await ResetForm();
        }

        private async Task RefreshFormAsync()
        {
            await LoadProductsAsync();

            await ResetForm();

            //await LoadNextProductCodeAsync();
        }

        private async void btnNew_Click(object sender, EventArgs e)
        {
            await ResetForm();
        }

        //private async void btnRefresh_Click(object sender, EventArgs e)
        //{
        //    await RefreshFormAsync();
        //}

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadProductsAsync();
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
            if (_selectedProductId == 0)
            {
                MessageBoxHelper.ShowWarning("Please select a Product.");
                return;
            }

            if (!ValidateForm())
                return;

            var dto = BuildProductDto();

            var result = await _productService.UpdateAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadProductsAsync();

            await ResetForm();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == 0)
            {
                MessageBoxHelper.ShowWarning("Please select a Product.");
                return;
            }

            if (!MessageBoxHelper.Confirm("Deactivate this Product?"))
                return;

            var result = await _productService.DeactivateAsync(_selectedProductId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadProductsAsync();

            await ResetForm();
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

                     p.BrandName.Contains(search,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    p.CategoryName.Contains(search,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            _bindingSource.DataSource = filtered;

            UpdateRecordCount();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchProducts();
        }
        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim().ToLower();

            var filtered = _products.Where(x =>

                x.ProductCode.ToLower().Contains(search)

                || x.ProductName.ToLower().Contains(search)

                || x.CategoryName.ToLower().Contains(search)

                || x.BrandName.ToLower().Contains(search)

                || x.Barcode!.ToLower().Contains(search)

            ).ToList();

            _bindingSource.DataSource = filtered;

            UpdateRecordCount();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            string? path =
        ImageHelper.BrowseImage(picProductImage);

            if (!string.IsNullOrWhiteSpace(path))
            {
                _imagePath = path;
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            _imagePath = null;

            ImageHelper.ClearImage(picProductImage);

            _imagePath = null;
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

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBoxHelper.ShowWarning("Product Name is required.");
                txtProductName.Focus();
                return false;
            }

            if (ComboBoxHelper.GetSelectedInt(cmbCategory) <= 0)
            {
                MessageBoxHelper.ShowWarning("Please select a Category.");
                cmbCategory.Focus();
                return false;
            }

            if (ComboBoxHelper.GetSelectedInt(cmbBrand) <= 0)
            {
                MessageBoxHelper.ShowWarning("Please select a Brand.");
                cmbBrand.Focus();
                return false;
            }

            if (ComboBoxHelper.GetSelectedInt(cmbUnit) <= 0)
            {
                MessageBoxHelper.ShowWarning("Please select a Unit.");
                cmbUnit.Focus();
                return false;
            }

            if (!InputValidationHelper.ValidateDecimal(txtPurchasePrice, "Purchase Price"))
                return false;

            if (!InputValidationHelper.ValidateDecimal(txtSellingPrice, "Selling Price"))
                return false;

            if (!InputValidationHelper.ValidateDecimal(txtOpeningStock, "Opening Stock"))
                return false;

            if (!InputValidationHelper.ValidateDecimal(txtReorderLevel, "Reorder Level"))
                return false;

            decimal purchasePrice = InputValidationHelper.GetDecimalValue(txtPurchasePrice);
            decimal sellingPrice = InputValidationHelper.GetDecimalValue(txtSellingPrice);

            if (sellingPrice < purchasePrice)
            {
                if (!MessageBoxHelper.Confirm(
                    "Selling Price is less than Purchase Price.\n\nDo you want to continue?"))
                {
                    txtSellingPrice.Focus();
                    return false;
                }
            }

            return true;
        }

        private async Task LoadProductForEdit(int productId)
        {
            var result = await _productService.GetByIdAsync(productId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            var product = result.Data;

            _selectedProductId = product.ProductId;

            txtProductCode.Text = product.ProductCode;

            txtProductName.Text = product.ProductName;

            ComboBoxHelper.SetSelectedValue(cmbCategory, product.CategoryId);

            ComboBoxHelper.SetSelectedValue(cmbBrand, product.BrandId);

            ComboBoxHelper.SetSelectedValue(cmbUnit, product.UnitId);

            txtBarcode.Text = product.Barcode;

            txtPurchasePrice.Text = product.PurchasePrice.ToString("N2");

            txtSellingPrice.Text = product.SellingPrice.ToString("N2");

            txtOpeningStock.Text = product.OpeningStock.ToString("N3");

            txtCurrentStock.Text = product.CurrentStock.ToString("N3");

            txtReorderLevel.Text = product.ReorderLevel.ToString("N3");

            txtDescription.Text = product.Description;

            chkIsActive.Checked = product.IsActive;

            _imagePath = product.ImagePath;

            //if (!string.IsNullOrWhiteSpace(_imagePath) &&
            //    File.Exists(_imagePath))
            //{
            //    picProductImage.Image = Image.FromFile(_imagePath);
            //}
            //else
            //{
            //    picProductImage.Image = null;
            //}

            ImageHelper.LoadImage(    picProductImage,    _imagePath);

            FormStateHelper.SetEditMode(
                btnSave,
                btnUpdate,
                btnDelete);
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvProducts_CellClick(sender, e);
        }

        private async void ProductForm_KeyDown(    object sender,    KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                await ResetForm();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                if (btnSave.Enabled)
                    btnSave.PerformClick();
                else
                    btnUpdate.PerformClick();

                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F5)
            {
                await LoadProductsAsync();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
