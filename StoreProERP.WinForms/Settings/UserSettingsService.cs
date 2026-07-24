using System.Text.Json;

namespace StoreProERP.Settings;

public class UserSettingsService
{
    private readonly string _fileName;

    public UserSettingsService()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StoreProERP");

        // Create the folder if it doesn't exist
        Directory.CreateDirectory(folder);

        _fileName = Path.Combine(folder, "usersettings.json");
    }

    public UserSettings Load()
    {
        if (!File.Exists(_fileName))
            return new UserSettings();

        string json = File.ReadAllText(_fileName);

        return JsonSerializer.Deserialize<UserSettings>(json)
               ?? new UserSettings();
    }

    public void Save(UserSettings settings)
    {
        string json = JsonSerializer.Serialize(
            settings,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(_fileName, json);
    }
}