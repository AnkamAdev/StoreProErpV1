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
    public partial class PurchaseListForm : Form
    {
        private readonly IPurchaseService _purchaseService;
        private readonly ISupplierService _supplierService;

        private readonly BindingSource _bindingSource = new();
        private bool _gridConfigured = false;
        public PurchaseListForm(  IPurchaseService purchaseService,  ISupplierService supplierService)
        {
            InitializeComponent();

            _purchaseService = purchaseService;
            _supplierService = supplierService;
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadPurchasesAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchPurchaseNo.Clear();

            ComboBoxHelper.SelectFirst(cmbSupplier);

            chkIncludeCancelled.Checked = false;

            dtpFromDate.Value = DateTime.Today.AddMonths(-1);

            dtpToDate.Value = DateTime.Today;

            await LoadAllPurchasesAsync();
        }

        private async void txtSearchPurchaseNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;

            await LoadPurchasesAsync();
        }

        private void UpdateRecordCount(int count)
        {
            lblRecordCount.Text = $"Records : {count}";
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            OpenSelectedPurchase();
        }

        private async void btnCancelPurchase_Click(object sender, EventArgs e)
        {
            if (SelectedPurchaseId == 0)
            {
                MessageBoxHelper.ShowWarning(
                    "Select a purchase.");

                return;
            }

            if (MessageBoxHelper.ShowQuestion(
                "Cancel this purchase?") != DialogResult.Yes)
                return;

            var result =
                await _purchaseService.CancelPurchaseAsync(
                    SelectedPurchaseId);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            MessageBoxHelper.ShowSuccess(result.Message);

            await LoadPurchasesAsync();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }

        private async void PurchaseListForm_Load(object sender, EventArgs e)
        {
            dgvPurchases.DataSource = _bindingSource;

            ConfigureGrid();

            await LoadSuppliersAsync();

            await LoadPurchasesAsync();
        }
        private async Task LoadSuppliersAsync()
        {
            var result = await _supplierService.GetActiveAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            //ComboBoxHelper.Bind(
            //    cmbSupplier,
            //    result.Data,
            //    nameof(SupplierDto.SupplierName),
            //    nameof(SupplierDto.SupplierId),
            //    true);   // <-- include "All"

            ComboBoxHelper.Bind(
                    cmbSupplier,
                    result.Data,
                    nameof(SupplierDto.SupplierName),
                    nameof(SupplierDto.SupplierId));
        }

        private void ConfigureGrid()
        {

            DataGridViewHelper.ApplyStandardSettings(dgvPurchases);

            dgvPurchases.AutoGenerateColumns = true;

        }

        private async Task LoadPurchasesAsync()
        {
            int? supplierId =
                ComboBoxHelper.SelectedValueAsInt(cmbSupplier);

            var result = await _purchaseService.SearchAsync(
                txtSearchPurchaseNo.Text.Trim(),
                supplierId,
                dtpFromDate.Value.Date,
                dtpToDate.Value.Date,
                chkIncludeCancelled.Checked);

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            _bindingSource.DataSource = result.Data;

            dgvPurchases.ClearSelection();

            UpdateRecordCount(result.Data.Count);
        }

        private async Task LoadAllPurchasesAsync()
        {
            int? supplierId =
                ComboBoxHelper.SelectedValueAsInt(cmbSupplier);

            var result = await _purchaseService.GetAllAsync();

            if (!result.Success)
            {
                MessageBoxHelper.ShowError(result.Message);
                return;
            }

            _bindingSource.DataSource = result.Data;

            dgvPurchases.ClearSelection();

            UpdateRecordCount(result.Data.Count);
        }

        private void dgvPurchases_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvPurchases_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (_gridConfigured)
                return;

            ConfigureGridColumns();

        }

        private void ConfigureGridColumns()
        {
            if (dgvPurchases.Columns.Count == 0)
                return;

            dgvPurchases.Columns[nameof(PurchaseDto.PurchaseId)]
                        .Visible = false;

            dgvPurchases.Columns[nameof(PurchaseDto.SupplierId)]
                        .Visible = false;

            dgvPurchases.Columns[nameof(PurchaseDto.Remarks)]
                        .Visible = false;

            dgvPurchases.Columns[nameof(PurchaseDto.PurchaseNo)]
                        .HeaderText = "Purchase No";

            dgvPurchases.Columns[nameof(PurchaseDto.PurchaseDate)]
                        .HeaderText = "Date";

            dgvPurchases.Columns[nameof(PurchaseDto.SupplierName)]
                        .HeaderText = "Supplier";

            dgvPurchases.Columns[nameof(PurchaseDto.InvoiceNo)]
                        .HeaderText = "Invoice No";

            dgvPurchases.Columns[nameof(PurchaseDto.TotalAmount)]
                        .HeaderText = "Total";

            dgvPurchases.Columns[nameof(PurchaseDto.IsCancelled)]
                        .HeaderText = "Cancelled";

            _gridConfigured = true;
        }

        private void dgvPurchases_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OpenSelectedPurchase();
        }

        private void OpenSelectedPurchase()
        {
            if (SelectedPurchaseId == 0)
                return;

            var form = Program.AppHost!
                .Services
                .GetRequiredService<PurchaseForm>();

            form.InitializeForView(SelectedPurchaseId);

            form.MdiParent = MdiParent;

            form.Show();
        }

        private int SelectedPurchaseId
        {
            get
            {
                if (dgvPurchases.CurrentRow == null)
                    return 0;

                return Convert.ToInt32(
                    dgvPurchases.CurrentRow.Cells[nameof(PurchaseDto.PurchaseId)]
                                .Value);
            }
        }

        private void dgvPurchases_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPurchases.CurrentRow == null)
                return;

            bool cancelled = Convert.ToBoolean(
                dgvPurchases.CurrentRow.Cells[
                    nameof(PurchaseDto.IsCancelled)].Value);

            btnCancelPurchase.Enabled = !cancelled;
        }

        private void dgvPurchases_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            bool cancelled = Convert.ToBoolean(
                dgvPurchases.Rows[e.RowIndex]
                    .Cells[nameof(PurchaseDto.IsCancelled)]
                    .Value);

            if (cancelled)
            {
                dgvPurchases.Rows[e.RowIndex]
                    .DefaultCellStyle.ForeColor = Color.Gray;
            }
        }

        private void OpenPurchaseReturn()
        {
            if (SelectedPurchaseId == 0)
            {
                MessageBoxHelper.ShowError(
                    "Please select a purchase.");

                return;
            }

            var form =
                Program.AppHost!
                    .Services
                    .GetRequiredService<PurchaseReturnForm>();

            form.InitializeForReturn(
                SelectedPurchaseId);

            form.MdiParent = MdiParent;

            form.Show();
        }

        private void btnPurchaseReturn_Click(object sender, EventArgs e)
        {
            OpenPurchaseReturn();
        }
    }
}
