using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;

namespace StoreProERP.Infrastructure.Helpers;

public static class ImageStorageHelper
{
    public static string ProductImageFolder
    {
        get
        {
            string folder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "ProductImages");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            return folder;
        }
    }

    public static string SaveProductImage(
        string sourceFile,
        string productCode)
    {
        if (string.IsNullOrWhiteSpace(sourceFile))
            return string.Empty;

        if (!File.Exists(sourceFile))
            return string.Empty;

        string extension = Path.GetExtension(sourceFile);

        string destination = Path.Combine(
            ProductImageFolder,
            $"{productCode}{extension}");

        File.Copy(sourceFile, destination, true);

        return Path.Combine(
            "ProductImages",
            $"{productCode}{extension}");
    }

    public static string GetFullImagePath(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return string.Empty;

        return Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            relativePath);
    }

    public static string? SaveImage(
    string? sourceFile,
    string folderName,
    string fileName)
    {
        if (string.IsNullOrWhiteSpace(sourceFile))
            return null;

        if (!File.Exists(sourceFile))
            return null;

        string folder =
            Path.Combine(Application.StartupPath, folderName);

        Directory.CreateDirectory(folder);

        string extension =
            Path.GetExtension(sourceFile);

        string destination =
            Path.Combine(folder, fileName + extension);

        if (File.Exists(destination))
        {
            var sourceInfo = new FileInfo(sourceFile);
            var destinationInfo = new FileInfo(destination);

            if (sourceInfo.Length == destinationInfo.Length)
                return destination;
        }

        File.Copy(sourceFile, destination, true);

        return destination;
    }

    public static void DeleteImage(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
            return;

        if (File.Exists(imagePath))
        {
            File.Delete(imagePath);
        }
    }
}
