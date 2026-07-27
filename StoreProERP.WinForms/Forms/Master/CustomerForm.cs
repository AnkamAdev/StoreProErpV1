using StoreProERP.Forms.Common;
using StoreProERP.Helpers;
using StoreProERP.Infrastructure.Helpers;
using StoreProERP.Services.Customers;
using StoreProERP.Services.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreProERP.Forms.Master
{
    public partial class CustomerForm : BaseForm
    {
        private readonly ICustomerService _customerService;

        private int _selectedCustomerId;

        private string? _selectedImageFile;

        private readonly BindingSource _customerBindingSource = new();

        private List<CustomerDto> _customers = new();

        public CustomerForm(ICustomerService customerService)
        {
            InitializeComponent();

            _customerService = customerService;
        }

        private async void CustomerForm_Load(object sender, EventArgs e)
        {
            await LoadCustomersAsync();

            await GenerateCustomerCodeAsync();

            ResetForm();
        }

        private async Task GenerateCustomerCodeAsync()
        {
            txtCustomerCode.Text =
                await _customerService.GetNextCustomerCodeAsync();
        }

        private void ResetForm()
        {
            _selectedCustomerId = 0;

            txtCustomerName.Clear();
            txtContactPerson.Clear();
            txtMobileNo.Clear();
            txtAlternateMobile.Clear();
            txtEmail.Clear();
            txtGSTIN.Clear();

            txtAddressLine1.Clear();
            txtAddressLine2.Clear();
            txtCity.Clear();
            txtState.Clear();
            txtPostalCode.Clear();

            nudCreditLimit.Value = 0;
            nudOpeningBalance.Value = 0;

            chkIsActive.Checked = true;

            picCustomer.Image = null;

            _selectedImageFile = null;

            txtSearch.Clear();

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            BeginInvoke(() =>
            {
                txtCustomerName.Focus();
            });

            dgvCustomers.ClearSelection();
            _selectedCustomerId = 0;
            SetButtonState(false);
        }

        private async Task LoadCustomersAsync()
        {
            var result = await _customerService.GetAllAsync();

            if (!result.Success)
            {
                ShowError(result.Message);

                return;
            }

            _customers = result.Data;

            _customerBindingSource.DataSource = _customers;

            dgvCustomers.DataSource = _customerBindingSource;

            ConfigureCustomerGrid();

            UpdateRecordCount();
        }

        private void UpdateRecordCount()
        {
            lblRecordCount.Text = $"Records : {_customerBindingSource.Count}";
        }

        private void ConfigureCustomerGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(dgvCustomers);

            DataGridViewHelper.HideColumns(
                dgvCustomers,
                "CustomerId",
                "ImagePath",
                "AddressLine1",
                "AddressLine2",
                "GSTIN",
                "OpeningBalance");

            DataGridViewHelper.SetHeaderText(
                dgvCustomers,
                new Dictionary<string, string>
                {
                        { "CustomerCode", "Code" },
                        { "CustomerName", "Customer" },
                        { "ContactPerson", "Contact" },
                        { "MobileNo", "Mobile" },
                        { "CreditLimit", "Credit Limit" },
                        { "PostalCode", "PIN" },
                        { "IsActive", "Active" }
                });

            DataGridViewHelper.FormatCurrencyColumns(
                dgvCustomers,
                "CreditLimit",
                "OpeningBalance");

            DataGridViewHelper.FormatBooleanColumn(
                 dgvCustomers,
                 "IsActive");
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            var dto = BuildCustomerDto();

            var result = await _customerService.AddAsync(dto);

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            ShowSuccess(result.Message);

            await LoadCustomersAsync();

            ResetForm();

            await GenerateCustomerCodeAsync();
            txtCustomerName.Focus();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId == 0)
                return;

            if (!ValidateForm())
                return;

            var dto = BuildCustomerDto();

            dto.CustomerId = _selectedCustomerId;

            var result = await _customerService.UpdateAsync(dto);

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            ShowSuccess(result.Message);

            await LoadCustomersAsync();

            ResetForm();
            SetButtonState(true);
            await GenerateCustomerCodeAsync();
            txtCustomerName.Focus();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId == 0)
                return;

            if (MessageBox.Show(
                "Deactivate this customer?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var result = await _customerService.DeactivateAsync(_selectedCustomerId);

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            ShowSuccess(result.Message);

            await LoadCustomersAsync();

            ResetForm();

            await GenerateCustomerCodeAsync();
        }

        private async void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            SetButtonState(false);
            await GenerateCustomerCodeAsync();
        }

        private CustomerDto BuildCustomerDto()
        {
            return new CustomerDto
            {
                CustomerCode = txtCustomerCode.Text.Trim(),
                CustomerName = txtCustomerName.Text.Trim(),
                ContactPerson = txtContactPerson.Text.Trim(),
                MobileNo = txtMobileNo.Text.Trim(),
                AlternateMobileNo = txtAlternateMobile.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                GSTIN = txtGSTIN.Text.Trim(),
                AddressLine1 = txtAddressLine1.Text.Trim(),
                AddressLine2 = txtAddressLine2.Text.Trim(),
                City = txtCity.Text.Trim(),
                State = txtState.Text.Trim(),
                PostalCode = txtPostalCode.Text.Trim(),
                CreditLimit = nudCreditLimit.Value,
                OpeningBalance = nudOpeningBalance.Value,
                ImagePath = _selectedImageFile,
                IsActive = chkIsActive.Checked
            };
        }

        private void SetButtonState(bool editing)
        {
            btnSave.Enabled = !editing;

            btnUpdate.Enabled = editing;

            btnDelete.Enabled = editing;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerCode.Text))
            {
                ShowError("Customer code is required.");
                txtCustomerCode.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                ShowError("Customer name is required.");
                txtCustomerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMobileNo.Text))
            {
                ShowError("Mobile number is required.");
                txtMobileNo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddressLine1.Text))
            {
                ShowError("Address Line 1 is required.");
                txtAddressLine1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCity.Text))
            {
                ShowError("City is required.");
                txtCity.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtState.Text))
            {
                ShowError("State is required.");
                txtState.Focus();
                return false;
            }

            if (nudCreditLimit.Value < 0)
            {
                ShowError("Credit Limit cannot be negative.");
                nudCreditLimit.Focus();
                return false;
            }

            if (nudOpeningBalance.Value < 0)
            {
                ShowError("Opening Balance cannot be negative.");
                nudOpeningBalance.Focus();
                return false;
            }

            if (!IsValidEmail(txtEmail.Text.Trim()))
            {
                ShowError("Please enter a valid email address.");

                txtEmail.Focus();

                return false;
            }

            if (!IsValidMobile(txtMobileNo.Text.Trim()))
            {
                ShowError("Mobile number must contain exactly 10 digits.");

                txtMobileNo.Focus();

                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtAlternateMobile.Text))
            {
                if (!IsValidMobile(txtAlternateMobile.Text.Trim()))
                {
                    ShowError("Alternate mobile number is invalid.");

                    txtAlternateMobile.Focus();

                    return false;
                }
            }

            if (!IsValidPostalCode(txtPostalCode.Text))
            {
                ShowError("Postal Code should contain only numbers.");

                txtPostalCode.Focus();

                return false;
            }

            if (!IsValidGSTIN(txtGSTIN.Text.Trim()))
            {
                ShowError("GSTIN must contain exactly 15 characters.");

                txtGSTIN.Focus();

                return false;
            }

            if (txtCustomerName.Text.Trim().Length < 3)
            {
                ShowError("Customer name must contain at least 3 characters.");

                txtCustomerName.Focus();

                return false;
            }

            return true;
        }

        private async void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            await SelectCustomerAsync(e.RowIndex);
        }

        private async Task LoadCustomerForEdit(int customerId)
        {
            var result = await _customerService.GetByIdAsync(customerId);

            if (!result.Success)
            {
                ShowError(result.Message);
                return;
            }

            var customer = result.Data;

            txtCustomerCode.Text = customer.CustomerCode;
            txtCustomerName.Text = customer.CustomerName;
            txtContactPerson.Text = customer.ContactPerson;
            txtMobileNo.Text = customer.MobileNo;
            txtAlternateMobile.Text = customer.AlternateMobileNo;
            txtEmail.Text = customer.Email;
            txtGSTIN.Text = customer.GSTIN;

            txtAddressLine1.Text = customer.AddressLine1;
            txtAddressLine2.Text = customer.AddressLine2;
            txtCity.Text = customer.City;
            txtState.Text = customer.State;
            txtPostalCode.Text = customer.PostalCode;

            nudCreditLimit.Value = customer.CreditLimit;
            nudOpeningBalance.Value = customer.OpeningBalance;

            chkIsActive.Checked = customer.IsActive;

            _selectedImageFile = customer.ImagePath;

            LoadCustomerImage(customer.ImagePath);
        }
        private void LoadCustomerImage(string? imagePath)
        {
            picCustomer.Image = null;

            if (string.IsNullOrWhiteSpace(imagePath))
                return;

            if (!File.Exists(imagePath))
                return;

            byte[] bytes = File.ReadAllBytes(imagePath);

            using MemoryStream ms = new MemoryStream(bytes);

            picCustomer.Image = Image.FromStream(ms);
        }

        private async void dgvCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            await SelectCustomerAsync(e.RowIndex);

        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();

            ResetForm();

            await GenerateCustomerCodeAsync();
        }

        private async Task SelectCustomerAsync(int rowIndex)
        {
            if (rowIndex < 0)
                return;

            var row = dgvCustomers.Rows[rowIndex];

            _selectedCustomerId = Convert.ToInt32(row.Cells["CustomerId"].Value);

            await LoadCustomerForEdit(_selectedCustomerId);

            SetButtonState(true);
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            _selectedImageFile = ImageHelper.BrowseImage();

            ImageHelper.LoadImage(
                picCustomer,
                _selectedImageFile);
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            _selectedImageFile = null;

            ImageHelper.ClearImage(picCustomer);
        }

        private void LoadImage(string imageFile)
        {
            if (!File.Exists(imageFile))
            {
                picCustomer.Image = null;
                return;
            }

            byte[] bytes = File.ReadAllBytes(imageFile);

            using MemoryStream ms = new MemoryStream(bytes);

            picCustomer.Image = Image.FromStream(ms);
        }

        private string? SaveCustomerImage()
        {
            return ImageStorageHelper.SaveImage(
                _selectedImageFile,
                "CustomerImages",
                txtCustomerCode.Text.Trim());
        }

        private void btnHeaderClose_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(search))
            {
                _customerBindingSource.DataSource = _customers;

                UpdateRecordCount();

                return;
            }

            search = search.ToLower();

            var filtered = _customers.Where(c =>

                c.CustomerCode.Contains(search, StringComparison.OrdinalIgnoreCase)

                || c.CustomerName.Contains(search, StringComparison.OrdinalIgnoreCase)

                || (c.ContactPerson ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)

                || c.MobileNo.Contains(search, StringComparison.OrdinalIgnoreCase)

                || (c.City ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)

                || (c.GSTIN ?? "").Contains(search, StringComparison.OrdinalIgnoreCase)

            ).ToList();

            _customerBindingSource.DataSource = filtered;

            UpdateRecordCount();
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

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;    // Optional field

            try
            {
                var address = new MailAddress(email);

                return address.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidMobile(string mobile)
        {
            if (mobile.Length != 10)
                return false;

            return mobile.All(char.IsDigit);
        }

        private bool IsValidPostalCode(string pin)
        {
            if (string.IsNullOrWhiteSpace(pin))
                return true;

            return pin.All(char.IsDigit);
        }
        private bool IsValidGSTIN(string gst)
        {
            if (string.IsNullOrWhiteSpace(gst))
                return true;

            return gst.Length == 15;
        }

        protected override bool ProcessCmdKey( ref Message msg, Keys keyData)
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
