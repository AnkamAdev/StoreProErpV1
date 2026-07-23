namespace StoreProERP.Helpers;

public static class MessageHelper
{
    public static void Information(string message)
    {
        MessageBox.Show(
            message,
            "Information",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public static void Error(string message)
    {
        MessageBox.Show(
            message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    public static bool Confirm(string message)
    {
        return MessageBox.Show(
            message,
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
            == DialogResult.Yes;
    }
}