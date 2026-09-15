using StoreProERP.Helpers;
using StoreProERP.Infrastructure.Helpers;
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
    public partial class SupplierForm : Form
    {
        private int _selectedSupplierId;
        private string? _selectedImageFile;
        private readonly BindingSource _bindingSource = new();
        private List<SupplierDto> _suppliers = new();

        private readonly ISupplierService _supplierService;

        public SupplierForm(ISupplierService supplierService)
        {
            InitializeComponent();

            _supplierService = supplierService;

            FormStateHelper.SetNewMode(btnSave, btnUpdate, btnDelete);
        }

        private async Task LoadSuppliersAsync()
        {
            var result = await _supplierService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            _suppliers = result.Data;

            _bindingSource.DataSource = _suppliers;

            dgvSuppliers.DataSource = _bindingSource;

            ConfigureGrid();

            UpdateRecordCount();
        }

        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(dgvSuppliers);

            DataGridViewHelper.HideColumns(
                dgvSuppliers,
                "SupplierId",
                "AddressLine1",
                "AddressLine2",
                "ImagePath"
            );

            DataGridViewHelper.SetHeaderText(
                dgvSuppliers,
                new Dictionary<string, string>
                {
            { "SupplierCode", "Code" },
            { "SupplierName", "Supplier" },
            { "ContactPerson", "Contact Person" },
            { "MobileNo", "Mobile" },
            { "AlternateMobileNo", "Alt Mobile" },
            { "Email", "Email" },
            { "TaxRegistrationNumber", "TaxRegistrationNumber" },
            { "IdentityNumber", "IdentityNumber" },
            { "City", "City" },
            { "State", "State" },
            { "PostalCode", "PIN" },
            { "OpeningBalance", "Opening Balance" },
            { "CreditLimit", "Credit Limit" },
            { "BankName", "Bank" },
            { "AccountNumber", "Account No" },
            { "IFSCCode", "IFSC" },
            { "IsActive", "Active" }
                });

            DataGridViewHelper.FormatCurrencyColumns(
                dgvSuppliers,
                "OpeningBalance",
                "CreditLimit");

            DataGridViewHelper.FormatBooleanColumn(
                dgvSuppliers,
                "IsActive");
        }

        private SupplierDto BuildSupplierDto()
        {
            return new SupplierDto
            {
                SupplierId = _selectedSupplierId,

                SupplierCode = txtSupplierCode.Text.Trim(),
                SupplierName = txtSupplierName.Text.Trim(),

                ContactPerson = txtContactPerson.Text.Trim(),

                MobileNo = txtMobileNo.Text.Trim(),
                AlternateMobileNo = txtAlternateMobile.Text.Trim(),

                Email = txtEmail.Text.Trim(),

                TaxRegistrationNumber = string.IsNullOrWhiteSpace( txtTaxRegistrationNumber.Text)
                                        ? null : txtTaxRegistrationNumber.Text.Trim(),
                IdentityNumber = string.IsNullOrWhiteSpace( txtIdentityNumber.Text)
                                        ? null  : txtIdentityNumber.Text.Trim(),

                AddressLine1 = txtAddressLine1.Text.Trim(),
                AddressLine2 = txtAddressLine2.Text.Trim(),

                City = txtCity.Text.Trim(),
                State = txtState.Text.Trim(),
                PostalCode = txtPostalCode.Text.Trim(),

                OpeningBalance = nudOpeningBalance.Value,
                CreditLimit = nudCreditLimit.Value,

                BankName = txtBankName.Text.Trim(),
                AccountNumber = txtAccountNumber.Text.Trim(),
                IFSCCode = txtIFSCCode.Text.Trim(),

                ImagePath = ImageStorageHelper.SaveImage(
                                _selectedImageFile,
                                "SupplierImages",
                                txtSupplierCode.Text),

                IsActive = chkIsActive.Checked
            };
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBoxHelper.ShowError("Supplier Name is required.");
                txtSupplierName.Focus();
                return false;
            }

            if (!ValidationHelper.HasMinimumLength(txtSupplierName.Text, 3))
            {
                MessageBoxHelper.ShowError("Supplier Name must contain at least 3 characters.");
                txtSupplierName.Focus();
                return false;
            }

            if (!ValidationHelper.IsValidMobile(txtMobileNo.Text))
            {
                MessageBoxHelper.ShowError("Please enter a valid Mobile Number.");
                txtMobileNo.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtAlternateMobile.Text))
            {
                if (!ValidationHelper.IsValidMobile(txtAlternateMobile.Text))
                {
                    MessageBoxHelper.ShowError("Alternate Mobile Number is invalid.");
                    txtAlternateMobile.Focus();
                    return false;
                }
            }

            if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                MessageBoxHelper.ShowError("Invalid Email Address.");
                txtEmail.Focus();
                return false;
            }

            

            if (!ValidationHelper.IsValidPostalCode(txtPostalCode.Text))
            {
                MessageBoxHelper.ShowError("Invalid Postal Code.");
                txtPostalCode.Focus();
                return false;
            }

            return true;
        }

        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(search))
            {
                _bindingSource.DataSource = _suppliers;

                UpdateRecordCount();

                return;
            }

            var filtered = _suppliers
                .Where(s =>

                    s.SupplierCode.Contains(search, StringComparison.OrdinalIgnoreCase)

                    || s.SupplierName.Contains(search, StringComparison.OrdinalIgnoreCase)

                    || (s.ContactPerson ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)

                    || s.MobileNo.Contains(search, StringComparison.OrdinalIgnoreCase)

                    || (s.City ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)

                    || (s.TaxRegistrationNumber ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)

                    || (s.IdentityNumber ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)

                    || (s.BankName ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)

                )
                .ToList();

            _bindingSource.DataSource = filtered;

            UpdateRecordCount();
        }

        private async Task ResetForm()
        {
            _selectedSupplierId = 0;

            txtSupplierName.Clear();
            txtContactPerson.Clear();

            txtMobileNo.Clear();
            txtAlternateMobile.Clear();

            txtEmail.Clear();

            txtTaxRegistrationNumber.Clear();
            txtIdentityNumber.Clear();

            txtAddressLine1.Clear();
            txtAddressLine2.Clear();

            txtCity.Clear();
            txtState.Clear();
            txtPostalCode.Clear();

            nudOpeningBalance.Value = 0;
            nudCreditLimit.Value = 0;

            txtBankName.Clear();
            txtAccountNumber.Clear();
            txtIFSCCode.Clear();

            chkIsActive.Checked = true;

            _selectedImageFile = null;

            ImageHelper.ClearImage(picSupplier);

            dgvSuppliers.ClearSelection();

            FormStateHelper.SetNewMode(
                btnSave,
                btnUpdate,
                btnDelete);

            var codeResult = await _supplierService.GenerateSupplierCodeAsync();

            if (codeResult.Success)
                txtSupplierCode.Text = codeResult.Data;

            BeginInvoke(() =>
            {
                txtSupplierName.Focus();
            });
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text = $"Records : {_bindingSource.Count}";
        }

        private async void SupplierForm_Load(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();

            await ResetForm();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var dto = BuildSupplierDto();

            var result = await _supplierService.AddAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadSuppliersAsync();

            await ResetForm();
        }

        private async Task LoadSupplierForEdit(int supplierId)
        {
            var result = await _supplierService.GetByIdAsync(supplierId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            var supplier = result.Data;

            _selectedSupplierId = supplier.SupplierId;

            txtSupplierCode.Text = supplier.SupplierCode;
            txtSupplierName.Text = supplier.SupplierName;

            txtContactPerson.Text = supplier.ContactPerson;

            txtMobileNo.Text = supplier.MobileNo;
            txtAlternateMobile.Text = supplier.AlternateMobileNo;

            txtEmail.Text = supplier.Email;

            txtTaxRegistrationNumber.Text = supplier.TaxRegistrationNumber ?? string.Empty; ;
            txtIdentityNumber.Text = supplier.IdentityNumber    ?? string.Empty;

            txtAddressLine1.Text = supplier.AddressLine1;
            txtAddressLine2.Text = supplier.AddressLine2;

            txtCity.Text = supplier.City;
            txtState.Text = supplier.State;
            txtPostalCode.Text = supplier.PostalCode;

            nudOpeningBalance.Value = supplier.OpeningBalance;
            nudCreditLimit.Value = supplier.CreditLimit;

            txtBankName.Text = supplier.BankName;
            txtAccountNumber.Text = supplier.AccountNumber;
            txtIFSCCode.Text = supplier.IFSCCode;

            chkIsActive.Checked = supplier.IsActive;

            _selectedImageFile = supplier.ImagePath;

            ImageHelper.LoadImage(
                picSupplier,
                supplier.ImagePath);

            FormStateHelper.SetEditMode(
                btnSave,
                btnUpdate,
                btnDelete);
        }
        private async void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int supplierId = Convert.ToInt32(
                dgvSuppliers.Rows[e.RowIndex]
                .Cells["SupplierId"].Value);

            await LoadSupplierForEdit(supplierId);
        }

        private void dgvSuppliers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvSuppliers_CellClick(sender, e);
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedSupplierId == 0)
            {
                MessageBoxHelper.ShowWarning("Please select a supplier.");

                return;
            }

            if (!ValidateForm())
                return;

            var dto = BuildSupplierDto();

            var result = await _supplierService.UpdateAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);

                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadSuppliersAsync();

            await ResetForm();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedSupplierId == 0)
            {
                MessageBoxHelper.ShowWarning("Please select a supplier.");

                return;
            }

            if (!MessageBoxHelper.Confirm(
                "Deactivate this supplier?"))
                return;

            var result =
                await _supplierService.DeactivateAsync(
                    _selectedSupplierId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);

                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadSuppliersAsync();

            await ResetForm();
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            _selectedImageFile = ImageHelper.BrowseImage();

            if (string.IsNullOrWhiteSpace(_selectedImageFile))
                return;

            ImageHelper.LoadImage(
                picSupplier,
                _selectedImageFile);
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            if (!MessageBoxHelper.Confirm("Remove supplier image?"))
                return;

            _selectedImageFile = null;

            ImageHelper.ClearImage(picSupplier);
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadSuppliersAsync();

            await ResetForm();
        }

        private async void btnNew_Click(object sender, EventArgs e)
        {
            await ResetForm();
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

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.SelectAll();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                txtSearch.Clear();

                e.SuppressKeyPress = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
