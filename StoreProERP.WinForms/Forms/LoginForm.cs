using Microsoft.Extensions.DependencyInjection;
using StoreProERP.Helpers;
using StoreProERP.Infrastructure.Session;
using StoreProERP.Services.Interfaces;
using StoreProERP.Services.Session;
using StoreProERP.Settings;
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
    public partial class LoginForm : Form
    {

        private readonly IAuthenticationService _authenticationService;
        private readonly UserSettingsService _settingsService ;

        public LoginForm(
        IAuthenticationService authenticationService,
        UserSettingsService settingsService)
        {
            InitializeComponent();

            _authenticationService = authenticationService;
            _settingsService = settingsService;

            LoadUserSettings();
        }

        private void LoadUserSettings()
        {
            var settings = _settingsService.Load();

            chkRememberMe.Checked = settings.RememberMe;

            txtUserName.Text = settings.UserName;

            if (chkRememberMe.Checked)
                txtPassword.Focus();
            else
                txtUserName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                btnLogin.Enabled = false;

                txtUserName.Text = txtUserName.Text.Trim();

                if (txtUserName.Text.Length == 0)
                {
                    MessageBoxHelper.ShowWarning("Please enter your user name.");
                    txtUserName.Focus();
                    return;
                }

                if (txtPassword.Text.Length == 0)
                {
                    MessageBoxHelper.ShowWarning("Please enter your password.");
                    txtPassword.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUserName.Text))
                {
                    MessageBoxHelper.ShowWarning("Enter User Name.");
                    txtUserName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBoxHelper.ShowWarning("Enter Password.");
                    txtPassword.Focus();
                    return;
                }

                var result = await _authenticationService.LoginAsync(
                    txtUserName.Text.Trim(),
                    txtPassword.Text);

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(result.Message);

                    txtPassword.Clear();

                    txtPassword.Focus();

                    return;
                }
                // Authentication successful


                SessionManager.Login(result.Session!);

                // Save Remember Me settings
                _settingsService.Save(new UserSettings
                {
                    RememberMe = chkRememberMe.Checked,

                    UserName = chkRememberMe.Checked ? txtUserName.Text.Trim() : string.Empty
                });

                Hide();

                var mainForm = Program.AppHost!
                    .Services
                    .GetRequiredService<MainForm>();

                mainForm.ShowDialog();

                Close();
            }
            finally
            {
                btnLogin.Enabled = true;
            }

            
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
