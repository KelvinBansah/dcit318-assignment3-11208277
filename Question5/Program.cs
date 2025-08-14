using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// 5a. Immutable Inventory Record
public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

// 5b. Marker Interface
public interface IInventoryEntity
{
    int Id { get; }
}

// 5c. Generic Inventory Logger
public class InventoryLogger<T> where T : IInventoryEntity
{
    private readonly List<T> _log = new();
    private readonly string _filePath;

    public InventoryLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Add(T item) => _log.Add(item);

    public List<T> GetAll() => new List<T>(_log);

    public void SaveToFile()
    {
        try
        {
            var json = JsonSerializer.Serialize(_log, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
            Console.WriteLine($"Data saved to {_filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Error Saving] {ex.Message}");
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                Console.WriteLine($"No file found at {_filePath}");
                return;
            }

            var json = File.ReadAllText(_filePath);
            var items = JsonSerializer.Deserialize<List<T>>(json);

            if (items != null)
            {
                _log.Clear();
                _log.AddRange(items);
                Console.WriteLine($"Loaded {_log.Count} items from {_filePath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Error Loading] {ex.Message}");
        }
    }
}

// 5f. InventoryApp
public class InventoryApp
{
    private readonly InventoryLogger<InventoryItem> _logger;

    public InventoryApp(string filePath)
    {
        _logger = new InventoryLogger<InventoryItem>(filePath);
    }

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "Laptop", 5, DateTime.Now));
        _logger.Add(new InventoryItem(2, "Desk Chair", 12, DateTime.Now));
        _logger.Add(new InventoryItem(3, "Mouse", 30, DateTime.Now));
        _logger.Add(new InventoryItem(4, "Keyboard", 15, DateTime.Now));
    }

    public void SaveData() => _logger.SaveToFile();

    public void LoadData() => _logger.LoadFromFile();

    public void PrintAllItems()
    {
        var items = _logger.GetAll();
        if (items.Count == 0)
        {
            Console.WriteLine("No items found.");
            return;
        }

        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Qty: {item.Quantity}, Date Added: {item.DateAdded:yyyy-MM-dd}");
        }
    }
}

// Main
public class Program
{
    public static void Main()
    {
        string filePath = "inventory.json";

        var app = new InventoryApp(filePath);

        // Seed and save data
        app.SeedSampleData();
        app.SaveData();

        // Simulate a new session
        Console.WriteLine("\n--- Simulating new session ---\n");
        var newApp = new InventoryApp(filePath);
        newApp.LoadData();
        newApp.PrintAllItems();
    }
}
