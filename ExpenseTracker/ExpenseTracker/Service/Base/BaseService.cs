using System.Text.Json;

namespace ExpenseTracker.Service.Base;

public class BaseService<T> where T : class
{
    protected static List<T> GetAll(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        var json = File.ReadAllText(filePath);

        var result = JsonSerializer.Deserialize<List<T>>(json);
        
        return result ?? [];
    }

    protected static void SaveAll(List<T> entity, string directoryPath, string filePath)
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        var json = JsonSerializer.Serialize(entity);

        File.WriteAllText(filePath, json);
    }

    protected static int GetIdValue(List<T> entity)
    {
        if (entity.Count == 0) return 1;

        return entity.Count + 1;
    }
}