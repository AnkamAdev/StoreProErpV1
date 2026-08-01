namespace StoreProERP.Helpers;

public static class FormStateHelper
{
    public static void SetEditMode(
     Button btnSave,
     Button? btnUpdate,
     Button? btnDelete)
    {
        btnSave.Enabled = false;

        if (btnUpdate != null)
            btnUpdate.Enabled = true;

        if (btnDelete != null)
            btnDelete.Enabled = true;
    }

    public static void SetNewMode(
        Button btnSave,
        Button? btnUpdate,
        Button? btnDelete)
    {
        btnSave.Enabled = true;

        if (btnUpdate != null)
            btnUpdate.Enabled = false;

        if (btnDelete != null)
            btnDelete.Enabled = false;
    }
}