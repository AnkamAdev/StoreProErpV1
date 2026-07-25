using System.Windows.Forms;

namespace StoreProERP.Forms.Common;

public class BaseForm : Form
{
    protected void ShowSuccess(string message)
    {
        MessageBox.Show(
            message,
            "StorePro ERP",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    protected void ShowError(string message)
    {
        MessageBox.Show(
            message,
            "StorePro ERP",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    protected bool ShowConfirm(string message)
    {
        return MessageBox.Show(
            message,
            "StorePro ERP",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
            == DialogResult.Yes;
    }

    protected void ShowWarning(string message)
    {
        MessageBox.Show(
            message,
            "StorePro ERP",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    protected bool ValidateRequired(TextBox textBox, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(textBox.Text))
        {
            ShowWarning($"{fieldName} is required.");
            textBox.Focus();
            return false;
        }

        return true;
    }

    protected override bool ProcessCmdKey(
    ref Message msg,
    Keys keyData)
    {
        if (keyData == Keys.Enter)
        {
            SelectNextControl(
                ActiveControl!,
                true,
                true,
                true,
                true);

            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}