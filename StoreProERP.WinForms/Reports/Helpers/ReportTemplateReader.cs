using System.Reflection;

namespace StoreProERP.Reports.Helpers;

public static class ReportTemplateReader
{
    public static string ReadTemplate(string resourceName)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();

        using Stream stream =
            assembly.GetManifestResourceStream(resourceName)!;

        using StreamReader reader =
            new(stream);

        return reader.ReadToEnd();
    }
}