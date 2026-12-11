namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: Mini project — save a collection, load it back.</summary>
public class MiniProjectDemo : IDemo
{
    public string Title => "Mini project: save a List<Student> to CSV and load it back";

    public void Run()
    {
        var students = new List<Student>
        {
            new("Asha", 91), new("Ravi", 78), new("Meera", 85)
        };

        // SAVE: collection -> lines -> file
        File.WriteAllLines("students.csv",
            students.Select(s => $"{s.Name},{s.Marks}"));

        // LOAD: file -> lines -> collection
        List<Student> loaded = File.ReadAllLines("students.csv")
            .Select(line => line.Split(','))
            .Select(p => new Student(p[0], int.Parse(p[1])))
            .ToList();

        Console.WriteLine($"Loaded {loaded.Count} students");
        foreach (var s in loaded)
            Console.WriteLine($"  {s.Name,-6} {s.Marks}");
        Console.WriteLine($"Average marks: {loaded.Average(s => s.Marks):F1}");
    }

    private record Student(string Name, int Marks);
}
