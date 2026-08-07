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
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
        }

        public void UpdateStatus(
    string message,
    int progress)
        {
            lblStatus.Text = message;
            lblVersion.Text =
    $"Version {Application.ProductVersion}";

            progressBar.Value = Math.Max(
                progressBar.Minimum,
                Math.Min(progressBar.Maximum, progress));

            Application.DoEvents();
        }



    }


}
