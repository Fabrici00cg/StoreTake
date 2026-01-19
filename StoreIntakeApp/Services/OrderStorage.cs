using System.Text.Json;
using StoreIntakeApp.Models;

namespace StoreIntakeApp.Services;

public class OrderStorage
{
    private readonly string _filePath;

    public OrderStorage()
    {
        // Intentionally using CurrentDirectory to keep the project simple.
        _filePath = Path.Combine(Environment.CurrentDirectory, "orders.json");
    }

    public List<OrderEntry> Load()
    {
        if (!File.Exists(_filePath))
            return [];

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<OrderEntry>>(json) ?? [];
    }

    public void Save(IEnumerable<OrderEntry> orders)
    {
        var json = JsonSerializer.Serialize(orders, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
    }
}

