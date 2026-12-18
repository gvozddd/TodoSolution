using System.Text.Json;
using System.IO;

public void Save(string path)
{
    var json = JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(path, json);
}

public static TodoList Load(string path)
{
    var list = new TodoList();
    if (!File.Exists(path)) return list;

    var json = File.ReadAllText(path);
    var items = JsonSerializer.Deserialize<List<TodoItem>>(json);
    if (items != null)
    {
        list._items.AddRange(items);
    }
    return list;
}