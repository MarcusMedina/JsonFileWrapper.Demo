using MarcusMedina.IO.JsonFile;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Divider("JsonFile Demo – Save & Load with style");

var filename = "heroes";

Console.WriteLine($"Creating JsonFile<{typeof(List<string>).Name}> with filename '{filename}'");
Console.WriteLine("Data persists automatically on Dispose.\n");

// JsonFile<T> loads on construction, saves on Dispose
using (var file = new JsonFile<List<string>>(filename))
{
    // Auto-loads from heroes.json (or creates new List<string> if missing)
    file.Data ??= [];
    file.Data.Add("Marcus");
    file.Data.Add("Lyra");
    file.Data.Add("Clara");

    Console.WriteLine("Heroes added:");
    foreach (var hero in file.Data)
        Console.WriteLine($" - {hero}");
}

// After Dispose, data is saved to heroes.json
Console.WriteLine("\nSaved to heroes.json ✓");

// Load back using implicit conversion
using var reloaded = new JsonFile<List<string>>(filename);
List<string> heroes = reloaded; // implicit conversion to T

Console.WriteLine("\nReloaded heroes:");
foreach (var hero in heroes)
    Console.WriteLine($" - {hero}");

// Cleanup demo file
File.Delete("heroes.json");
Console.WriteLine("\nCleaned up heroes.json ✓");

Divider("DEMO COMPLETE – JsonFile<T> handles load/save automatically!");

void Divider(string title)
{
    Console.WriteLine("\n=============================================");
    Console.WriteLine(" " + title);
    Console.WriteLine("=============================================\n");
}
