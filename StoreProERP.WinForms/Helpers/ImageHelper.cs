using System.Drawing;
using System.Windows.Forms;

namespace StoreProERP.Helpers;

public static class ImageHelper
{
    public static string? BrowseImage()
    {
        using OpenFileDialog dialog = new();

        dialog.Title = "Select Image";

        dialog.Filter =
            "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

        dialog.Multiselect = false;

        return dialog.ShowDialog() == DialogResult.OK
            ? dialog.FileName
            : null;
    }

    public static void LoadImage(
        PictureBox pictureBox,
        string? imagePath)
    {
        pictureBox.Image?.Dispose();
        pictureBox.Image = null;

        if (string.IsNullOrWhiteSpace(imagePath))
            return;

        if (!File.Exists(imagePath))
            return;

        byte[] bytes = File.ReadAllBytes(imagePath);

        using MemoryStream ms = new(bytes);

        pictureBox.Image = Image.FromStream(ms);
    }

    public static void ClearImage(PictureBox pictureBox)
    {
        pictureBox.Image?.Dispose();
        pictureBox.Image = null;
    }
}