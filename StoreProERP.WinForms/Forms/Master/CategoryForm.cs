using StoreProERP.Forms.Common;
using StoreProERP.Helpers;
using StoreProERP.Services.Categories;
using StoreProERP.Services.DTOs.Categories;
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
    public partial class CategoryForm : BaseForm
    {
        private readonly ICategoryService _categoryService;

        private List<CategoryDto> _categories = new();

        private int _selectedCategoryId = 0;

        public CategoryForm(ICategoryService categoryService)
        {
            InitializeComponent();

            _categoryService = categoryService;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }

        private async Task LoadCategoriesAsync()
        {
            var result = await _categoryService.GetAllAsync();

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            _categories = result.Data ?? new List<CategoryDto>();

            dgvCategories.DataSource = null;
            dgvCategories.DataSource = _categories;

            dgvCategories.ClearSelection();
            UpdateRecordCount();
        }

        private async void CategoryForm_Load(object sender, EventArgs e)
        {
            await RefreshFormAsync();
        }

        private void ResetForm()
        {
            _selectedCategoryId = 0;

            txtCategoryName.Clear();

            txtDescription.Clear();

            txtSearch.Clear();

            chkIsActive.Checked = true;

            dgvCategories.ClearSelection();

            UpdateButtonStates();

            txtCategoryName.Focus();
        }

        private void UpdateButtonStates()
        {
            bool editing = _selectedCategoryId > 0;

            btnSave.Enabled = !editing;

            btnUpdate.Enabled = editing;

            btnDelete.Enabled = editing;

            btnNew.Enabled = editing;
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshFormAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var dto = (CategoryDto)dgvCategories.Rows[e.RowIndex].DataBoundItem;

            PopulateForm(dto);

            UpdateButtonStates();
        }

        private bool ValidateInput()
        {
            if (!ValidateRequired(txtCategoryName, "Category Name"))
                return false;

            return true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            var dto = BuildCategoryDto();

            var result = await _categoryService.AddAsync(dto);

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            ShowSuccess(result.Message);

            await RefreshFormAsync();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            var dto = BuildCategoryDto();

            var result = await _categoryService.UpdateAsync(dto);

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            ShowSuccess(result.Message);

            await RefreshFormAsync();
            UpdateRecordCount();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCategoryId == 0)
                return;

            if (!ShowConfirm(
                "Do you want to deactivate this category?"))
                return;

            var result = await _categoryService
                .DeactivateAsync(_selectedCategoryId);

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            ShowSuccess(result.Message);

            await RefreshFormAsync();
        }

        private async Task RefreshFormAsync()
        {
            await LoadCategoriesAsync();
            ResetForm();           
        }

        private void SearchCategories()
        {
            string searchText = txtSearch.Text.Trim();

            IEnumerable<CategoryDto> filteredCategories = _categories;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredCategories = _categories.Where(c =>
                    c.CategoryName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||

                    (!string.IsNullOrWhiteSpace(c.Description) &&
                     c.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase)));
            }

            dgvCategories.DataSource = null;
            dgvCategories.DataSource = filteredCategories.ToList();

            dgvCategories.ClearSelection();
            UpdateRecordCount();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchCategories();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                ResetForm();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void dgvCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvCategories_CellClick(sender, e);

            txtCategoryName.Focus();
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text =
                $"Showing {dgvCategories.Rows.Count} of {_categories.Count} categories";
        }

        private CategoryDto BuildCategoryDto()
        {
            return new CategoryDto
            {
                CategoryId = _selectedCategoryId,   // 0 for new, existing ID for update
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                IsActive = chkIsActive.Checked
            };
        }

        private void PopulateForm(CategoryDto dto)
        {
            _selectedCategoryId = dto.CategoryId;

            txtCategoryName.Text = dto.CategoryName;

            txtDescription.Text = dto.Description;

            chkIsActive.Checked = dto.IsActive;
           // ConfigureCategoryGrid();
            UpdateButtonStates();
        }

        private void ConfigureCategoryGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(dgvCategories);

            DataGridViewHelper.HideColumns(
                dgvCategories,
                "CategoryId");

            DataGridViewHelper.SetHeaderText(
                dgvCategories,
                new Dictionary<string, string>
                {
            { "CategoryName", "Category" },
            { "Description", "Description" },
            { "IsActive", "Active" }
                });
        }
    }
}
