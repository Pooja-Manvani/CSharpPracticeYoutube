namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: TextWriter and TextReader — one method, any destination.</summary>
public class TextWriterReaderDemo : IDemo
{
    public string Title => "TextWriter & TextReader: polymorphism with screen, file and string";

    public void Run()
    {
        // Same method, three destinations
        PrintReport(Console.Out);                      // screen

        using (TextWriter file = new StreamWriter("report.txt"))
            PrintReport(file);                         // file

        var sw = new StringWriter();
        PrintReport(sw);                               // string
        string text = sw.ToString();
        Console.WriteLine($"StringWriter captured {text.Length} characters");

        // Reading works the same way through TextReader
        Console.WriteLine("Read back from report.txt:");
        using (TextReader reader = File.OpenText("report.txt"))
            Console.Write(reader.ReadToEnd());

        // ...and the same reading method works on a string too
        Console.WriteLine($"Lines in the string: {CountLines(new StringReader(text))}");
    }

    private static void PrintReport(TextWriter output)
    {
        output.WriteLine("=== Sales Report ===");
        output.WriteLine("Total: 42 orders");
    }

    private static int CountLines(TextReader reader)
    {
        int count = 0;
        while (reader.ReadLine() != null) count++;
        return count;
    }
}
