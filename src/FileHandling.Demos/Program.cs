using FileHandling.Demos;
using FileHandling.Demos.Demos;

// All demos read and write inside a "playground" folder next to the executable,
// so they can use short relative paths like "diary.txt" without littering your disk.
string playground = Path.Combine(AppContext.BaseDirectory, "playground");
Directory.CreateDirectory(playground);
Directory.SetCurrentDirectory(playground);

IDemo[] demos =
{
    new CollectionsDemo(),
    new FileStreamDemo(),
    new UsingDemo(),
    new StreamReaderWriterDemo(),
    new FileClassDemo(),
    new TextWriterReaderDemo(),
    new BinaryWriterReaderDemo(),
    new StringWriterReaderDemo(),
    new FileInfoDemo(),
    new DirectoryInfoDemo(),
    new SafeReadDemo(),
    new MiniProjectDemo(),
};

// Non-interactive: dotnet run -- all   |   dotnet run -- 4
if (args.Length > 0)
{
    if (args[0] == "all")
        for (int i = 0; i < demos.Length; i++) Run(i);
    else if (int.TryParse(args[0], out int n) && n >= 1 && n <= demos.Length)
        Run(n - 1);
    else
        Console.WriteLine($"Unknown demo '{args[0]}'. Use a number 1-{demos.Length} or 'all'.");
    return;
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== File Handling in C# — Practice Demos ===");
    for (int i = 0; i < demos.Length; i++)
        Console.WriteLine($"{i + 1,3}. {demos[i].Title}");
    Console.WriteLine("  a. Run all");
    Console.WriteLine("  q. Quit");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine()?.Trim().ToLowerInvariant();
    if (choice is null or "q") break;
    if (choice == "a")
        for (int i = 0; i < demos.Length; i++) Run(i);
    else if (int.TryParse(choice, out int n) && n >= 1 && n <= demos.Length)
        Run(n - 1);
    else
        Console.WriteLine("Please type a number from the list, 'a' or 'q'.");
}

void Run(int index)
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"--- {index + 1}. {demos[index].Title} ---");
    Console.ResetColor();
    try
    {
        demos[index].Run();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Demo failed: {ex.GetType().Name}: {ex.Message}");
        Console.ResetColor();
    }
    Console.WriteLine($"(files are in {Directory.GetCurrentDirectory()})");
}
