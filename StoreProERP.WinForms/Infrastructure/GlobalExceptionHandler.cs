namespace StoreProERP.Infrastructure;

public static class GlobalExceptionHandler
{
    public static void Handle(Exception ex)
    {
        MessageBox.Show(
            ex.Message,
            "Unexpected Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}