namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: The using statement — the file always gets closed.</summary>
public class UsingDemo : IDemo
{
    public string Title => "using: Dispose() runs even when an exception is thrown";

    public void Run()
    {
        // Classic form
        using (var writer = new StreamWriter("log.txt"))
        {
            writer.WriteLine("Started");
        }   // writer.Dispose() runs here

        // ...which the compiler turns into try/finally:
        var w = new StreamWriter("log.txt", append: true);
        try
        {
            w.WriteLine("Still running");
        }
        finally
        {
            w.Dispose();   // always runs, even on errors
        }

        // Prove it: throw in the middle of writing
        try
        {
            using var writer = new StreamWriter("log.txt", append: true);   // C# 8+ short form
            writer.WriteLine("About to fail...");
            throw new InvalidOperationException("Something went wrong!");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Caught: {ex.Message}");
        }

        // The file was flushed and closed, so we can open it again straight away:
        Console.WriteLine("log.txt now contains:");
        Console.Write(File.ReadAllText("log.txt"));
    }
}
