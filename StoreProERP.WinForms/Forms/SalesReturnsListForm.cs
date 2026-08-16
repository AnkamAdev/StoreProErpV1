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
    public partial class SalesReturnsListForm : Form
    {

        private readonly ISalesReturnService _salesReturnService;
        public SalesReturnsListForm(ISalesReturnService salesReturnService)
        {
            InitializeComponent();

            _salesReturnService =
                salesReturnService;
        }

        private void SetDefaultDateRange()
        {
            DateTime today = DateTime.Today;

            dtpFromDate.Value =
                new DateTime(
                    today.Year,
                    today.Month,
                    1);

            dtpToDate.Value = today;
        }

        private async void SalesReturnsListForm_Load(
    object sender,
    EventArgs e)
        {
            SetDefaultDateRange();

            await LoadReturnsAsync();
        }

        private async Task LoadReturnsAsync()
        {
            try
            {
                var result =
                    await _salesReturnService
                        .GetAllAsync();

                if (!result.Success)
                {
                    MessageBoxHelper.ShowError(
                        result.Message);

                    return;
                }

                dgvSalesReturns.DataSource =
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
                dgvSalesReturns);

            if (dgvSalesReturns.Columns.Count == 0)
                return;

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.SalesReturnId)]
                .Visible = false;

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.SaleId)]
                .Visible = false;

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.CustomerId)]
                .Visible = false;

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.ReturnNo)]
                .HeaderText = "Return No";

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.ReturnDate)]
                .HeaderText = "Date";

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.SaleNo)]
                .HeaderText = "Sale No";

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.CustomerName)]
                .HeaderText = "Customer";

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.TotalAmount)]
                .HeaderText = "Total";

            dgvSalesReturns.Columns[
                nameof(SalesReturnDto.Remarks)]
                .HeaderText = "Remarks";

            dgvSalesReturns.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async void btnSearch_Click(    object sender,    EventArgs e)
        {
            await ApplyFiltersAsync();
        }

        private async Task ApplyFiltersAsync()
        {
            var result =
                await _salesReturnService
                    .GetAllAsync();

            if (!result.Success ||
                result.Data == null)
            {
                MessageBoxHelper.ShowError(
                    result.Message);

                return;
            }

            DateTime fromDate =
                dtpFromDate.Value.Date;

            DateTime toDate =
                dtpToDate.Value.Date;

            if (fromDate > toDate)
            {
                MessageBoxHelper.ShowError(
                    "From Date cannot be later than To Date.");

                return;
            }

            string search =
                txtSearch.Text.Trim();

            var filtered =
                result.Data
                    .Where(x =>
                        x.ReturnDate.Date >= fromDate &&
                        x.ReturnDate.Date <= toDate)
                    .Where(x =>
                        string.IsNullOrWhiteSpace(search)
                        ||
                        x.ReturnNo.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.SaleNo.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase)
                        ||
                        x.CustomerName.Contains(
                            search,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

            dgvSalesReturns.DataSource =
                filtered;

            ConfigureGrid();
        }

        private async void btnClear_Click(    object sender,    EventArgs e)
        {
            txtSearch.Clear();

            SetDefaultDateRange();

            await ApplyFiltersAsync();
        }

        private async void btnRefresh_Click(    object sender,    EventArgs e)
        {
            btnRefresh.Enabled = false;

            try
            {
                await ApplyFiltersAsync();
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private int SelectedSalesReturnId
        {
            get
            {
                if (dgvSalesReturns.CurrentRow == null)
                    return 0;

                return Convert.ToInt32(
                    dgvSalesReturns.CurrentRow.Cells[
                        nameof(SalesReturnDto.SalesReturnId)
                    ].Value);
            }
        }

        private void btnView_Click(    object sender,    EventArgs e)
        {
            if (SelectedSalesReturnId == 0)
            {
                MessageBoxHelper.ShowError(
                    "Please select a sales return.");

                return;
            }

            OpenSelectedSalesReturn();
        }

        private void OpenSelectedSalesReturn()
        {
            if (SelectedSalesReturnId == 0)
                return;

            var form =
                Program.AppHost!
                    .Services
                    .GetRequiredService<
                        SalesReturnForm>();

            form.InitializeForView(
                SelectedSalesReturnId);

            form.MdiParent = MdiParent;

            form.Show();
        }

        private void btnClose_Click(    object sender,    EventArgs e)
        {
            Close();
        }

    }
}
