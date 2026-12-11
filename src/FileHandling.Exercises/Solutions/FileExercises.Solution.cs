#if SOLUTIONS
namespace FileHandling.Exercises;

// Reference solutions. Try the exercises yourself first!
// Run the tests against these with:  dotnet test -p:DefineConstants=SOLUTIONS
public static class FileExercises
{
    public static int CountLines(string path)
    {
        int count = 0;
        using var reader = new StreamReader(path);
        while (reader.ReadLine() != null)
            count++;
        return count;
    }

    public static void AppendLine(string path, string text)
    {
        using var writer = new StreamWriter(path, append: true);
        writer.WriteLine(text);
    }

    public static int CopyAsUppercase(string sourcePath, string destinationPath)
    {
        string upper = File.ReadAllText(sourcePath).ToUpperInvariant();
        File.WriteAllText(destinationPath, upper);
        return upper.Length;
    }

    public static void SaveScores(string path, Dictionary<string, int> scores)
    {
        File.WriteAllLines(path, scores.Select(kv => $"{kv.Key}={kv.Value}"));
    }

    public static Dictionary<string, int> LoadScores(string path)
    {
        var scores = new Dictionary<string, int>();
        if (!File.Exists(path))
            return scores;

        foreach (string line in File.ReadAllLines(path))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            string[] parts = line.Split('=');
            scores[parts[0]] = int.Parse(parts[1]);
        }
        return scores;
    }

    public static void SaveSettings(string path, GameSettings settings)
    {
        using var bw = new BinaryWriter(File.Create(path));
        bw.Write(settings.PlayerName);
        bw.Write(settings.Volume);
        bw.Write(settings.DarkMode);
    }

    public static GameSettings LoadSettings(string path)
    {
        using var br = new BinaryReader(File.OpenRead(path));
        string name = br.ReadString();
        int volume = br.ReadInt32();
        bool dark = br.ReadBoolean();
        return new GameSettings(name, volume, dark);
    }

    public static string BuildReport(IEnumerable<Student> students)
    {
        var sw = new StringWriter();
        sw.WriteLine("Name | Marks");
        int count = 0;
        foreach (var s in students)
        {
            sw.WriteLine($"{s.Name} | {s.Marks}");
            count++;
        }
        sw.WriteLine($"Total students: {count}");
        return sw.ToString();
    }

    public static long GetTotalSize(string folderPath, string searchPattern)
    {
        return new DirectoryInfo(folderPath)
            .GetFiles(searchPattern, SearchOption.AllDirectories)
            .Sum(f => f.Length);
    }

    public static string? FindLargestFile(string folderPath)
    {
        return new DirectoryInfo(folderPath)
            .GetFiles()
            .OrderByDescending(f => f.Length)
            .FirstOrDefault()?.Name;
    }

    public static string? TryReadAllText(string path)
    {
        try
        {
            return File.ReadAllText(path);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
    }
}
#endif
