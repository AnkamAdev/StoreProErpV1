namespace StoreProERP.Helpers;

public static class FormStateHelper
{
    public static void SetEditMode(
        Button btnSave,
        Button btnUpdate,
        Button btnDelete)
    {
        btnSave.Enabled = false;
        btnUpdate.Enabled = true;
        btnDelete.Enabled = true;
    }

    public static void SetNewMode(
        Button btnSave,
        Button btnUpdate,
        Button btnDelete)
    {
        btnSave.Enabled = true;
        btnUpdate.Enabled = false;
        btnDelete.Enabled = false;
    }
}