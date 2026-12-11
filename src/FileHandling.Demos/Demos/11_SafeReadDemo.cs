namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: Best practices — using, Path.Combine, specific exceptions.</summary>
public class SafeReadDemo : IDemo
{
    public string Title => "Best practices: Path.Combine and specific exceptions";

    public void Run()
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "data", "users.txt");

        Console.WriteLine("First attempt (the 'data' folder does not exist yet):");
        SafeRead(path);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllLines(path, new[] { "asha", "ravi" });

        Console.WriteLine("Second attempt (after creating the file):");
        SafeRead(path);
    }

    private static void SafeRead(string path)
    {
        try
        {
            using var reader = new StreamReader(path);   // auto-closes
            Console.Write(reader.ReadToEnd());
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found - check the name.");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("The 'data' folder is missing.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("No permission to read this file.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"I/O problem: {ex.Message}");
        }
    }
}
