using StoreProERP.Helpers;
using StoreProERP.Services.DTOs.Users;
using StoreProERP.Services.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreProERP.Forms.Master;

public partial class UsersForm : Form
{
    private readonly IUserService _userService;

    private int _selectedUserId;

    public UsersForm(IUserService userService)
    {
        InitializeComponent();

        _userService = userService;
    }

    private async void UsersForm_Load(
        object sender,
        EventArgs e)
    {
        ConfigureGrid();

        SetNewMode();

        await LoadUsersAsync();
    }

    private void ConfigureGrid()
    {
        dgvUsers.AutoGenerateColumns = false;

        dgvUsers.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        dgvUsers.MultiSelect = false;
        dgvUsers.ReadOnly = true;

        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.AllowUserToDeleteRows = false;

        dgvUsers.Columns.Clear();

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colUserName",
            HeaderText = "User Name",
            DataPropertyName = "UserName",
            Width = 130
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colFullName",
            HeaderText = "Full Name",
            DataPropertyName = "FullName",
            Width = 180
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colEmail",
            HeaderText = "Email",
            DataPropertyName = "Email",
            Width = 200
        });

        dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn
        {
            Name = "colIsActive",
            HeaderText = "Active",
            DataPropertyName = "IsActive",
            Width = 65
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCreatedDate",
            HeaderText = "Created",
            DataPropertyName = "CreatedDate",
            Width = 130,
            DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "dd-MMM-yyyy"
                }
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colLastLogin",
            HeaderText = "Last Login",
            DataPropertyName = "LastLoginDate",
            Width = 150,
            DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    Format = "dd-MMM-yyyy HH:mm"
                }
        });
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            var result =
                await _userService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            var users = result.Data
                        ?? new List<UserDto>();

            string search =
                txtSearch.Text.Trim();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users
                    .Where(x =>
                        x.UserName.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.FullName.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        (x.Email?.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                         ?? false))
                    .ToList();
            }

            dgvUsers.DataSource = null;
            dgvUsers.DataSource = users;
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError(
                $"Unable to load users.\n\n{ex.Message}");
        }
    }

    private void SetNewMode()
    {
        _selectedUserId = 0;

        txtUserName.Clear();
        txtFullName.Clear();
        txtEmail.Clear();
        txtPassword.Clear();
        txtConfirmPassword.Clear();

        chkIsActive.Checked = true;

        txtUserName.Enabled = true;

        btnSave.Enabled = true;
        btnUpdate.Enabled = false;

        dgvUsers.ClearSelection();

        txtUserName.Focus();
    }

    private bool ValidateForm(bool isNewUser)
    {
        txtUserName.Text =
            txtUserName.Text.Trim();

        txtFullName.Text =
            txtFullName.Text.Trim();

        txtEmail.Text =
            txtEmail.Text.Trim();

        if (string.IsNullOrWhiteSpace(
                txtUserName.Text))
        {
            MessageBoxHelper.ShowWarning(
                "Please enter the user name.");

            txtUserName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(
                txtFullName.Text))
        {
            MessageBoxHelper.ShowWarning(
                "Please enter the full name.");

            txtFullName.Focus();
            return false;
        }

        if (isNewUser &&
            string.IsNullOrWhiteSpace(
                txtPassword.Text))
        {
            MessageBoxHelper.ShowWarning(
                "Please enter a password.");

            txtPassword.Focus();
            return false;
        }

        /*
         * Existing user:
         * Blank password means keep current password.
         */
        if (!string.IsNullOrWhiteSpace(
                txtPassword.Text))
        {
            if (txtPassword.Text !=
                txtConfirmPassword.Text)
            {
                MessageBoxHelper.ShowWarning(
                    "Password and confirm password do not match.");

                txtConfirmPassword.Focus();
                return false;
            }
        }
        else if (isNewUser)
        {
            MessageBoxHelper.ShowWarning(
                "Please enter a password.");

            txtPassword.Focus();
            return false;
        }

        return true;
    }

    private async void btnSave_Click(
        object sender,
        EventArgs e)
    {
        if (!ValidateForm(true))
            return;

        try
        {
            btnSave.Enabled = false;

            var dto = new UserEditDto
            {
                UserName =
                    txtUserName.Text.Trim(),

                FullName =
                    txtFullName.Text.Trim(),

                Email =
                    string.IsNullOrWhiteSpace(
                        txtEmail.Text)
                        ? null
                        : txtEmail.Text.Trim(),

                Password = txtPassword.Text,

                IsActive = chkIsActive.Checked
            };

            var result =
                await _userService.AddAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            MessageBoxHelper.ShowSuccess(
                result.Message);

            SetNewMode();

            await LoadUsersAsync();
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError(
                $"Unable to create user.\n\n{ex.Message}");
        }
        finally
        {
            btnSave.Enabled = true;
        }
    }

    private async void btnUpdate_Click(
        object sender,
        EventArgs e)
    {
        if (_selectedUserId <= 0)
        {
            MessageBoxHelper.ShowWarning(
                "Please select a user to update.");

            return;
        }

        if (!ValidateForm(false))
            return;

        try
        {
            btnUpdate.Enabled = false;

            var dto = new UserEditDto
            {
                UserId = _selectedUserId,

                UserName =
                    txtUserName.Text.Trim(),

                FullName =
                    txtFullName.Text.Trim(),

                Email =
                    string.IsNullOrWhiteSpace(
                        txtEmail.Text)
                        ? null
                        : txtEmail.Text.Trim(),

                Password =
                    string.IsNullOrWhiteSpace(
                        txtPassword.Text)
                        ? null
                        : txtPassword.Text,

                IsActive =
                    chkIsActive.Checked
            };

            var result =
                await _userService.UpdateAsync(dto);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            MessageBoxHelper.ShowSuccess(
                result.Message);

            SetNewMode();

            await LoadUsersAsync();
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError(
                $"Unable to update user.\n\n{ex.Message}");
        }
        finally
        {
            btnUpdate.Enabled = true;
        }
    }

    private async void dgvUsers_CellDoubleClick(
        object sender,
        DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (dgvUsers.Rows[e.RowIndex]
                .DataBoundItem
            is not UserDto user)
        {
            return;
        }

        await LoadUserForEditAsync(
            user.UserId);
    }

    private async Task LoadUserForEditAsync(
        int userId)
    {
        try
        {
            var result =
                await _userService.GetByIdAsync(
                    userId);

            if (!result.Success ||
                result.Data == null)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            var user = result.Data;

            _selectedUserId =
                user.UserId;

            txtUserName.Text =
                user.UserName;

            txtFullName.Text =
                user.FullName;

            txtEmail.Text =
                user.Email ?? string.Empty;

            chkIsActive.Checked =
                user.IsActive;

            /*
             * Never display the existing password.
             */
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            btnSave.Enabled = false;
            btnUpdate.Enabled = true;

            txtFullName.Focus();
        }
        catch (Exception ex)
        {
            MessageBoxHelper.ShowError(
                $"Unable to load user.\n\n{ex.Message}");
        }
    }

    private void btnNew_Click(
        object sender,
        EventArgs e)
    {
        SetNewMode();
    }

    private async void txtSearch_TextChanged(
        object sender,
        EventArgs e)
    {
        await LoadUsersAsync();
    }

    private void chkShowPassword_CheckedChanged(
        object sender,
        EventArgs e)
    {
        bool hidePassword =
            !chkShowPassword.Checked;

        txtPassword.UseSystemPasswordChar =
            hidePassword;

        txtConfirmPassword.UseSystemPasswordChar =
            hidePassword;
    }

    private void btnClose_Click(
        object sender,
        EventArgs e)
    {
        Close();
    }
}
