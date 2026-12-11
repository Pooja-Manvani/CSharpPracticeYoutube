namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: Collections in C# — data that lives in memory.</summary>
public class CollectionsDemo : IDemo
{
    public string Title => "Collections: List, Dictionary, Queue, Stack";

    public void Run()
    {
        // List<T>: ordered, access by index (starts at 0)
        var names = new List<string> { "Asha", "Ravi" };
        names.Add("Meera");
        Console.WriteLine($"names[0] = {names[0]}, Count = {names.Count}");

        // Dictionary<TKey, TValue>: key -> value, fast lookup, keys are unique
        var ages = new Dictionary<string, int>();
        ages["Asha"] = 24;
        ages["Ravi"] = 31;
        Console.WriteLine($"ages[\"Asha\"] = {ages["Asha"]}");

        // Queue<T>: first in, first out (FIFO)
        var tickets = new Queue<int>();
        tickets.Enqueue(101);
        tickets.Enqueue(102);
        int next = tickets.Dequeue();
        Console.WriteLine($"Dequeue() returned {next} (first in)");

        // Stack<T>: last in, first out (LIFO)
        var undo = new Stack<string>();
        undo.Push("typed A");
        undo.Push("typed B");
        string last = undo.Pop();
        Console.WriteLine($"Pop() returned \"{last}\" (last in)");

        Console.WriteLine("All of this is in RAM — it disappears when the program ends. Next: files!");
    }
}
