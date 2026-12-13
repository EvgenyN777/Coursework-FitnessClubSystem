using System.Text.Encodings.Web;
using System.Text.Json;

namespace FitnessClubSystem.Storage;

public class DataStorage
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public DataStorage(string filePath = "club_data.json")
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь к файлу данных не может быть пустым.");

        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    public ClubData Load()
    {
        try
        {
            if (!File.Exists(_filePath))
                return new ClubData();

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
                return new ClubData();

            return JsonSerializer.Deserialize<ClubData>(json, _options) ?? new ClubData();
        }
        catch (Exception ex)
        {
            throw new IOException($"Ошибка при загрузке данных из файла '{_filePath}': {ex.Message}", ex);
        }
    }

    public void Save(ClubData data)
    {
        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            throw new IOException($"Ошибка при сохранении данных в файл '{_filePath}': {ex.Message}", ex);
        }
    }
}
