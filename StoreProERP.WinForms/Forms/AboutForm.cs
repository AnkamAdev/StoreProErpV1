using StoreProERP.Helpers;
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
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
        }

        private void AboutForm_Load(
    object sender,
    EventArgs e)
        {


            lblTitle.Text = "StorePro ERP";

            lblVersion.Text =
                $"Version : {Application.ProductVersion}";

            lblBuildDate.Text =
                $"Build : {File.GetLastWriteTime(Application.ExecutablePath):dd-MMM-yyyy HH:mm}";

            lblDotNet.Text =
                $".NET : {Environment.Version}";

            lblCompany.Text =
                "Company : OpenAI Demo";

            var db = DatabaseInfoHelper.GetDatabaseInfo();

            lblServer.Text =
                $"Server : {db.Server}";

            lblDatabase.Text =
                $"Database : {db.Database}";
        }
    }


}
