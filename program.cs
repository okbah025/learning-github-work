using System.Text.Json;

const string FilePath = "tasks.json";

var tasks = Load();
Console.WriteLine("=== Gestionnaire de tâches ===");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Lister   2. Ajouter   3. Terminer   4. Supprimer   0. Quitter");
    Console.Write("Choix : ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            Display();
            break;

        case "2":
            Console.Write("Titre de la tâche : ");
            var title = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(title))
            {
                tasks.Add(new TodoItem(title, false));
                Save();
                Console.WriteLine("Tâche ajoutée.");
            }
            break;

        case "3":
            Display();
            if (TryReadIndex(out var done))
            {
                tasks[done] = tasks[done] with { IsDone = true };
                Save();
                Console.WriteLine("Tâche terminée.");
            }
            break;

        case "4":
            Display();
            if (TryReadIndex(out var del))
            {
                tasks.RemoveAt(del);
                Save();
                Console.WriteLine("Tâche supprimée.");
            }
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Choix invalide.");
            break;
    }
}

void Display()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Aucune tâche.");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
        Console.WriteLine($"{i + 1}. [{(tasks[i].IsDone ? "x" : " ")}] {tasks[i].Title}");
}

bool TryReadIndex(out int index)
{
    index = -1;
    if (tasks.Count == 0) return false;

    Console.Write("Numéro : ");
    if (int.TryParse(Console.ReadLine(), out var n) && n >= 1 && n <= tasks.Count)
    {
        index = n - 1;
        return true;
    }

    Console.WriteLine("Numéro invalide.");
    return false;
}

List<TodoItem> Load() =>
    File.Exists(FilePath)
        ? JsonSerializer.Deserialize<List<TodoItem>>(File.ReadAllText(FilePath)) ?? []
        : [];

void Save() =>
    File.WriteAllText(FilePath, JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true }));

record TodoItem(string Title, bool IsDone);
