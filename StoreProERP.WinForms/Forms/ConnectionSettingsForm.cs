using Microsoft.Data.SqlClient;
using StoreProERP.Infrastructure.Configuration;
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
    public partial class ConnectionSettingsForm : Form
    {
        private readonly DatabaseSettingsService _databaseSettingsService;

        public ConnectionSettingsForm(
            DatabaseSettingsService databaseSettingsService)
        {
            InitializeComponent();

            _databaseSettingsService = databaseSettingsService;
        }

        private void ConnectionSettingsForm_Load(
    object sender,
    EventArgs e)
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            var builder =
                _databaseSettingsService.Load();

            txtServer.Text = builder.DataSource;

            txtDatabase.Text = builder.InitialCatalog;

            if (builder.IntegratedSecurity)
            {
                rdoWindows.Checked = true;

                txtUser.Clear();

                txtPassword.Clear();
            }
            else
            {
                rdoSql.Checked = true;

                txtUser.Text = builder.UserID;

                txtPassword.Text = builder.Password;
            }

            UpdateAuthenticationControls();
        }

        private void UpdateAuthenticationControls()
        {
            bool sql =
                rdoSql.Checked;

            txtUser.Enabled = sql;

            txtPassword.Enabled = sql;

            lblUser.Enabled = sql;

            lblPassword.Enabled = sql;
        }

        private void rdoWindows_CheckedChanged(
    object sender,
    EventArgs e)
        {
            UpdateAuthenticationControls();
        }

        private void rdoSql_CheckedChanged(
            object sender,
            EventArgs e)
        {
            UpdateAuthenticationControls();
        }

        private void btnClose_Click(
     object sender,
     EventArgs e)
        {
            Close();
        }

        private SqlConnectionStringBuilder BuildConnectionString()
        {
            SqlConnectionStringBuilder builder = new();

            builder.DataSource = txtServer.Text.Trim();

            builder.InitialCatalog = txtDatabase.Text.Trim();

            builder.TrustServerCertificate = true;

            builder.ConnectTimeout = 5;

            if (rdoWindows.Checked)
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.IntegratedSecurity = false;

                builder.UserID = txtUser.Text.Trim();

                builder.Password = txtPassword.Text;
            }

            return builder;
        }

        private async void btnTest_Click(
    object sender,
    EventArgs e)
        {
            if (!ValidateForm())
                return;
            try
            {
                btnTest.Enabled = false;

                Cursor = Cursors.WaitCursor;

                var builder = BuildConnectionString();

                await using SqlConnection connection =
                    new(builder.ConnectionString);

                await connection.OpenAsync();

                MessageBox.Show(
                    "Connection Successful.",
                    "StorePro ERP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Connection Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;

                btnTest.Enabled = true;
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text))
            {
                MessageBox.Show("Enter Server Name.");

                txtServer.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDatabase.Text))
            {
                MessageBox.Show("Enter Database Name.");

                txtDatabase.Focus();

                return false;
            }

            if (rdoSql.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtUser.Text))
                {
                    MessageBox.Show("Enter User Name.");

                    txtUser.Focus();

                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Enter Password.");

                    txtPassword.Focus();

                    return false;
                }
            }

            return true;
        }

        private async void btnSave_Click(
    object sender,
    EventArgs e)
        {
            if (!ValidateForm())
                return;
            if (!await TestConnectionAsync())
            {
                MessageBox.Show(
                    "Connection test failed.\n\n" +
                    "Settings were not saved.",
                    "StorePro ERP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                SqlConnectionStringBuilder builder =
                    BuildConnectionString();

                _databaseSettingsService.Save(builder);

                DialogResult result = MessageBox.Show(
                    "Database settings saved successfully.\n\n" +
                    "The application must be restarted for the new settings to take effect.\n\n" +
                    "Do you want to restart StorePro ERP now?",
                    "StorePro ERP",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    RestartApplication();
                }
                else
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "StorePro ERP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RestartApplication()
        {
            Application.Restart();

            Environment.Exit(0);
        }

        private async Task<bool> TestConnectionAsync()
        {
            try
            {
                var builder = BuildConnectionString();

                await using SqlConnection connection =
                    new(builder.ConnectionString);

                await connection.OpenAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
