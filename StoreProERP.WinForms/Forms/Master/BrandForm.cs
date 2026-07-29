using StoreProERP.Data.Entities;
using StoreProERP.Helpers;
using StoreProERP.Services.Brands;
using StoreProERP.Services.DTOs;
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
    public partial class BrandForm : Form
    {
        private readonly IBrandService _brandService;

        private readonly BindingSource _bindingSource = new();

        private List<BrandDto> _brands = new();

        private int _selectedBrandId;
        public BrandForm(IBrandService brandService)
        {
            InitializeComponent();

            _brandService = brandService;
        }

        private async Task LoadBrandsAsync()
        {
            var result = await _brandService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            _brands = result.Data;

            _bindingSource.DataSource = _brands;

            dgvBrands.DataSource = _bindingSource;

            ConfigureGrid();

            UpdateRecordCount();
        }

        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(dgvBrands);

            DataGridViewHelper.HideColumns(
                dgvBrands,
                "BrandId");

            DataGridViewHelper.SetHeaderText(
                dgvBrands,
                new Dictionary<string, string>
                {
            { "BrandCode", "Code" },
            { "BrandName", "Brand Name" },
            { "Description", "Description" },
            { "IsActive", "Active" }
                });

            DataGridViewHelper.FormatBooleanColumn(
                dgvBrands,
                "IsActive");

            dgvBrands.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private BrandDto BuildBrandDto()
        {
            return new BrandDto
            {
                BrandId = _selectedBrandId,

                BrandCode = txtBrandCode.Text.Trim(),

                BrandName = txtBrandName.Text.Trim(),

                Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                                ? null
                                : txtDescription.Text.Trim(),

                IsActive = chkIsActive.Checked
            };
        }
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtBrandName.Text))
            {
                MessageBoxHelper.ShowError(
                    "Brand Name is required.");

                txtBrandName.Focus();

                return false;
            }

            if (!ValidationHelper.HasMinimumLength(
                    txtBrandName.Text,
                    2))
            {
                MessageBoxHelper.ShowError(
                    "Brand Name should contain at least 2 characters.");

                txtBrandName.Focus();

                return false;
            }

            return true;
        }

        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(search))
            {
                _bindingSource.DataSource = _brands;

                UpdateRecordCount();

                return;
            }

            var filtered = _brands
                .Where(x =>
                    x.BrandCode.Contains(search,
                        StringComparison.OrdinalIgnoreCase)

                    || x.BrandName.Contains(search,
                        StringComparison.OrdinalIgnoreCase)

                    || (x.Description ?? "")
                        .Contains(search,
                            StringComparison.OrdinalIgnoreCase))
                .ToList();

            _bindingSource.DataSource = filtered;

            UpdateRecordCount();
        }

        private async Task ResetForm()
        {
            _selectedBrandId = 0;

            txtBrandName.Clear();

            txtDescription.Clear();

            chkIsActive.Checked = true;

            dgvBrands.ClearSelection();

            FormStateHelper.SetNewMode(
                btnSave,
                btnUpdate,
                btnDelete);

            var codeResult =
                await _brandService.GenerateBrandCodeAsync();

            if (codeResult.Success)
                txtBrandCode.Text = codeResult.Data;

            BeginInvoke(() =>
            {
                txtBrandName.Focus();
            });
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text =
                $"Records : {_bindingSource.Count}";
        }

        private void txtSearch_TextChanged(
    object sender,
    EventArgs e)
        {
            ApplySearch();
        }

        private async void BrandForm_Load(object sender, EventArgs e)
        {
            await LoadBrandsAsync();

            await ResetForm();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var dto = BuildBrandDto();

            var result = await _brandService.AddAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadBrandsAsync();

            await ResetForm();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedBrandId == 0)
            {
                MessageBoxHelper.ShowWarning("Please select a brand.");
                return;
            }

            if (!ValidateForm())
                return;

            var dto = BuildBrandDto();

            var result = await _brandService.UpdateAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadBrandsAsync();

            await ResetForm();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedBrandId == 0)
            {
                MessageBoxHelper.ShowWarning("Please select a brand.");
                return;
            }

            if (!MessageBoxHelper.Confirm("Deactivate this brand?"))
                return;

            var result = await _brandService.DeactivateAsync(_selectedBrandId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadBrandsAsync();

            await ResetForm();
        }


        private async void btnNew_Click(object sender, EventArgs e)
        {
            await ResetForm();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadBrandsAsync();

            await ResetForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async Task LoadBrandForEdit(int brandId)
        {
            var result = await _brandService.GetByIdAsync(brandId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            var brand = result.Data;

            _selectedBrandId = brand.BrandId;

            txtBrandCode.Text = brand.BrandCode;
            txtBrandName.Text = brand.BrandName;
            txtDescription.Text = brand.Description;
            chkIsActive.Checked = brand.IsActive;

            FormStateHelper.SetEditMode(
                btnSave,
                btnUpdate,
                btnDelete);
        }


        private async void dgvBrands_CellClick(object sender,    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int brandId = Convert.ToInt32(
                dgvBrands.Rows[e.RowIndex]
                         .Cells["BrandId"].Value);

            await LoadBrandForEdit(brandId);
        }

        
        private void dgvBrands_CellDoubleClick(object sender,    DataGridViewCellEventArgs e)
        {
            dgvBrands_CellClick(sender, e);
        }

        protected override bool ProcessCmdKey(    ref Message msg,    Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.N:
                    btnNew.PerformClick();
                    return true;

                case Keys.Control | Keys.S:

                    if (btnSave.Enabled)
                        btnSave.PerformClick();
                    else
                        btnUpdate.PerformClick();

                    return true;

                case Keys.F5:
                    btnRefresh.PerformClick();
                    return true;

                case Keys.Escape:
                    btnClose.PerformClick();
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
