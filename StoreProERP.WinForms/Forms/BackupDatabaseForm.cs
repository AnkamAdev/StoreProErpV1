using StoreProERP.Infrastructure.Database;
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
    public partial class BackupDatabaseForm : Form
    {
        private readonly DatabaseMaintenanceService _backupService;
        public BackupDatabaseForm(
    DatabaseMaintenanceService backupService)
        {
            InitializeComponent();

            _backupService = backupService;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() ==
      DialogResult.OK)
            {
                txtFolder.Text =
                    folderBrowserDialog1.SelectedPath;
            }
        }

        private async void btnBackup_Click(
    object sender,
    EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFolder.Text))
            {
                MessageBox.Show(
                    "Select backup folder.");

                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;

                btnBackup.Enabled = false;

                await _backupService.BackupAsync(
                    txtFolder.Text);

                MessageBox.Show(
                    "Database backup completed successfully.",
                    "StorePro ERP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Backup Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;

                btnBackup.Enabled = true;
            }
        }

        private void BackupDatabaseForm_Load(object sender, EventArgs e)
        {
            txtFolder.Text =
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),
                    "StorePro ERP",
                    "Backups");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
