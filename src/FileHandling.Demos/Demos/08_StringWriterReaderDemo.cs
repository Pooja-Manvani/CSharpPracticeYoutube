namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: StringWriter and StringReader — text without a file.</summary>
public class StringWriterReaderDemo : IDemo
{
    public string Title => "StringWriter & StringReader: build and parse a CSV in memory";

    public void Run()
    {
        // Build text in memory
        var sw = new StringWriter();
        sw.WriteLine("Name,Marks");
        sw.WriteLine("Asha,91");
        sw.WriteLine("Ravi,78");
        string csv = sw.ToString();

        // Read it back line by line
        using (var sr = new StringReader(csv))
        {
            sr.ReadLine();                        // skip the header
            string? row;
            while ((row = sr.ReadLine()) != null)
            {
                string[] parts = row.Split(',');
                Console.WriteLine($"{parts[0]} scored {parts[1]}");
            }
        }

        Console.WriteLine($"The whole CSV was {csv.Length} characters, built and parsed without touching the disk.");
    }
}
