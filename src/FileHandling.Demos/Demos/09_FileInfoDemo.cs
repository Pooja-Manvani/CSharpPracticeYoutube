namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: FileInfo Class — an ID card for one file.</summary>
public class FileInfoDemo : IDemo
{
    public string Title => "FileInfo: properties, CopyTo, MoveTo and Refresh";

    public void Run()
    {
        if (!File.Exists("diary.txt"))
            File.WriteAllLines("diary.txt", new[] { "Day 1: Learned streams", "Day 2: Learned readers", "Day 3: Appending works!" });

        var info = new FileInfo("diary.txt");

        if (info.Exists)
        {
            Console.WriteLine($"Name:      {info.Name}");
            Console.WriteLine($"Extension: {info.Extension}");
            Console.WriteLine($"Size:      {info.Length} bytes");
            Console.WriteLine($"Folder:    {info.DirectoryName}");
            Console.WriteLine($"Created:   {info.CreationTime}");
            Console.WriteLine($"Read-only: {info.IsReadOnly}");

            FileInfo copy = info.CopyTo("diary_backup.txt", true);
            copy.MoveTo("archive_diary.txt", true);
            Console.WriteLine($"Copy now lives at: {copy.Name}");
        }
        else
        {
            Console.WriteLine("diary.txt not found");
        }

        // FileInfo caches its values — call Refresh() after the file changes
        File.WriteAllText("growing.txt", "abc");
        var growing = new FileInfo("growing.txt");
        Console.WriteLine($"growing.txt Length: {growing.Length}");
        File.AppendAllText("growing.txt", "defg");
        Console.WriteLine($"After appending, cached Length: {growing.Length}");
        growing.Refresh();
        Console.WriteLine($"After Refresh(): {growing.Length}");
    }
}
