namespace StoreProERP.Helpers; 

public static class MessageBoxHelper
{
    public static void ShowError(string message)
    {
        MessageBox.Show(
            message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    public static void ShowSuccess(string message)
    {
        MessageBox.Show(
            message,
            "Success",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public static void ShowWarning(string message)
    {
        MessageBox.Show(
            message,
            "Warning",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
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

    public static void ShowInformation(string message)
    {
        MessageBox.Show(
             message,
             "Information",
             MessageBoxButtons.OK,
             MessageBoxIcon.Information);
    }
    public static DialogResult ShowQuestion(
    string message)
    {
        return MessageBox.Show(
            message,
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
    }
}