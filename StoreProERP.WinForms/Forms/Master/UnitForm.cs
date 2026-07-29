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

namespace StoreProERP.Forms.Master
{
    public partial class UnitForm : Form
    {
        private int _selectedUnitId;

        private readonly BindingSource _bindingSource = new();

        private List<UnitDto> _units = new();

        private readonly IUnitService _unitService;

        public UnitForm(IUnitService unitService)
        {
            InitializeComponent();

            _unitService = unitService;
        }

        private async Task LoadUnitsAsync()
        {
            var result = await _unitService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            _units = result.Data;

            _bindingSource.DataSource = _units;

            dgvUnits.DataSource = _bindingSource;

            ConfigureGrid();

            UpdateRecordCount();
        }

        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(dgvUnits);

            DataGridViewHelper.HideColumns(
                dgvUnits,
                "UnitId");

            DataGridViewHelper.SetHeaderText(
                dgvUnits,
                new Dictionary<string, string>
                {
            { "UnitCode", "Code" },
            { "UnitName", "Unit Name" },
            { "ShortName", "Short" },
            { "DecimalPlaces", "Decimals" },
            { "Description", "Description" },
            { "IsActive", "Active" }
                });

            DataGridViewHelper.FormatBooleanColumn(
                dgvUnits,
                "IsActive");

            dgvUnits.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }


        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtUnitName.Text))
            {
                MessageBoxHelper.ShowError(
                    "Unit Name is required.");

                txtUnitName.Focus();

                return false;
            }

            if (!ValidationHelper.HasMinimumLength(
                txtUnitName.Text,
                2))
            {
                MessageBoxHelper.ShowError(
                    "Unit Name should contain at least 2 characters.");

                txtUnitName.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(txtShortName.Text))
            {
                MessageBoxHelper.ShowError(
                    "Short Name is required.");

                txtShortName.Focus();

                return false;
            }

            return true;
        }

        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(search))
            {
                _bindingSource.DataSource = _units;

                UpdateRecordCount();

                return;
            }

            var filtered = _units
                .Where(x =>

                    x.UnitCode.Contains(search,
                        StringComparison.OrdinalIgnoreCase)

                    || x.UnitName.Contains(search,
                        StringComparison.OrdinalIgnoreCase)

                    || x.ShortName.Contains(search,
                        StringComparison.OrdinalIgnoreCase)

                    || (x.Description ?? "")
                        .Contains(search,
                            StringComparison.OrdinalIgnoreCase)

                )
                .ToList();

            _bindingSource.DataSource = filtered;

            UpdateRecordCount();
        }

        private async Task ResetForm()
        {
            _selectedUnitId = 0;

            txtUnitName.Clear();

            txtShortName.Clear();

            txtDescription.Clear();

            nudDecimalPlaces.Value = 2;

            chkIsActive.Checked = true;

            dgvUnits.ClearSelection();

            FormStateHelper.SetNewMode(
                btnSave,
                btnUpdate,
                btnDelete);

            var codeResult =
                await _unitService.GenerateUnitCodeAsync();

            if (codeResult.Success)
                txtUnitCode.Text = codeResult.Data;

            BeginInvoke(() =>
            {
                txtUnitName.Focus();
            });
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private async void UnitForm_Load(object sender, EventArgs e)
        {
            await LoadUnitsAsync();

            await ResetForm();
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text =
                $"Records : {_bindingSource.Count}";
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var dto = BuildUnitDto();

            var result = await _unitService.AddAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadUnitsAsync();

            await ResetForm();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUnitId == 0)
            {
                MessageBoxHelper.ShowWarning("Please select a unit.");
                return;
            }

            if (!ValidateForm())
                return;

            var dto = BuildUnitDto();

            var result = await _unitService.UpdateAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadUnitsAsync();

            await ResetForm();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUnitId == 0)
            {
                MessageBoxHelper.ShowWarning("Please select a unit.");
                return;
            }

            if (!MessageBoxHelper.Confirm(
                "Deactivate this unit?"))
                return;

            var result =
                await _unitService.DeactivateAsync(
                    _selectedUnitId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadUnitsAsync();

            await ResetForm();
        }

        private async Task LoadUnitForEdit(int unitId)
        {
            var result = await _unitService.GetByIdAsync(unitId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            var unit = result.Data;

            _selectedUnitId = unit.UnitId;

            txtUnitCode.Text = unit.UnitCode;
            txtUnitName.Text = unit.UnitName;
            txtShortName.Text = unit.ShortName;
            txtDescription.Text = unit.Description;

            nudDecimalPlaces.Value = unit.DecimalPlaces;

            chkIsActive.Checked = unit.IsActive;

            FormStateHelper.SetEditMode(
                btnSave,
                btnUpdate,
                btnDelete);
        }

        private async void dgvUnits_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int unitId = Convert.ToInt32(
                dgvUnits.Rows[e.RowIndex]
                .Cells["UnitId"].Value);

            await LoadUnitForEdit(unitId);
        }

        private UnitDto BuildUnitDto()
        {
            return new UnitDto
            {
                UnitId = _selectedUnitId,
                UnitCode = txtUnitCode.Text.Trim(),
                UnitName = txtUnitName.Text.Trim(),
                ShortName = txtShortName.Text.Trim(),
                Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                DecimalPlaces = (int)nudDecimalPlaces.Value,
                IsActive = chkIsActive.Checked
            };

        }

        private void dgvUnits_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvUnits_CellClick(sender, e);
        }

        private async void btnNew_Click(object sender, EventArgs e)
        {
            await ResetForm();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadUnitsAsync();

            await ResetForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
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
