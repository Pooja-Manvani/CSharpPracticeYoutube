namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: StreamReader and StreamWriter — text made easy.</summary>
public class StreamReaderWriterDemo : IDemo
{
    public string Title => "StreamReader & StreamWriter: write, append, read line by line";

    public void Run()
    {
        string path = "diary.txt";

        // Write (creates or overwrites the file)
        using (var writer = new StreamWriter(path))
        {
            writer.WriteLine("Day 1: Learned streams");
            writer.WriteLine("Day 2: Learned readers");
        }

        // Append: add to the end instead of overwriting
        using (var writer = new StreamWriter(path, append: true))
            writer.WriteLine("Day 3: Appending works!");

        // Read line by line (great for big files)
        using (var reader = new StreamReader(path))
        {
            string? line;
            int number = 1;
            while ((line = reader.ReadLine()) != null)
                Console.WriteLine($"{number++}: {line}");
        }
    }
}
