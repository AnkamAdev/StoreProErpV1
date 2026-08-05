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
    public partial class RestoreDatabaseForm : Form
    { 

        private readonly DatabaseMaintenanceService _databaseMaintenanceService;
        public RestoreDatabaseForm(
    DatabaseMaintenanceService databaseMaintenanceService)
        {
            InitializeComponent();

            _databaseMaintenanceService = databaseMaintenanceService;
        }

        private void btnBrowse_Click(
     object sender,
     EventArgs e)
        {
            openFileDialog1.Filter =
                "SQL Backup (*.bak)|*.bak";

            if (openFileDialog1.ShowDialog() ==
                DialogResult.OK)
            {
                txtBackupFile.Text =
                    openFileDialog1.FileName;
            }
        }

        private async void btnRestore_Click(
      object sender,
      EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBackupFile.Text))
            {
                MessageBox.Show(
                    "Select a backup file.");

                return;
            }

            if (!File.Exists(txtBackupFile.Text))
            {
                MessageBox.Show(
                    "Backup file not found.");

                return;
            }

            DialogResult result =
                MessageBox.Show(
                    "WARNING!\n\n" +
                    "The current database will be replaced.\n\n" +
                    "This operation cannot be undone.\n\n" +
                    "Continue?",
                    "Restore Database",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;

                btnRestore.Enabled = false;

                await _databaseMaintenanceService
                    .RestoreAsync(txtBackupFile.Text);

                MessageBox.Show(
                    "Database restored successfully.\n\n" +
                    "The application will now restart.",
                    "StorePro ERP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Application.Restart();

                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Restore Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;

                btnRestore.Enabled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           Close();
        }
    }
}
