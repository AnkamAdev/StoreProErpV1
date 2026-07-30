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

    public static string? BrowseImage(PictureBox pictureBox)
    {
        using OpenFileDialog dialog = new();

        dialog.Filter =
            "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

        dialog.Title = "Select Image";

        if (dialog.ShowDialog() != DialogResult.OK)
            return null;

        pictureBox.Image?.Dispose();

        pictureBox.Image = Image.FromFile(dialog.FileName);

        return dialog.FileName;
    }


    public static void LoadImage(
        PictureBox pictureBox,
        string? imagePath)
    {
        if (pictureBox.Image != null)
        {
            pictureBox.Image.Dispose();
            pictureBox.Image = null;
        }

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