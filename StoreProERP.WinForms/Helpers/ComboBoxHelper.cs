using System.Windows.Forms;

namespace StoreProERP.Helpers;

public static class ComboBoxHelper
{
    /// <summary>
    /// Configures a ComboBox for lookup data.
    /// </summary>
    public static void Configure(
        ComboBox comboBox,
        string displayMember,
        string valueMember)
    {
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;

        comboBox.DisplayMember = displayMember;

        comboBox.ValueMember = valueMember;
    }

    /// <summary>
    /// Binds a list to a ComboBox.
    /// </summary>
    public static void Bind<T>(
        ComboBox comboBox,
        List<T> data,
        string displayMember,
        string valueMember)
    {
        Configure(comboBox, displayMember, valueMember);

        comboBox.DataSource = null;

        comboBox.DataSource = data;
    }

    public static void Bind<T>(
    ComboBox comboBox,
    List<T> data,
    string displayMember,
    string valueMember,
    T allItem)
    {
        Configure(comboBox, displayMember, valueMember);

        List<T> items = new();

        items.Add(allItem);

        items.AddRange(data);

        comboBox.DataSource = null;

        comboBox.DataSource = items;
    }

    /// <summary>
    /// Clears a ComboBox.
    /// </summary>
    public static void Clear(ComboBox comboBox)
    {
        comboBox.DataSource = null;
    }

    /// <summary>
    /// Selects the first item.
    /// </summary>
    public static void SelectFirst(ComboBox comboBox)
    {
        if (comboBox.Items.Count > 0)
            comboBox.SelectedIndex = 0;
    }

    /// <summary>
    /// Selects a value.
    /// </summary>
    public static void SetSelectedValue(
        ComboBox comboBox,
        object? value)
    {
        if (value != null)
            comboBox.SelectedValue = value;
    }

    /// <summary>
    /// Gets the selected integer value.
    /// </summary>
    public static int GetSelectedInt(ComboBox comboBox)
    {
        if (comboBox.SelectedValue == null)
            return 0;

        return Convert.ToInt32(comboBox.SelectedValue);
    }

    public static int? SelectedValueAsInt(ComboBox comboBox)
    {
        if (comboBox.SelectedValue == null)
            return null;

        if (!int.TryParse(comboBox.SelectedValue.ToString(), out int value))
            return null;

        return value == 0 ? null : value;
    }

    public static void SelectValue(
    ComboBox comboBox,
    object value)
    {
        comboBox.SelectedValue = value;
    }

    public static void BindWithAll<T>(
    ComboBox comboBox,
    List<T> data,
    string displayMember,
    string valueMember,
    T allItem)
    {
        Configure(comboBox, displayMember, valueMember);

        List<T> items = new();

        items.Add(allItem);

        items.AddRange(data);

        comboBox.DataSource = null;

        comboBox.DataSource = items;
    }
}