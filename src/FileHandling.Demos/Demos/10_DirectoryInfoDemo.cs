namespace FileHandling.Demos.Demos;

/// <summary>Video chapter: DirectoryInfo Class — work with whole folders.</summary>
public class DirectoryInfoDemo : IDemo
{
    public string Title => "DirectoryInfo: Create, GetDirectories, GetFiles, SearchOption";

    public void Run()
    {
        // The video uses @"C:\Demo\Projects"; here we stay inside the playground folder.
        var root = new DirectoryInfo("Projects");
        root.Create();                          // safe if it already exists

        DirectoryInfo reports = root.CreateSubdirectory("Reports");
        string janPath = Path.Combine(reports.FullName, "jan.txt");
        File.WriteAllText(janPath, "January sales: 120");

        // Build the rest of the tree from the video
        File.WriteAllText(Path.Combine(reports.FullName, "feb.txt"), "February sales: 95");
        DirectoryInfo images = root.CreateSubdirectory("Images");
        File.WriteAllBytes(Path.Combine(images.FullName, "logo.png"), new byte[] { 0x89, 0x50, 0x4E, 0x47 });
        File.WriteAllText(Path.Combine(root.FullName, "readme.md"), "# Projects");

        // Child folders
        foreach (DirectoryInfo dir in root.GetDirectories())
            Console.WriteLine($"[DIR]  {dir.Name}");

        // .txt files in every subfolder
        var txtFiles = root.GetFiles("*.txt", SearchOption.AllDirectories);
        foreach (FileInfo file in txtFiles)
            Console.WriteLine($"[FILE] {file.Name}  {file.Length} B");

        // Default: top level only
        Console.WriteLine("Top-level files only:");
        foreach (FileInfo file in root.GetFiles())
            Console.WriteLine($"       {file.Name}");

        Console.WriteLine($"Full path: {root.FullName}");
        // root.Delete(true);   // deletes EVERYTHING inside
    }
}
