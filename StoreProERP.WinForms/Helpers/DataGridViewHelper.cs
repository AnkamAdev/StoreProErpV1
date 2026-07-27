using System.Windows.Forms;

namespace StoreProERP.Helpers;

public static class DataGridViewHelper
{
    public static void ApplyStandardSettings(DataGridView grid)
    {
        grid.SuspendLayout();

        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;

        grid.AutoGenerateColumns = true;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        grid.RowHeadersVisible = false;

        grid.EnableHeadersVisualStyles = false;

        grid.ClearSelection();

        grid.ResumeLayout();
    }

    public static void HideColumns(
        DataGridView grid,
        params string[] columnNames)
    {
        foreach (string column in columnNames)
        {
            if (grid.Columns.Contains(column))
            {
                grid.Columns[column].Visible = false;
            }
        }
    }

    public static void SetHeaderText(
        DataGridView grid,
        Dictionary<string, string> headers)
    {
        foreach (var header in headers)
        {
            if (grid.Columns.Contains(header.Key))
            {
                grid.Columns[header.Key].HeaderText = header.Value;
            }
        }
    }

    public static void SetColumnWidths(
        DataGridView grid,
        Dictionary<string, int> widths)
    {
        foreach (var width in widths)
        {
            if (grid.Columns.Contains(width.Key))
            {
                grid.Columns[width.Key].Width = width.Value;
            }
        }
    }

    public static void FormatCurrencyColumns(
        DataGridView grid,
        params string[] columnNames)
    {
        foreach (string column in columnNames)
        {
            if (grid.Columns.Contains(column))
            {
                grid.Columns[column].DefaultCellStyle.Format = "N2";
                grid.Columns[column].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
        }
    }

    public static void FormatDateColumns(
        DataGridView grid,
        params string[] columnNames)
    {
        foreach (string column in columnNames)
        {
            if (grid.Columns.Contains(column))
            {
                grid.Columns[column].DefaultCellStyle.Format = "dd-MMM-yyyy";
            }
        }
    }

    public static void FormatDateTimeColumns(
        DataGridView grid,
        params string[] columnNames)
    {
        foreach (string column in columnNames)
        {
            if (grid.Columns.Contains(column))
            {
                grid.Columns[column].DefaultCellStyle.Format =
                    "dd-MMM-yyyy HH:mm";
            }
        }
    }

    public static void FormatBooleanColumn(
    DataGridView grid,
    string columnName)
    {
        if (!grid.Columns.Contains(columnName))
            return;

        grid.Columns[columnName].DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;

        if (grid.Columns[columnName] is DataGridViewCheckBoxColumn checkBoxColumn)
        {
            checkBoxColumn.ThreeState = false;
        }
    }
}
