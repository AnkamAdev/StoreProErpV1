using Microsoft.Extensions.DependencyInjection;
using StoreProERP.Forms.Master;
using StoreProERP.Infrastructure.Session;
using StoreProERP.Reports.Viewers;
using StoreProERP.Services.Sales;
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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            lblCurrentUser.Text = $"User : {SessionManager.Current?.FullName}";

            lblDatabase.Text = "Database : Connected";

            lblStatus.Text = "Ready";

            base.OnLoad(e);

            if (SessionManager.Current != null)
            {
                Text = $"StorePro ERP v1.0 - Welcome {SessionManager.Current.FullName}";
            }
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dd-MMM-yyyy  hh:mm:ss tt");
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SessionManager.Logout();

            Hide();

            var loginForm =
                Program.AppHost!
                       .Services
                       .GetRequiredService<LoginForm>();

            loginForm.ShowDialog();

            Close();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void categoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
        .OfType<CategoryForm>()
        .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                              .Services
                              .GetRequiredService<CategoryForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
       .OfType<ProductForm>()
       .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                              .Services
                              .GetRequiredService<ProductForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
                  .OfType<CustomerForm>()
                  .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                              .Services
                              .GetRequiredService<CustomerForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void suppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
                  .OfType<SupplierForm>()
                  .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                              .Services
                              .GetRequiredService<SupplierForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void unitsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
                  .OfType<UnitForm>()
                  .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                              .Services
                              .GetRequiredService<UnitForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void brandsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
                  .OfType<BrandForm>()
                  .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                              .Services
                              .GetRequiredService<BrandForm>();

            form.MdiParent = this;

            form.Show(); ;
        }

        private void newPurchasetoolStripButton_Click(object sender, EventArgs e)
        {

        }

        private void purchaseInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
                  .OfType<PurchaseForm>()
                  .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                              .Services
                              .GetRequiredService<PurchaseForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void purchaseToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void newPurchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
                  .OfType<PurchaseForm>()
                  .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                              .Services
                              .GetRequiredService<PurchaseForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void purchaseListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
    .OfType<PurchaseListForm>()
    .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                .Services
                .GetRequiredService<PurchaseListForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void newSaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
    .OfType<SalesForm>()
    .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                .Services
                .GetRequiredService<SalesForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void salesListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var existingForm = MdiChildren
    .OfType<SalesListForm>()
    .FirstOrDefault();

            if (existingForm != null)
            {
                existingForm.Activate();
                return;
            }

            var form = Program.AppHost!
                .Services
                .GetRequiredService<SalesListForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using AboutForm form = new();

            form.ShowDialog(this);
        }

        private void databaseConnectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope = Program.AppHost!
                .Services
                .CreateScope();

            var form = scope.ServiceProvider
                .GetRequiredService<ConnectionSettingsForm>();

            form.ShowDialog(this);
        }

        private void backupDatabaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope =
       Program.AppHost.Services.CreateScope();

            var form =
                scope.ServiceProvider
                     .GetRequiredService<BackupDatabaseForm>();

            form.ShowDialog(this);
        }

        private void restoreDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var scope = Program.AppHost.Services.CreateScope();

            var form =
                scope.ServiceProvider
                     .GetRequiredService<RestoreDatabaseForm>();

            form.ShowDialog(this);
        }

        private void testInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var saleService =
    Program.AppHost!
        .Services
        .GetRequiredService<ISaleService>();

            var form =
                new InvoiceViewerForm(
                    saleService,
                    1);

            form.ShowDialog();
        }

        private void stockOverviewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form =
        Program.AppHost!
            .Services
            .GetRequiredService<StockOverviewForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void salesInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void purchaseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void settingsToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void purchaseReturnListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = Program.AppHost!
                    .Services
                    .GetRequiredService<
                        PurchaseReturnsListForm>();

            form.MdiParent = this;
            form.Show();
        }


        private void salesReturnsListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form =
                Program.AppHost!
                    .Services
                    .GetRequiredService<
                        SalesReturnsListForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void stockMovementListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form =
        Program.AppHost!
            .Services
            .GetRequiredService<
                StockMovementListForm>();

            form.MdiParent = this;

            form.Show();
        }

        private void newSaleToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
    }
}
