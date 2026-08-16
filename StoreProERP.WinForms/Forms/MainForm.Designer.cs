namespace StoreProERP.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            menuMain = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            changePasswordToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            masterToolStripMenuItem = new ToolStripMenuItem();
            categoriesToolStripMenuItem = new ToolStripMenuItem();
            productsToolStripMenuItem = new ToolStripMenuItem();
            customersToolStripMenuItem = new ToolStripMenuItem();
            suppliersToolStripMenuItem = new ToolStripMenuItem();
            usersToolStripMenuItem = new ToolStripMenuItem();
            unitsToolStripMenuItem = new ToolStripMenuItem();
            brandsToolStripMenuItem = new ToolStripMenuItem();
            inventoryToolStripMenuItem = new ToolStripMenuItem();
            stockEntryToolStripMenuItem = new ToolStripMenuItem();
            stockAdjustmentToolStripMenuItem = new ToolStripMenuItem();
            stockTransferToolStripMenuItem = new ToolStripMenuItem();
            currentStockToolStripMenuItem = new ToolStripMenuItem();
            stockOverviewToolStripMenuItem = new ToolStripMenuItem();
            salesToolStripMenuItem = new ToolStripMenuItem();
            salesInvoiceToolStripMenuItem = new ToolStripMenuItem();
            salesReturnToolStripMenuItem = new ToolStripMenuItem();
            salesHistoryToolStripMenuItem = new ToolStripMenuItem();
            testInvoiceToolStripMenuItem = new ToolStripMenuItem();
            salesReturnListToolStripMenuItem = new ToolStripMenuItem();
            purchaseToolStripMenuItem = new ToolStripMenuItem();
            purchaseInvoiceToolStripMenuItem = new ToolStripMenuItem();
            purchaseReturnToolStripMenuItem = new ToolStripMenuItem();
            purchaseHistoryToolStripMenuItem = new ToolStripMenuItem();
            purchaseReturnListToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            salesReportToolStripMenuItem = new ToolStripMenuItem();
            purchaseReportToolStripMenuItem = new ToolStripMenuItem();
            stockReportToolStripMenuItem = new ToolStripMenuItem();
            customerReportToolStripMenuItem = new ToolStripMenuItem();
            administrationToolStripMenuItem = new ToolStripMenuItem();
            databaseConnectionToolStripMenuItem = new ToolStripMenuItem();
            backupDatabaseToolStripMenuItem = new ToolStripMenuItem();
            restoreDataToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem1 = new ToolStripMenuItem();
            companyInformationToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            transactionsToolStripMenuItem = new ToolStripMenuItem();
            purchaseToolStripMenuItem1 = new ToolStripMenuItem();
            newPurchaseToolStripMenuItem = new ToolStripMenuItem();
            purchaseListToolStripMenuItem = new ToolStripMenuItem();
            salesToolStripMenuItem1 = new ToolStripMenuItem();
            newSaleToolStripMenuItem = new ToolStripMenuItem();
            salesListToolStripMenuItem = new ToolStripMenuItem();
            toolMain = new ToolStrip();
            newSaletoolStripButton = new ToolStripButton();
            newPurchasetoolStripButton = new ToolStripButton();
            ProductstoolStripButton = new ToolStripButton();
            CustomerstoolStripButton = new ToolStripButton();
            SupplierstoolStripButton = new ToolStripButton();
            StocktoolStripButton = new ToolStripButton();
            statusStrip = new StatusStrip();
            lblCurrentUser = new ToolStripStatusLabel();
            lblDate = new ToolStripStatusLabel();
            lblDatabase = new ToolStripStatusLabel();
            lblStatus = new ToolStripStatusLabel();
            tmrClock = new System.Windows.Forms.Timer(components);
            menuMain.SuspendLayout();
            toolMain.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuMain
            // 
            menuMain.ImageScalingSize = new Size(24, 24);
            menuMain.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, masterToolStripMenuItem, inventoryToolStripMenuItem, salesToolStripMenuItem, purchaseToolStripMenuItem, reportsToolStripMenuItem, administrationToolStripMenuItem, helpToolStripMenuItem, transactionsToolStripMenuItem });
            menuMain.Location = new Point(0, 0);
            menuMain.Name = "menuMain";
            menuMain.Size = new Size(937, 33);
            menuMain.TabIndex = 1;
            menuMain.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { changePasswordToolStripMenuItem, logoutToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "File";
            // 
            // changePasswordToolStripMenuItem
            // 
            changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            changePasswordToolStripMenuItem.Size = new Size(249, 34);
            changePasswordToolStripMenuItem.Text = "ChangePassword";
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(249, 34);
            logoutToolStripMenuItem.Text = "Logout";
            logoutToolStripMenuItem.Click += logoutToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(249, 34);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // masterToolStripMenuItem
            // 
            masterToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { categoriesToolStripMenuItem, productsToolStripMenuItem, customersToolStripMenuItem, suppliersToolStripMenuItem, usersToolStripMenuItem, unitsToolStripMenuItem, brandsToolStripMenuItem });
            masterToolStripMenuItem.Name = "masterToolStripMenuItem";
            masterToolStripMenuItem.Size = new Size(82, 29);
            masterToolStripMenuItem.Text = "Master";
            // 
            // categoriesToolStripMenuItem
            // 
            categoriesToolStripMenuItem.Name = "categoriesToolStripMenuItem";
            categoriesToolStripMenuItem.Size = new Size(199, 34);
            categoriesToolStripMenuItem.Text = "Categories";
            categoriesToolStripMenuItem.Click += categoriesToolStripMenuItem_Click;
            // 
            // productsToolStripMenuItem
            // 
            productsToolStripMenuItem.Name = "productsToolStripMenuItem";
            productsToolStripMenuItem.Size = new Size(199, 34);
            productsToolStripMenuItem.Text = "Products";
            productsToolStripMenuItem.Click += productsToolStripMenuItem_Click;
            // 
            // customersToolStripMenuItem
            // 
            customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            customersToolStripMenuItem.Size = new Size(199, 34);
            customersToolStripMenuItem.Text = "Customers";
            customersToolStripMenuItem.Click += customersToolStripMenuItem_Click;
            // 
            // suppliersToolStripMenuItem
            // 
            suppliersToolStripMenuItem.Name = "suppliersToolStripMenuItem";
            suppliersToolStripMenuItem.Size = new Size(199, 34);
            suppliersToolStripMenuItem.Text = "Suppliers";
            suppliersToolStripMenuItem.Click += suppliersToolStripMenuItem_Click;
            // 
            // usersToolStripMenuItem
            // 
            usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            usersToolStripMenuItem.Size = new Size(199, 34);
            usersToolStripMenuItem.Text = "Users";
            // 
            // unitsToolStripMenuItem
            // 
            unitsToolStripMenuItem.Name = "unitsToolStripMenuItem";
            unitsToolStripMenuItem.Size = new Size(199, 34);
            unitsToolStripMenuItem.Text = "Units";
            unitsToolStripMenuItem.Click += unitsToolStripMenuItem_Click;
            // 
            // brandsToolStripMenuItem
            // 
            brandsToolStripMenuItem.Name = "brandsToolStripMenuItem";
            brandsToolStripMenuItem.Size = new Size(199, 34);
            brandsToolStripMenuItem.Text = "Brands";
            brandsToolStripMenuItem.Click += brandsToolStripMenuItem_Click;
            // 
            // inventoryToolStripMenuItem
            // 
            inventoryToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { stockEntryToolStripMenuItem, stockAdjustmentToolStripMenuItem, stockTransferToolStripMenuItem, currentStockToolStripMenuItem, stockOverviewToolStripMenuItem });
            inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
            inventoryToolStripMenuItem.Size = new Size(103, 29);
            inventoryToolStripMenuItem.Text = "Inventory";
            // 
            // stockEntryToolStripMenuItem
            // 
            stockEntryToolStripMenuItem.Name = "stockEntryToolStripMenuItem";
            stockEntryToolStripMenuItem.Size = new Size(254, 34);
            stockEntryToolStripMenuItem.Text = "Stock Entry";
            // 
            // stockAdjustmentToolStripMenuItem
            // 
            stockAdjustmentToolStripMenuItem.Name = "stockAdjustmentToolStripMenuItem";
            stockAdjustmentToolStripMenuItem.Size = new Size(254, 34);
            stockAdjustmentToolStripMenuItem.Text = "Stock Adjustment";
            // 
            // stockTransferToolStripMenuItem
            // 
            stockTransferToolStripMenuItem.Name = "stockTransferToolStripMenuItem";
            stockTransferToolStripMenuItem.Size = new Size(254, 34);
            stockTransferToolStripMenuItem.Text = "Stock Transfer";
            // 
            // currentStockToolStripMenuItem
            // 
            currentStockToolStripMenuItem.Name = "currentStockToolStripMenuItem";
            currentStockToolStripMenuItem.Size = new Size(254, 34);
            currentStockToolStripMenuItem.Text = "Current Stock";
            // 
            // stockOverviewToolStripMenuItem
            // 
            stockOverviewToolStripMenuItem.Name = "stockOverviewToolStripMenuItem";
            stockOverviewToolStripMenuItem.Size = new Size(254, 34);
            stockOverviewToolStripMenuItem.Text = "Stock Overview";
            stockOverviewToolStripMenuItem.Click += stockOverviewToolStripMenuItem_Click;
            // 
            // salesToolStripMenuItem
            // 
            salesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salesInvoiceToolStripMenuItem, salesReturnToolStripMenuItem, salesHistoryToolStripMenuItem, testInvoiceToolStripMenuItem, salesReturnListToolStripMenuItem });
            salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            salesToolStripMenuItem.Size = new Size(68, 29);
            salesToolStripMenuItem.Text = "Sales";
            // 
            // salesInvoiceToolStripMenuItem
            // 
            salesInvoiceToolStripMenuItem.Name = "salesInvoiceToolStripMenuItem";
            salesInvoiceToolStripMenuItem.Size = new Size(270, 34);
            salesInvoiceToolStripMenuItem.Text = "Sales Invoice";
            salesInvoiceToolStripMenuItem.Click += salesInvoiceToolStripMenuItem_Click;
            // 
            // salesReturnToolStripMenuItem
            // 
            salesReturnToolStripMenuItem.Name = "salesReturnToolStripMenuItem";
            salesReturnToolStripMenuItem.Size = new Size(270, 34);
            salesReturnToolStripMenuItem.Text = "Sales Return";
            // 
            // salesHistoryToolStripMenuItem
            // 
            salesHistoryToolStripMenuItem.Name = "salesHistoryToolStripMenuItem";
            salesHistoryToolStripMenuItem.Size = new Size(270, 34);
            salesHistoryToolStripMenuItem.Text = "Sales History";
            salesHistoryToolStripMenuItem.Click += salesHistoryToolStripMenuItem_Click;
            // 
            // testInvoiceToolStripMenuItem
            // 
            testInvoiceToolStripMenuItem.Name = "testInvoiceToolStripMenuItem";
            testInvoiceToolStripMenuItem.Size = new Size(270, 34);
            testInvoiceToolStripMenuItem.Text = "testInvoice";
            testInvoiceToolStripMenuItem.Click += testInvoiceToolStripMenuItem_Click;
            // 
            // salesReturnListToolStripMenuItem
            // 
            salesReturnListToolStripMenuItem.Name = "salesReturnListToolStripMenuItem";
            salesReturnListToolStripMenuItem.Size = new Size(270, 34);
            salesReturnListToolStripMenuItem.Text = "Sales Returns List";
            salesReturnListToolStripMenuItem.Click += salesReturnsListToolStripMenuItem_Click;
            // 
            // purchaseToolStripMenuItem
            // 
            purchaseToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { purchaseInvoiceToolStripMenuItem, purchaseReturnToolStripMenuItem, purchaseHistoryToolStripMenuItem, purchaseReturnListToolStripMenuItem });
            purchaseToolStripMenuItem.Name = "purchaseToolStripMenuItem";
            purchaseToolStripMenuItem.Size = new Size(98, 29);
            purchaseToolStripMenuItem.Text = "Purchase";
            // 
            // purchaseInvoiceToolStripMenuItem
            // 
            purchaseInvoiceToolStripMenuItem.Name = "purchaseInvoiceToolStripMenuItem";
            purchaseInvoiceToolStripMenuItem.Size = new Size(279, 34);
            purchaseInvoiceToolStripMenuItem.Text = "Purchase Invoice";
            purchaseInvoiceToolStripMenuItem.Click += purchaseInvoiceToolStripMenuItem_Click;
            // 
            // purchaseReturnToolStripMenuItem
            // 
            purchaseReturnToolStripMenuItem.Name = "purchaseReturnToolStripMenuItem";
            purchaseReturnToolStripMenuItem.Size = new Size(279, 34);
            purchaseReturnToolStripMenuItem.Text = "Purchase Return";
            // 
            // purchaseHistoryToolStripMenuItem
            // 
            purchaseHistoryToolStripMenuItem.Name = "purchaseHistoryToolStripMenuItem";
            purchaseHistoryToolStripMenuItem.Size = new Size(279, 34);
            purchaseHistoryToolStripMenuItem.Text = "Purchase History";
            purchaseHistoryToolStripMenuItem.Click += purchaseHistoryToolStripMenuItem_Click;
            // 
            // purchaseReturnListToolStripMenuItem
            // 
            purchaseReturnListToolStripMenuItem.Name = "purchaseReturnListToolStripMenuItem";
            purchaseReturnListToolStripMenuItem.Size = new Size(279, 34);
            purchaseReturnListToolStripMenuItem.Text = "Purchase Returns List";
            purchaseReturnListToolStripMenuItem.Click += purchaseReturnListToolStripMenuItem_Click;
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salesReportToolStripMenuItem, purchaseReportToolStripMenuItem, stockReportToolStripMenuItem, customerReportToolStripMenuItem });
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(89, 29);
            reportsToolStripMenuItem.Text = "Reports";
            // 
            // salesReportToolStripMenuItem
            // 
            salesReportToolStripMenuItem.Name = "salesReportToolStripMenuItem";
            salesReportToolStripMenuItem.Size = new Size(249, 34);
            salesReportToolStripMenuItem.Text = "Sales Report";
            // 
            // purchaseReportToolStripMenuItem
            // 
            purchaseReportToolStripMenuItem.Name = "purchaseReportToolStripMenuItem";
            purchaseReportToolStripMenuItem.Size = new Size(249, 34);
            purchaseReportToolStripMenuItem.Text = "Purchase Report";
            // 
            // stockReportToolStripMenuItem
            // 
            stockReportToolStripMenuItem.Name = "stockReportToolStripMenuItem";
            stockReportToolStripMenuItem.Size = new Size(249, 34);
            stockReportToolStripMenuItem.Text = "Stock Report";
            // 
            // customerReportToolStripMenuItem
            // 
            customerReportToolStripMenuItem.Name = "customerReportToolStripMenuItem";
            customerReportToolStripMenuItem.Size = new Size(249, 34);
            customerReportToolStripMenuItem.Text = "Customer Report";
            // 
            // administrationToolStripMenuItem
            // 
            administrationToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { databaseConnectionToolStripMenuItem, backupDatabaseToolStripMenuItem, restoreDataToolStripMenuItem, settingsToolStripMenuItem1, companyInformationToolStripMenuItem });
            administrationToolStripMenuItem.Name = "administrationToolStripMenuItem";
            administrationToolStripMenuItem.Size = new Size(145, 29);
            administrationToolStripMenuItem.Text = "Administration";
            // 
            // databaseConnectionToolStripMenuItem
            // 
            databaseConnectionToolStripMenuItem.Name = "databaseConnectionToolStripMenuItem";
            databaseConnectionToolStripMenuItem.Size = new Size(290, 34);
            databaseConnectionToolStripMenuItem.Text = "Database Connection";
            databaseConnectionToolStripMenuItem.Click += databaseConnectionToolStripMenuItem_Click;
            // 
            // backupDatabaseToolStripMenuItem
            // 
            backupDatabaseToolStripMenuItem.Name = "backupDatabaseToolStripMenuItem";
            backupDatabaseToolStripMenuItem.Size = new Size(290, 34);
            backupDatabaseToolStripMenuItem.Text = "Backup Database";
            backupDatabaseToolStripMenuItem.Click += backupDatabaseToolStripMenuItem_Click;
            // 
            // restoreDataToolStripMenuItem
            // 
            restoreDataToolStripMenuItem.Name = "restoreDataToolStripMenuItem";
            restoreDataToolStripMenuItem.Size = new Size(290, 34);
            restoreDataToolStripMenuItem.Text = "Restore Database";
            restoreDataToolStripMenuItem.Click += restoreDataToolStripMenuItem_Click;
            // 
            // settingsToolStripMenuItem1
            // 
            settingsToolStripMenuItem1.Name = "settingsToolStripMenuItem1";
            settingsToolStripMenuItem1.Size = new Size(290, 34);
            settingsToolStripMenuItem1.Text = "Settings";
            settingsToolStripMenuItem1.Click += settingsToolStripMenuItem1_Click;
            // 
            // companyInformationToolStripMenuItem
            // 
            companyInformationToolStripMenuItem.Name = "companyInformationToolStripMenuItem";
            companyInformationToolStripMenuItem.Size = new Size(290, 34);
            companyInformationToolStripMenuItem.Text = "Company Information";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(65, 29);
            helpToolStripMenuItem.Text = "Help";
            helpToolStripMenuItem.Click += helpToolStripMenuItem_Click;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(289, 34);
            aboutToolStripMenuItem.Text = " About StorePro ERP...";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // transactionsToolStripMenuItem
            // 
            transactionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { purchaseToolStripMenuItem1, salesToolStripMenuItem1 });
            transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            transactionsToolStripMenuItem.Size = new Size(124, 29);
            transactionsToolStripMenuItem.Text = "Transactions";
            // 
            // purchaseToolStripMenuItem1
            // 
            purchaseToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { newPurchaseToolStripMenuItem, purchaseListToolStripMenuItem });
            purchaseToolStripMenuItem1.Name = "purchaseToolStripMenuItem1";
            purchaseToolStripMenuItem1.Size = new Size(192, 34);
            purchaseToolStripMenuItem1.Text = "Purchases";
            purchaseToolStripMenuItem1.Click += purchaseToolStripMenuItem1_Click;
            // 
            // newPurchaseToolStripMenuItem
            // 
            newPurchaseToolStripMenuItem.Name = "newPurchaseToolStripMenuItem";
            newPurchaseToolStripMenuItem.Size = new Size(224, 34);
            newPurchaseToolStripMenuItem.Text = "New Purchase";
            newPurchaseToolStripMenuItem.Click += newPurchaseToolStripMenuItem_Click;
            // 
            // purchaseListToolStripMenuItem
            // 
            purchaseListToolStripMenuItem.Name = "purchaseListToolStripMenuItem";
            purchaseListToolStripMenuItem.Size = new Size(224, 34);
            purchaseListToolStripMenuItem.Text = "Purchase List";
            purchaseListToolStripMenuItem.Click += purchaseListToolStripMenuItem_Click;
            // 
            // salesToolStripMenuItem1
            // 
            salesToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { newSaleToolStripMenuItem, salesListToolStripMenuItem });
            salesToolStripMenuItem1.Name = "salesToolStripMenuItem1";
            salesToolStripMenuItem1.Size = new Size(192, 34);
            salesToolStripMenuItem1.Text = "Sales";
            // 
            // newSaleToolStripMenuItem
            // 
            newSaleToolStripMenuItem.Name = "newSaleToolStripMenuItem";
            newSaleToolStripMenuItem.Size = new Size(186, 34);
            newSaleToolStripMenuItem.Text = "New Sale";
            newSaleToolStripMenuItem.Click += newSaleToolStripMenuItem_Click;
            // 
            // salesListToolStripMenuItem
            // 
            salesListToolStripMenuItem.Name = "salesListToolStripMenuItem";
            salesListToolStripMenuItem.Size = new Size(186, 34);
            salesListToolStripMenuItem.Text = "Sales List";
            salesListToolStripMenuItem.Click += salesListToolStripMenuItem_Click;
            // 
            // toolMain
            // 
            toolMain.ImageScalingSize = new Size(24, 24);
            toolMain.Items.AddRange(new ToolStripItem[] { newSaletoolStripButton, newPurchasetoolStripButton, ProductstoolStripButton, CustomerstoolStripButton, SupplierstoolStripButton, StocktoolStripButton });
            toolMain.Location = new Point(0, 33);
            toolMain.Name = "toolMain";
            toolMain.Size = new Size(937, 34);
            toolMain.TabIndex = 2;
            toolMain.Text = "toolStrip1";
            // 
            // newSaletoolStripButton
            // 
            newSaletoolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            newSaletoolStripButton.Image = (Image)resources.GetObject("newSaletoolStripButton.Image");
            newSaletoolStripButton.ImageTransparentColor = Color.Magenta;
            newSaletoolStripButton.Name = "newSaletoolStripButton";
            newSaletoolStripButton.Size = new Size(88, 29);
            newSaletoolStripButton.Text = "New Sale";
            // 
            // newPurchasetoolStripButton
            // 
            newPurchasetoolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            newPurchasetoolStripButton.Image = (Image)resources.GetObject("newPurchasetoolStripButton.Image");
            newPurchasetoolStripButton.ImageTransparentColor = Color.Magenta;
            newPurchasetoolStripButton.Name = "newPurchasetoolStripButton";
            newPurchasetoolStripButton.Size = new Size(126, 29);
            newPurchasetoolStripButton.Text = "New Purchase";
            newPurchasetoolStripButton.Click += newPurchasetoolStripButton_Click;
            // 
            // ProductstoolStripButton
            // 
            ProductstoolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ProductstoolStripButton.Image = (Image)resources.GetObject("ProductstoolStripButton.Image");
            ProductstoolStripButton.ImageTransparentColor = Color.Magenta;
            ProductstoolStripButton.Name = "ProductstoolStripButton";
            ProductstoolStripButton.Size = new Size(86, 29);
            ProductstoolStripButton.Text = "Products";
            // 
            // CustomerstoolStripButton
            // 
            CustomerstoolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            CustomerstoolStripButton.Image = (Image)resources.GetObject("CustomerstoolStripButton.Image");
            CustomerstoolStripButton.ImageTransparentColor = Color.Magenta;
            CustomerstoolStripButton.Name = "CustomerstoolStripButton";
            CustomerstoolStripButton.Size = new Size(101, 29);
            CustomerstoolStripButton.Text = "Customers";
            // 
            // SupplierstoolStripButton
            // 
            SupplierstoolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            SupplierstoolStripButton.Image = (Image)resources.GetObject("SupplierstoolStripButton.Image");
            SupplierstoolStripButton.ImageTransparentColor = Color.Magenta;
            SupplierstoolStripButton.Name = "SupplierstoolStripButton";
            SupplierstoolStripButton.Size = new Size(89, 29);
            SupplierstoolStripButton.Text = "Suppliers";
            // 
            // StocktoolStripButton
            // 
            StocktoolStripButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            StocktoolStripButton.Image = (Image)resources.GetObject("StocktoolStripButton.Image");
            StocktoolStripButton.ImageTransparentColor = Color.Magenta;
            StocktoolStripButton.Name = "StocktoolStripButton";
            StocktoolStripButton.Size = new Size(59, 29);
            StocktoolStripButton.Text = "Stock";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(24, 24);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblCurrentUser, lblDate, lblDatabase, lblStatus });
            statusStrip.Location = new Point(0, 418);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(937, 32);
            statusStrip.TabIndex = 5;
            statusStrip.Text = "User:";
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(51, 25);
            lblCurrentUser.Text = "User:";
            // 
            // lblDate
            // 
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(49, 25);
            lblDate.Text = "Date";
            // 
            // lblDatabase
            // 
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(86, 25);
            lblDatabase.Text = "Database";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.Text = "Ready";
            // 
            // tmrClock
            // 
            tmrClock.Enabled = true;
            tmrClock.Interval = 1000;
            tmrClock.Tick += tmrClock_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 450);
            Controls.Add(statusStrip);
            Controls.Add(toolMain);
            Controls.Add(menuMain);
            IsMdiContainer = true;
            MainMenuStrip = menuMain;
            Name = "MainForm";
            Text = "StorePro ERP v1.0";
            WindowState = FormWindowState.Maximized;
            menuMain.ResumeLayout(false);
            menuMain.PerformLayout();
            toolMain.ResumeLayout(false);
            toolMain.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuMain;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem changePasswordToolStripMenuItem;
        private ToolStripMenuItem masterToolStripMenuItem;
        private ToolStripMenuItem inventoryToolStripMenuItem;
        private ToolStripMenuItem salesToolStripMenuItem;
        private ToolStripMenuItem purchaseToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem administrationToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem categoriesToolStripMenuItem;
        private ToolStripMenuItem productsToolStripMenuItem;
        private ToolStripMenuItem customersToolStripMenuItem;
        private ToolStripMenuItem suppliersToolStripMenuItem;
        private ToolStripMenuItem usersToolStripMenuItem;
        private ToolStripMenuItem stockEntryToolStripMenuItem;
        private ToolStripMenuItem stockAdjustmentToolStripMenuItem;
        private ToolStripMenuItem stockTransferToolStripMenuItem;
        private ToolStripMenuItem currentStockToolStripMenuItem;
        private ToolStripMenuItem salesInvoiceToolStripMenuItem;
        private ToolStripMenuItem salesReturnToolStripMenuItem;
        private ToolStripMenuItem salesHistoryToolStripMenuItem;
        private ToolStripMenuItem purchaseInvoiceToolStripMenuItem;
        private ToolStripMenuItem purchaseReturnToolStripMenuItem;
        private ToolStripMenuItem purchaseHistoryToolStripMenuItem;
        private ToolStripMenuItem salesReportToolStripMenuItem;
        private ToolStripMenuItem purchaseReportToolStripMenuItem;
        private ToolStripMenuItem stockReportToolStripMenuItem;
        private ToolStripMenuItem customerReportToolStripMenuItem;
        private ToolStripMenuItem backupDatabaseToolStripMenuItem;
        private ToolStripMenuItem restoreDataToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem1;
        private ToolStripMenuItem companyInformationToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStrip toolMain;
        private ToolStripButton newSaletoolStripButton;
        private ToolStripButton newPurchasetoolStripButton;
        private ToolStripButton ProductstoolStripButton;
        private ToolStripButton CustomerstoolStripButton;
        private ToolStripButton SupplierstoolStripButton;
        private ToolStripButton StocktoolStripButton;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblCurrentUser;
        private ToolStripStatusLabel lblDate;
        private ToolStripStatusLabel lblDatabase;
        private ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.Timer tmrClock;
        private ToolStripMenuItem unitsToolStripMenuItem;
        private ToolStripMenuItem brandsToolStripMenuItem;
        private ToolStripMenuItem transactionsToolStripMenuItem;
        private ToolStripMenuItem purchaseToolStripMenuItem1;
        private ToolStripMenuItem newPurchaseToolStripMenuItem;
        private ToolStripMenuItem purchaseListToolStripMenuItem;
        private ToolStripMenuItem salesToolStripMenuItem1;
        private ToolStripMenuItem newSaleToolStripMenuItem;
        private ToolStripMenuItem salesListToolStripMenuItem;
        private ToolStripMenuItem databaseConnectionToolStripMenuItem;
        private ToolStripMenuItem testInvoiceToolStripMenuItem;
        private ToolStripMenuItem stockOverviewToolStripMenuItem;
        private ToolStripMenuItem purchaseReturnListToolStripMenuItem;
        private ToolStripMenuItem salesReturnListToolStripMenuItem;
    }
}