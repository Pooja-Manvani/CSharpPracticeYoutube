namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: File Class — static one-liners.</summary>
public class FileClassDemo : IDemo
{
    public string Title => "File class: WriteAllLines, AppendAllText, ReadAllLines, Copy, Move, Delete";

    public void Run()
    {
        string path = "shopping.txt";

        File.WriteAllLines(path, new[] { "Milk", "Bread" });
        File.AppendAllText(path, "Eggs" + Environment.NewLine);

        if (File.Exists(path))
        {
            string[] items = File.ReadAllLines(path);
            foreach (string item in items)
                Console.WriteLine($"- {item}");
        }

        string all = File.ReadAllText(path);   // one big string
        Console.WriteLine($"ReadAllText length: {all.Length} characters");

        // ReadLines is lazy: it reads one line at a time (better for huge files)
        int count = File.ReadLines(path).Count();
        Console.WriteLine($"ReadLines counted {count} lines");

        File.Copy(path, "backup.txt", overwrite: true);
        File.Move("backup.txt", "backup-renamed.txt", overwrite: true);
        Console.WriteLine($"backup-renamed.txt exists? {File.Exists("backup-renamed.txt")}");

        File.Delete("backup-renamed.txt");
        Console.WriteLine($"After Delete, exists? {File.Exists("backup-renamed.txt")}");
    }
}
