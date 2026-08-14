using Microsoft.Extensions.DependencyInjection;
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

namespace StoreProERP.Forms
{
    public partial class PurchaseReturnsListForm : Form
    {

        private readonly IPurchaseReturnService  _purchaseReturnService;
        public PurchaseReturnsListForm( IPurchaseReturnService purchaseReturnService)
        {
            InitializeComponent();

            _purchaseReturnService =
                purchaseReturnService;
        }

        private async void PurchaseReturnsListForm_Load(    object sender,    EventArgs e)
        {
            await LoadReturnsAsync();
        }

        private async Task LoadReturnsAsync()
        {
            try
            {
                var result =
                    await _purchaseReturnService
                        .GetAllAsync();

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(
                        result.Message);

                    return;
                }

                dgvPurchaseReturns.DataSource =
                    result.Data;
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(
                    ex.Message);
            }
        }

        private void ConfigureGrid()
        {
            DataGridViewHelper.ApplyStandardSettings(
                dgvPurchaseReturns);

            if (dgvPurchaseReturns.Columns.Count == 0)
                return;

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.PurchaseReturnId)]
                .Visible = false;

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.PurchaseId)]
                .Visible = false;

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.SupplierId)]
                .Visible = false;

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.ReturnNo)]
                .HeaderText = "Return No";

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.ReturnDate)]
                .HeaderText = "Date";

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.PurchaseNo)]
                .HeaderText = "Purchase No";

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.SupplierName)]
                .HeaderText = "Supplier";

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.TotalAmount)]
                .HeaderText = "Total";

            dgvPurchaseReturns.Columns[
                nameof(PurchaseReturnDto.Remarks)]
                .HeaderText = "Remarks";

            dgvPurchaseReturns.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async void txtSearch_TextChanged(    object sender,    EventArgs e)
        {
            await ApplySearchAsync();
        }

        private async Task ApplySearchAsync()
        {
            var result =
                await _purchaseReturnService
                    .GetAllAsync();

            if (!result.Success ||
                result.Data == null)
                return;

            string search =
                txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(search))
            {
                dgvPurchaseReturns.DataSource =
                    result.Data;

                ConfigureGrid();

                return;
            }

            var filtered =
                result.Data
                    .Where(x =>
                        x.ReturnNo.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.PurchaseNo.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.SupplierName.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

            dgvPurchaseReturns.DataSource =
                filtered;

            ConfigureGrid();
        }

        private int SelectedPurchaseReturnId
        {
            get
            {
                if (dgvPurchaseReturns.CurrentRow == null)
                    return 0;

                return Convert.ToInt32(
                    dgvPurchaseReturns.CurrentRow.Cells[
                        nameof(PurchaseReturnDto.PurchaseReturnId)]
                        .Value);
            }
        }

        private void btnView_Click(    object sender,    EventArgs e)
        {
            if (SelectedPurchaseReturnId == 0)
            {
                MessageBoxHelper.ShowError(
                    "Please select a purchase return.");

                return;
            }

            OpenSelectedPurchaseReturn();
        }

        private void OpenSelectedPurchaseReturn()
        {
            if (SelectedPurchaseReturnId == 0)
            {
                MessageBoxHelper.ShowError(
                    "Please select a purchase return.");

                return;
            }

            var form =
                Program.AppHost!
                    .Services
                    .GetRequiredService<
                        PurchaseReturnForm>();

            form.InitializeForView(
                SelectedPurchaseReturnId);

            form.MdiParent = MdiParent;

            form.Show();
        }

        private async void btnRefresh_Click(    object sender,    EventArgs e)
        {
            btnRefresh.Enabled = false;

            try
            {
                txtSearch.Clear();

                await LoadReturnsAsync();
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

    }
}
